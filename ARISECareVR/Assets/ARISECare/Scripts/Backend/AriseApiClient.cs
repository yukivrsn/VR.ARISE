using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using ARISECare.Core;

namespace ARISECare.Backend
{
    [Serializable]
    public class SessionAccessResponse
    {
        public bool success;
        public string sessionId;
        public string userRole;
        public string displayName;
        public string joinTicket;
        public bool consentGranted;
        public string errorMessage;
    }

    [Serializable]
    public class MoodLogRequest
    {
        public string sessionId;
        public string userId;
        public string moodType;
        public string reflectionNote;
    }

    public class AriseApiClient : MonoBehaviour
    {
        public static AriseApiClient Instance { get; private set; }

        [Header("API Endpoints")]
        [SerializeField] private string baseApiUrl = "http://localhost:3000/api";
        [SerializeField] private bool useMockFallbackOnFailure = true;

        [Header("Mock Adapter")]
        [SerializeField] private MockBackendAdapter mockAdapter;

        public bool IsConnectedToProductionBackend { get; private set; } = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (mockAdapter == null)
            {
                mockAdapter = gameObject.AddComponent<MockBackendAdapter>();
            }
        }

        public void ValidateSessionTicket(string sessionId, string authToken, Action<SessionAccessResponse> onComplete)
        {
            StartCoroutine(ValidateSessionTicketRoutine(sessionId, authToken, onComplete));
        }

        private IEnumerator ValidateSessionTicketRoutine(string sessionId, string authToken, Action<SessionAccessResponse> onComplete)
        {
            string url = $"{baseApiUrl}/sessions/{sessionId}/access";

            using (UnityWebRequest req = UnityWebRequest.Get(url))
            {
                if (!string.IsNullOrEmpty(authToken))
                {
                    req.SetRequestHeader("Authorization", $"Bearer {authToken}");
                }
                req.timeout = 3; // Fast timeout for responsive fallback

                yield return req.SendWebRequest();

                if (req.result == UnityWebRequest.Result.Success)
                {
                    IsConnectedToProductionBackend = true;
                    SessionAccessResponse response = JsonUtility.FromJson<SessionAccessResponse>(req.downloadHandler.text);
                    Debug.Log($"[AriseApiClient] Session validated against live ARISE Care API: {sessionId}");
                    onComplete?.Invoke(response);
                }
                else
                {
                    Debug.LogWarning($"[AriseApiClient] Live API unreachable ({req.error}). Engaging MockBackendAdapter.");
                    IsConnectedToProductionBackend = false;

                    if (useMockFallbackOnFailure && mockAdapter != null)
                    {
                        mockAdapter.ValidateSessionTicketMock(sessionId, onComplete);
                    }
                    else
                    {
                        onComplete?.Invoke(new SessionAccessResponse
                        {
                            success = false,
                            errorMessage = $"Connection error: {req.error}"
                        });
                    }
                }
            }
        }

        public void SubmitMoodReflection(string sessionId, MoodType mood, string note, Action<bool> onComplete)
        {
            StartCoroutine(SubmitMoodReflectionRoutine(sessionId, mood, note, onComplete));
        }

        private IEnumerator SubmitMoodReflectionRoutine(string sessionId, MoodType mood, string note, Action<bool> onComplete)
        {
            if (!IsConnectedToProductionBackend && mockAdapter != null)
            {
                mockAdapter.LogMoodMock(sessionId, mood, note);
                onComplete?.Invoke(true);
                yield break;
            }

            string url = $"{baseApiUrl}/sessions/{sessionId}/mood";
            var payload = new MoodLogRequest
            {
                sessionId = sessionId,
                userId = GameManager.Instance != null ? GameManager.Instance.UserId : "guest",
                moodType = mood.ToString(),
                reflectionNote = note
            };

            string json = JsonUtility.ToJson(payload);
            using (UnityWebRequest req = new UnityWebRequest(url, "POST"))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
                req.uploadHandler = new UploadHandlerRaw(bodyRaw);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                req.timeout = 4;

                yield return req.SendWebRequest();

                bool ok = req.result == UnityWebRequest.Result.Success;
                onComplete?.Invoke(ok);
            }
        }
    }
}
