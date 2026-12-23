using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using TMPro;
using ARISECare.Core;

namespace ARISECare.Networking
{
    public class NetworkPlayerController : NetworkBehaviour
    {
        [Header("Local Components (Disabled on Remote Avatars)")]
        [SerializeField] private GameObject localCameraRig;
        [SerializeField] private AudioListener localAudioListener;
        [SerializeField] private Behaviour localDesktopInput;
        [SerializeField] private Behaviour localXRInput;

        [Header("Avatar Representation")]
        [SerializeField] private Transform headVisual;
        [SerializeField] private Transform leftHandVisual;
        [SerializeField] private Transform rightHandVisual;
        [SerializeField] private Renderer avatarBodyRenderer;
        [SerializeField] private TextMeshPro nameplateText;
        [SerializeField] private GameObject handRaiseIndicator;
        [SerializeField] private GameObject muteIndicator;
        [SerializeField] private GameObject facilitatorBadge;

        [Header("Color Palettes (Sage Green, Soft Teal, Warm Cream, Muted Blue, Terracotta)")]
        private static readonly Color[] ThemeColors = new Color[]
        {
            new Color(0.48f, 0.62f, 0.52f), // Sage Green #7A9E84
            new Color(0.38f, 0.65f, 0.67f), // Soft Teal #61A6AB
            new Color(0.92f, 0.89f, 0.82f), // Warm Cream #EBE3D1
            new Color(0.42f, 0.53f, 0.65f), // Muted Blue #6B87A6
            new Color(0.80f, 0.50f, 0.42f)  // Terracotta #CC806B
        };

        // Networked Synced State
        public NetworkVariable<FixedString64Bytes> NetworkDisplayName = new(
            new FixedString64Bytes("Participant"),
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public NetworkVariable<int> NetworkRole = new(
            (int)UserRole.Student,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public NetworkVariable<int> NetworkTheme = new(
            (int)AvatarColorTheme.SageGreen,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public NetworkVariable<bool> IsHandRaised = new(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public NetworkVariable<bool> IsMuted = new(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public NetworkVariable<bool> IsSeated = new(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            if (IsOwner)
            {
                // Local owner setup
                if (localCameraRig != null) localCameraRig.SetActive(true);
                if (localAudioListener != null) localAudioListener.enabled = true;
                if (localDesktopInput != null) localDesktopInput.enabled = (GameManager.Instance == null || GameManager.Instance.ActivePlatform != InteractionPlatform.VR);
                if (localXRInput != null) localXRInput.enabled = (GameManager.Instance != null && GameManager.Instance.ActivePlatform == InteractionPlatform.VR);

                // Hide local head visual to avoid clipping into camera
                if (headVisual != null)
                {
                    var headRend = headVisual.GetComponent<Renderer>();
                    if (headRend != null) headRend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                }

                // Request server to set identity
                var gm = GameManager.Instance;
                string dName = gm != null ? gm.DisplayName : "Student";
                int role = gm != null ? (int)gm.Role : (int)UserRole.Student;
                int theme = gm != null ? (int)gm.AvatarTheme : (int)AvatarColorTheme.SageGreen;

                SubmitProfileServerRpc(dName, role, theme);
            }
            else
            {
                // Remote avatar setup: disable local control & camera
                if (localCameraRig != null) localCameraRig.SetActive(false);
                if (localAudioListener != null) localAudioListener.enabled = false;
                if (localDesktopInput != null) localDesktopInput.enabled = false;
                if (localXRInput != null) localXRInput.enabled = false;
            }

            // Register state change listeners
            NetworkDisplayName.OnValueChanged += (prev, current) => UpdateVisuals();
            NetworkRole.OnValueChanged += (prev, current) => UpdateVisuals();
            NetworkTheme.OnValueChanged += (prev, current) => UpdateVisuals();
            IsHandRaised.OnValueChanged += (prev, current) => UpdateVisuals();
            IsMuted.OnValueChanged += (prev, current) => UpdateVisuals();

            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            // Nameplate
            if (nameplateText != null)
            {
                nameplateText.text = NetworkDisplayName.Value.ToString();
            }

            // Role indicator badge
            if (facilitatorBadge != null)
            {
                bool isFacilitator = NetworkRole.Value == (int)UserRole.Facilitator || NetworkRole.Value == (int)UserRole.Therapist;
                facilitatorBadge.SetActive(isFacilitator);
            }

            // Hand raise indicator
            if (handRaiseIndicator != null)
            {
                handRaiseIndicator.SetActive(IsHandRaised.Value);
            }

            // Mute indicator
            if (muteIndicator != null)
            {
                muteIndicator.SetActive(IsMuted.Value);
            }

            // Avatar Theme Color
            if (avatarBodyRenderer != null)
            {
                int themeIdx = Mathf.Clamp(NetworkTheme.Value, 0, ThemeColors.Length - 1);
                avatarBodyRenderer.material.color = ThemeColors[themeIdx];
            }
        }

        [ServerRpc]
        public void SubmitProfileServerRpc(string dName, int role, int theme, ServerRpcParams rpcParams = default)
        {
            NetworkDisplayName.Value = new FixedString64Bytes(dName);
            NetworkTheme.Value = theme;

            // Only allow facilitator if host or authenticated
            if (rpcParams.Receive.SenderClientId == NetworkManager.ServerClientId || role != (int)UserRole.Facilitator)
            {
                NetworkRole.Value = role;
            }
            else
            {
                NetworkRole.Value = (int)UserRole.Student;
            }

            Debug.Log($"[Server] Updated Avatar for Client {rpcParams.Receive.SenderClientId}: {dName} ({NetworkRole.Value})");
        }

        [ServerRpc]
        public void ToggleHandRaiseServerRpc(ServerRpcParams rpcParams = default)
        {
            IsHandRaised.Value = !IsHandRaised.Value;
            Debug.Log($"[Server] Client {rpcParams.Receive.SenderClientId} hand raise set to: {IsHandRaised.Value}");
        }

        [ServerRpc]
        public void SetMuteStatusServerRpc(bool muted, ServerRpcParams rpcParams = default)
        {
            IsMuted.Value = muted;
        }

        [ServerRpc]
        public void SetSeatedStatusServerRpc(bool seated, ServerRpcParams rpcParams = default)
        {
            IsSeated.Value = seated;
        }

        // Public local triggers called by Desktop/VR input
        public void RequestToggleHandRaise()
        {
            if (IsOwner) ToggleHandRaiseServerRpc();
        }

        public void RequestToggleMute()
        {
            if (IsOwner) SetMuteStatusServerRpc(!IsMuted.Value);
        }

        public void RequestSetSeated(bool seated)
        {
            if (IsOwner) SetSeatedStatusServerRpc(seated);
        }
    }
}
