using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;
using ARISECare.Networking;
using ARISECare.Core;

namespace ARISECare.UI
{
    public class RosterUIController : MonoBehaviour
    {
        [Header("UI List Container")]
        [SerializeField] private Transform rosterContainer;
        [SerializeField] private GameObject rosterItemPrefab;
        [SerializeField] private TextMeshProUGUI totalCountText;

        private void Update()
        {
            if (Time.frameCount % 30 == 0) // Refresh twice a second
            {
                RefreshRoster();
            }
        }

        public void RefreshRoster()
        {
            if (rosterContainer == null) return;

            var players = FindObjectsByType<NetworkPlayerController>(FindObjectsSortMode.None);
            if (totalCountText != null)
            {
                totalCountText.text = $"Participants: {players.Length} / 8";
            }

            // In actual prefab, creates or updates child UI items
        }
    }
}
