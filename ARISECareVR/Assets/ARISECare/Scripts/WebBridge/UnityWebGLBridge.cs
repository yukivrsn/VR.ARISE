using System;
using System.Runtime.InteropServices;
using UnityEngine;
using ARISECare.Core;
using ARISECare.Networking;

namespace ARISECare.WebBridge
{
    [Serializable]
    public class WebSessionInitData
    {
        public string userId;
        public string displayName;
        public string role; // "student", "facilitator", "therapist"
        public string sessionId;
        public string authToken;
        public string avatarTheme;
    }

    public class UnityWebGLBridge : MonoBehaviour
    {
        public static UnityWebGLBridge Instance { get; private set; }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void PostMessageToParentWeb(string eventType, string jsonPayload);
#else
        private static void PostMessageToParentWeb(string eventType, string jsonPayload)
        {
            Debug.Log($"[WebBridge Mock] Event: {eventType}, Payload: {jsonPayload}");
        }
#endif

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            // Signal to web container that Unity WebGL player is ready to receive initialization
            NotifyWebReady();
        }

        // Called from JavaScript via SendMessage("WebBridge", "InitializeFromWeb", jsonString)
        public void InitializeFromWeb(string jsonPayload)
        {
            Debug.Log($"[UnityWebGLBridge] Received Web Initialization: {jsonPayload}");
            try
            {
                WebSessionInitData data = JsonUtility.FromJson<WebSessionInitData>(jsonPayload);
                
                UserRole role = UserRole.Student;
                if (!string.IsNullOrEmpty(data.role))
                {
                    if (data.role.ToLower().Contains("fac") || data.role.ToLower().Contains("therapist"))
                        role = UserRole.Facilitator;
                }

                AvatarColorTheme theme = AvatarColorTheme.SageGreen;
                if (Enum.TryParse<AvatarColorTheme>(data.avatarTheme, true, out var parsedTheme))
                {
                    theme = parsedTheme;
                }

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetUserProfile(data.userId, data.displayName, role, theme);
                    GameManager.Instance.SetRoomCredentials(data.sessionId, "");
                }

                NotifyWebSessionJoined(data.sessionId, data.userId);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[UnityWebGLBridge] Error parsing web payload: {ex.Message}");
            }
        }

        // Outbound Notifications to Website
        public void NotifyWebReady()
        {
            PostMessageToParentWeb("ARISE_VR_READY", "{\"ready\": true}");
        }

        public void NotifyWebSessionJoined(string sessionId, string userId)
        {
            string payload = $"{{\"sessionId\": \"{sessionId}\", \"userId\": \"{userId}\"}}";
            PostMessageToParentWeb("ARISE_VR_SESSION_JOINED", payload);
        }

        public void NotifyWebMoodSelected(string mood, string reflection)
        {
            string payload = $"{{\"mood\": \"{mood}\", \"reflection\": \"{reflection}\"}}";
            PostMessageToParentWeb("ARISE_VR_MOOD_SELECTED", payload);
        }

        public void NotifyWebHandRaised(bool raised)
        {
            string payload = $"{{\"raised\": {(raised ? "true" : "false")}}}";
            PostMessageToParentWeb("ARISE_VR_HAND_RAISE", payload);
        }

        public void NotifyWebExitRequested()
        {
            PostMessageToParentWeb("ARISE_VR_EXIT", "{}");
        }
    }
}
