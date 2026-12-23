using System;
using UnityEngine;
using ARISECare.Core;

namespace ARISECare.Backend
{
    public class MockBackendAdapter : MonoBehaviour
    {
        public void ValidateSessionTicketMock(string sessionId, Action<SessionAccessResponse> callback)
        {
            Debug.Log($"[MockBackendAdapter] Validating session '{sessionId}' locally with mock data.");

            var gm = GameManager.Instance;
            var response = new SessionAccessResponse
            {
                success = true,
                sessionId = string.IsNullOrEmpty(sessionId) ? "demo_session_01" : sessionId,
                userRole = gm != null ? gm.Role.ToString() : "Student",
                displayName = gm != null ? gm.DisplayName : "Student Guest",
                joinTicket = $"mock_ticket_{Guid.NewGuid().ToString().Substring(0, 8)}",
                consentGranted = true,
                errorMessage = null
            };

            callback?.Invoke(response);
        }

        public void LogMoodMock(string sessionId, MoodType mood, string note)
        {
            Debug.Log($"[MockBackendAdapter] [MOCK LOG] Session: {sessionId}, Mood: {mood}, Note: '{note}'");
        }
    }
}
