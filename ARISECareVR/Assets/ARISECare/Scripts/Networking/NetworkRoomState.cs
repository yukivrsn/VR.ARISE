using Unity.Netcode;
using UnityEngine;
using ARISECare.Core;
using System;

namespace ARISECare.Networking
{
    public class NetworkRoomState : NetworkBehaviour
    {
        public static NetworkRoomState Instance { get; private set; }

        public NetworkVariable<int> ActiveSessionState = new(
            (int)SessionState.WelcomeLobby,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public NetworkVariable<int> CurrentBreathingTechnique = new(
            (int)BreathingTechnique.BoxBreathing4444,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public NetworkVariable<float> SharedBreathingTime = new(
            0f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public NetworkVariable<ulong> ActiveSpeakerClientId = new(
            ulong.MaxValue,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public NetworkVariable<bool> IsRoomLocked = new(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public event Action<SessionState> OnRoomStateChanged;
        public event Action<BreathingTechnique> OnBreathingTechniqueChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            ActiveSessionState.OnValueChanged += (prev, current) =>
            {
                OnRoomStateChanged?.Invoke((SessionState)current);
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetSessionState((SessionState)current);
                }
            };

            CurrentBreathingTechnique.OnValueChanged += (prev, current) =>
            {
                OnBreathingTechniqueChanged?.Invoke((BreathingTechnique)current);
            };
        }

        private void Update()
        {
            if (IsServer && (SessionState)ActiveSessionState.Value == SessionState.BreathingExercise)
            {
                SharedBreathingTime.Value += Time.deltaTime;
            }
        }

        // Facilitator / Server Authoritative controls
        [ServerRpc(RequireOwnership = false)]
        public void SetSessionPhaseServerRpc(int newPhase, ServerRpcParams rpcParams = default)
        {
            if (!ValidateFacilitatorAuthority(rpcParams.Receive.SenderClientId)) return;

            ActiveSessionState.Value = newPhase;
            Debug.Log($"[Server] Session Phase switched to {(SessionState)newPhase} by Client {rpcParams.Receive.SenderClientId}");
        }

        [ServerRpc(RequireOwnership = false)]
        public void SetBreathingTechniqueServerRpc(int technique, ServerRpcParams rpcParams = default)
        {
            if (!ValidateFacilitatorAuthority(rpcParams.Receive.SenderClientId)) return;

            CurrentBreathingTechnique.Value = technique;
            SharedBreathingTime.Value = 0f;
            Debug.Log($"[Server] Breathing technique set to {(BreathingTechnique)technique}");
        }

        [ServerRpc(RequireOwnership = false)]
        public void SetActiveSpeakerServerRpc(ulong speakerClientId, ServerRpcParams rpcParams = default)
        {
            if (!ValidateFacilitatorAuthority(rpcParams.Receive.SenderClientId)) return;

            ActiveSpeakerClientId.Value = speakerClientId;
            Debug.Log($"[Server] Active speaker assigned to Client {speakerClientId}");
        }

        [ServerRpc(RequireOwnership = false)]
        public void ToggleRoomLockServerRpc(ServerRpcParams rpcParams = default)
        {
            if (!ValidateFacilitatorAuthority(rpcParams.Receive.SenderClientId)) return;

            IsRoomLocked.Value = !IsRoomLocked.Value;
            Debug.Log($"[Server] Room locked state: {IsRoomLocked.Value}");
        }

        [ServerRpc(RequireOwnership = false)]
        public void ModerateKickParticipantServerRpc(ulong targetClientId, ServerRpcParams rpcParams = default)
        {
            if (!ValidateFacilitatorAuthority(rpcParams.Receive.SenderClientId)) return;

            if (NetworkManager.Singleton.ConnectedClients.ContainsKey(targetClientId))
            {
                Debug.LogWarning($"[Server] Facilitator removed Client {targetClientId}");
                NetworkManager.Singleton.DisconnectClient(targetClientId);
            }
        }

        private bool ValidateFacilitatorAuthority(ulong clientId)
        {
            // Server or Host is always authorized
            if (clientId == NetworkManager.ServerClientId) return true;

            // Check if player object has facilitator role
            if (NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out var client))
            {
                var player = client.PlayerObject?.GetComponent<NetworkPlayerController>();
                if (player != null && (player.NetworkRole.Value == (int)UserRole.Facilitator || player.NetworkRole.Value == (int)UserRole.Therapist))
                {
                    return true;
                }
            }

            Debug.LogWarning($"[Server] Denied unauthorized facilitator command from Client {clientId}");
            return false;
        }
    }
}
