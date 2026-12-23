using UnityEngine;
using TMPro;
using ARISECare.Core;
using ARISECare.Networking;

namespace ARISECare.Interaction
{
    public class SessionBoardController : MonoBehaviour
    {
        [Header("Text Displays")]
        [SerializeField] private TextMeshPro roomTitleText;
        [SerializeField] private TextMeshPro phaseStatusText;
        [SerializeField] private TextMeshPro promptBodyText;
        [SerializeField] private TextMeshPro participantCountText;
        [SerializeField] private TextMeshPro handRaiseQueueText;
        [SerializeField] private TextMeshPro safetyNoticeText;

        private void Start()
        {
            UpdateBoardTexts();

            if (NetworkRoomState.Instance != null)
            {
                NetworkRoomState.Instance.OnRoomStateChanged += HandleRoomStateChanged;
            }
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnSessionStateChanged += HandleRoomStateChanged;
            }
        }

        private void OnDestroy()
        {
            if (NetworkRoomState.Instance != null)
            {
                NetworkRoomState.Instance.OnRoomStateChanged -= HandleRoomStateChanged;
            }
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnSessionStateChanged -= HandleRoomStateChanged;
            }
        }

        private void HandleRoomStateChanged(SessionState newState)
        {
            UpdateBoardTexts();
        }

        public void UpdateBoardTexts()
        {
            var gm = GameManager.Instance;
            string roomId = gm != null ? gm.ActiveRoomId : "CalmRoom-01";
            SessionState state = gm != null ? gm.CurrentSessionState : SessionState.CircleGathering;

            if (roomTitleText != null)
            {
                roomTitleText.text = $"ARISE Care Wellbeing Circle | Room: {roomId}";
            }

            if (phaseStatusText != null)
            {
                phaseStatusText.text = $"Current Phase: {state}";
            }

            if (promptBodyText != null)
            {
                promptBodyText.text = GetPromptForState(state);
            }

            if (safetyNoticeText != null)
            {
                safetyNoticeText.text = "This space is designed for non-clinical peer connection and mindful reflection. For professional crisis care, 988 is available 24/7.";
            }
        }

        private string GetPromptForState(SessionState state)
        {
            switch (state)
            {
                case SessionState.WelcomeLobby:
                    return "Welcome to ARISE Care! Find a comfortable seat or explore the breathing garden.\nPress 'H' or your controller button to raise your hand.";
                case SessionState.CircleGathering:
                    return "Group Reflection Prompt:\n\"What is one small thing that brought you comfort or grounded you today?\"";
                case SessionState.BreathingExercise:
                    return "Guided Breathing Exercise:\nFocus your gaze on the Breathing Orb in the center garden. Inhale, hold, and release with the rhythm.";
                case SessionState.MoodReflection:
                    return "Mood Check-in:\nVisit the Mood Garden on the east terrace and select a card that reflects your current state of mind.";
                case SessionState.OpenDiscussion:
                    return "Open Sharing:\nRespect each other's speaking turns. Use your microphone or text chat to share.";
                case SessionState.Concluded:
                    return "Session Concluded. Thank you for taking this time for your wellbeing. Have a restful day!";
                default:
                    return "Welcome to your peaceful sanctuary.";
            }
        }
    }
}
