using System;
using System.Text;
using UnityEngine;
using Unity.Netcode;
using ARISECare.Core;

namespace ARISECare.Networking
{
    [System.Serializable]
    public struct ConnectionPayload
    {
        public string userId;
        public string displayName;
        public int role;
        public int avatarTheme;
        public string joinTicket;
    }

    public class AriseNetworkManager : MonoBehaviour
    {
        public static AriseNetworkManager Instance { get; private set; }

        [Header("Configuration")]
        [SerializeField] private int maxParticipants = 8;
        [SerializeField] private GameObject studentPrefab;
        [SerializeField] private GameObject facilitatorPrefab;

        public event Action<ulong, ConnectionPayload> OnClientApproved;
        public event Action<ulong> OnClientDisconnectedEvent;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.ConnectionApprovalCallback = ApprovalCheck;
                NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnect;
            }
        }

        private void OnDestroy()
        {
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.ConnectionApprovalCallback = null;
                NetworkManager.Singleton.OnClientDisconnectCallback -= HandleClientDisconnect;
            }
        }

        public void StartHostSession(string roomId)
        {
            if (NetworkManager.Singleton == null) return;
            Debug.Log($"[AriseNetworkManager] Starting authoritative Host session for room: {roomId}");
            
            // Set local connection payload
            SetLocalConnectionPayload();
            NetworkManager.Singleton.StartHost();
        }

        public void StartClientSession(string roomId, string joinTicket)
        {
            if (NetworkManager.Singleton == null) return;
            Debug.Log($"[AriseNetworkManager] Connecting as Client to room: {roomId}");

            SetLocalConnectionPayload(joinTicket);
            NetworkManager.Singleton.StartClient();
        }

        public void StartServerSession()
        {
            if (NetworkManager.Singleton == null) return;
            Debug.Log("[AriseNetworkManager] Starting dedicated server mode");
            NetworkManager.Singleton.StartServer();
        }

        public void DisconnectSession()
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            {
                Debug.Log("[AriseNetworkManager] Shutting down network session");
                NetworkManager.Singleton.Shutdown();
            }
        }

        private void SetLocalConnectionPayload(string ticket = "dev_ticket_valid")
        {
            var gm = GameManager.Instance;
            var payload = new ConnectionPayload
            {
                userId = gm != null ? gm.UserId : "usr_guest",
                displayName = gm != null ? gm.DisplayName : "Student",
                role = gm != null ? (int)gm.Role : (int)UserRole.Student,
                avatarTheme = gm != null ? (int)gm.AvatarTheme : (int)AvatarColorTheme.SageGreen,
                joinTicket = ticket
            };

            string json = JsonUtility.ToJson(payload);
            byte[] payloadBytes = Encoding.UTF8.GetBytes(json);
            NetworkManager.Singleton.NetworkConfig.ConnectionData = payloadBytes;
        }

        private void ApprovalCheck(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            // Enforce participant room limit (4-8)
            if (NetworkManager.Singleton.ConnectedClientsIds.Count >= maxParticipants)
            {
                response.Approved = false;
                response.Reason = "Room capacity reached (maximum 8 participants).";
                Debug.LogWarning($"[AriseNetworkManager] Rejected connection {request.ClientNetworkId}: Room full.");
                return;
            }

            // Parse and validate payload
            string payloadJson = Encoding.UTF8.GetString(request.Payload);
            ConnectionPayload clientData = JsonUtility.FromJson<ConnectionPayload>(payloadJson);

            // Server-authoritative role assignment:
            // Client cannot grant itself facilitator rights unless validated by server or host
            bool isHost = request.ClientNetworkId == NetworkManager.ServerClientId;
            if (clientData.role == (int)UserRole.Facilitator && !isHost)
            {
                // Validate joinTicket for facilitator token
                if (string.IsNullOrEmpty(clientData.joinTicket) || !clientData.joinTicket.StartsWith("fac_"))
                {
                    Debug.LogWarning($"[AriseNetworkManager] Downgrading unauthorized facilitator claim for {clientData.displayName}");
                    clientData.role = (int)UserRole.Student;
                }
            }

            response.Approved = true;
            response.CreatePlayerObject = true;
            response.PlayerPrefabHash = null; // Default player prefab
            response.Position = GetSpawnPosition(request.ClientNetworkId);
            response.Rotation = Quaternion.Euler(0, 180f, 0);

            Debug.Log($"[AriseNetworkManager] Approved connection {request.ClientNetworkId}: {clientData.displayName} (Role: {(UserRole)clientData.role})");
            OnClientApproved?.Invoke(request.ClientNetworkId, clientData);
        }

        private void HandleClientDisconnect(ulong clientId)
        {
            Debug.Log($"[AriseNetworkManager] Client {clientId} disconnected. Cleaning up avatar.");
            OnClientDisconnectedEvent?.Invoke(clientId);
        }

        private Vector3 GetSpawnPosition(ulong clientId)
        {
            // Circular spawn around the calm room center
            float radius = 3.5f;
            float angle = (clientId % (ulong)maxParticipants) * (360f / maxParticipants) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(angle) * radius, 0.05f, Mathf.Cos(angle) * radius);
        }
    }
}
