using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ARISECare.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("User Profile")]
        [SerializeField] private string userId = "usr_guest_01";
        [SerializeField] private string displayName = "Student Guest";
        [SerializeField] private UserRole userRole = UserRole.Student;
        [SerializeField] private AvatarColorTheme avatarTheme = AvatarColorTheme.SageGreen;

        [Header("Session Context")]
        [SerializeField] private string activeRoomId = "room_calm_default";
        [SerializeField] private string activeRoomPasscode = "";
        [SerializeField] private SessionState currentSessionState = SessionState.WelcomeLobby;

        [Header("Platform Configuration")]
        [SerializeField] private InteractionPlatform activePlatform = InteractionPlatform.Desktop;
        [SerializeField] private bool forceVRMode = false;
        [SerializeField] private bool isSimulatedMultiplayer = false;

        public event Action<SessionState> OnSessionStateChanged;
        public event Action<UserRole> OnUserRoleChanged;

        public string UserId => userId;
        public string DisplayName => displayName;
        public UserRole Role => userRole;
        public AvatarColorTheme AvatarTheme => avatarTheme;
        public string ActiveRoomId => activeRoomId;
        public SessionState CurrentSessionState => currentSessionState;
        public InteractionPlatform ActivePlatform => activePlatform;
        public bool IsSimulatedMultiplayer => isSimulatedMultiplayer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            DetectPlatform();
        }

        private void DetectPlatform()
        {
#if UNITY_WEBGL
            activePlatform = InteractionPlatform.WebBrowser;
#else
            if (forceVRMode || UnityEngine.XR.XRSettings.isDeviceActive)
            {
                activePlatform = InteractionPlatform.VR;
            }
            else
            {
                activePlatform = InteractionPlatform.Desktop;
            }
#endif
            Debug.Log($"[GameManager] Initialized on platform: {activePlatform}, Role: {userRole}");
        }

        public void SetUserProfile(string id, string name, UserRole role, AvatarColorTheme theme)
        {
            userId = string.IsNullOrEmpty(id) ? "usr_" + Guid.NewGuid().ToString().Substring(0, 6) : id;
            displayName = string.IsNullOrEmpty(name) ? "Participant" : name;
            userRole = role;
            avatarTheme = theme;

            OnUserRoleChanged?.Invoke(userRole);
            Debug.Log($"[GameManager] Updated Profile: {displayName} ({userRole})");
        }

        public void SetSessionState(SessionState newState)
        {
            if (currentSessionState == newState) return;
            currentSessionState = newState;
            Debug.Log($"[GameManager] Session state shifted to: {currentSessionState}");
            OnSessionStateChanged?.Invoke(currentSessionState);
        }

        public void SetRoomCredentials(string roomId, string passcode)
        {
            activeRoomId = roomId;
            activeRoomPasscode = passcode;
        }

        public void SetSimulatedMultiplayer(bool simulated)
        {
            isSimulatedMultiplayer = simulated;
        }

        public void TransitionToScene(string sceneName)
        {
            Debug.Log($"[GameManager] Loading Scene: {sceneName}");
            SceneManager.LoadScene(sceneName);
        }

        public void ExitSessionImmediate()
        {
            Debug.Log("[GameManager] Exiting session immediately.");
            if (SceneManager.GetActiveScene().name != "WelcomeLobby")
            {
                SceneManager.LoadScene("WelcomeLobby");
            }
        }
    }
}
