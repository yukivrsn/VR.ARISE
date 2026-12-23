using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ARISECare.Core;
using ARISECare.Networking;

namespace ARISECare.UI
{
    public class WorldSpaceUIManager : MonoBehaviour
    {
        [Header("HUD / Menu Panels")]
        [SerializeField] private GameObject menuCanvas;
        [SerializeField] private GameObject rosterPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject crisisHelpPanel;

        [Header("Quick Controls")]
        [SerializeField] private Button handRaiseButton;
        [SerializeField] private TextMeshProUGUI handRaiseText;
        [SerializeField] private Button muteButton;
        [SerializeField] private TextMeshProUGUI muteText;
        [SerializeField] private Button leaveRoomButton;

        [Header("Status Labels")]
        [SerializeField] private TextMeshProUGUI roomNameText;
        [SerializeField] private TextMeshProUGUI roleBadgeText;

        private bool isHandRaised = false;
        private bool isMuted = false;

        private void Start()
        {
            if (handRaiseButton != null) handRaiseButton.onClick.AddListener(OnToggleHandRaiseClicked);
            if (muteButton != null) muteButton.onClick.AddListener(OnToggleMuteClicked);
            if (leaveRoomButton != null) leaveRoomButton.onClick.AddListener(OnLeaveRoomClicked);

            UpdateProfileUI();
        }

        private void UpdateProfileUI()
        {
            var gm = GameManager.Instance;
            if (gm != null)
            {
                if (roomNameText != null) roomNameText.text = $"Room: {gm.ActiveRoomId}";
                if (roleBadgeText != null) roleBadgeText.text = $"Role: {gm.Role}";
            }
        }

        private void OnToggleHandRaiseClicked()
        {
            isHandRaised = !isHandRaised;
            if (handRaiseText != null) handRaiseText.text = isHandRaised ? "Lower Hand" : "Raise Hand";

            // Find local player controller
            var localPlayer = FindLocalPlayer();
            if (localPlayer != null)
            {
                localPlayer.RequestToggleHandRaise();
            }
        }

        private void OnToggleMuteClicked()
        {
            isMuted = !isMuted;
            if (muteText != null) muteText.text = isMuted ? "Unmute Mic" : "Mute Mic";

            var localPlayer = FindLocalPlayer();
            if (localPlayer != null)
            {
                localPlayer.RequestToggleMute();
            }
        }

        private void OnLeaveRoomClicked()
        {
            if (SafetyManager.Instance != null)
            {
                SafetyManager.Instance.TriggerImmediateSafetyExit();
            }
            else if (GameManager.Instance != null)
            {
                GameManager.Instance.ExitSessionImmediate();
            }
        }

        private NetworkPlayerController FindLocalPlayer()
        {
            var players = FindObjectsByType<NetworkPlayerController>(FindObjectsSortMode.None);
            foreach (var p in players)
            {
                if (p.IsOwner) return p;
            }
            return null;
        }

        public void ToggleMenu()
        {
            if (menuCanvas != null)
            {
                menuCanvas.SetActive(!menuCanvas.activeSelf);
            }
        }
    }
}
