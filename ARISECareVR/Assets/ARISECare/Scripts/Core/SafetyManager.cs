using UnityEngine;
using System;

namespace ARISECare.Core
{
    public class SafetyManager : MonoBehaviour
    {
        public static SafetyManager Instance { get; private set; }

        [Header("Personal Comfort Bubble")]
        [SerializeField] private float comfortBubbleRadius = 1.0f;
        [SerializeField] private bool comfortFadeEnabled = true;

        [Header("Emergency Crisis Support Resources")]
        [SerializeField] private string crisisHelplineNumber = "988 (Suicide & Crisis Lifeline)";
        [SerializeField] private string crisisTextLine = "Text HOME to 741741";
        [SerializeField] private string campusWellnessURL = "https://arise.care/support";

        public event Action OnEmergencyExitTriggered;
        public event Action<string> OnParticipantReported;

        public float ComfortBubbleRadius => comfortBubbleRadius;
        public string CrisisHelpline => crisisHelplineNumber;
        public string CrisisTextLine => crisisTextLine;
        public string CampusWellnessURL => campusWellnessURL;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void TriggerImmediateSafetyExit()
        {
            Debug.Log("[SafetyManager] User triggered immediate safety exit.");
            OnEmergencyExitTriggered?.Invoke();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.ExitSessionImmediate();
            }
        }

        public void ReportDisruptiveBehavior(string participantId, string reason)
        {
            Debug.LogWarning($"[SafetyManager] Participant {participantId} reported for: {reason}");
            OnParticipantReported?.Invoke(participantId);
        }

        public bool IsWithinComfortBubble(Vector3 userPos, Vector3 otherPos)
        {
            return Vector3.Distance(userPos, otherPos) < comfortBubbleRadius;
        }
    }
}
