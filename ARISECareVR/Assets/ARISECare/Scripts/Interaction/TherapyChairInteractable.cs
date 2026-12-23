using UnityEngine;
using ARISECare.Networking;
using ARISECare.XR;

namespace ARISECare.Interaction
{
    public class TherapyChairInteractable : MonoBehaviour, IInteractable
    {
        [Header("Seating Setup")]
        [SerializeField] private Transform sitAnchor;
        [SerializeField] private bool isOccupied = false;

        private GameObject currentSeatedPlayer;

        public string GetInteractionPrompt()
        {
            return isOccupied ? "Chair Occupied" : "Sit in Therapy Circle";
        }

        public void OnHoverEnter()
        {
            // Optional chair highlight outline
        }

        public void OnHoverExit()
        {
        }

        public void OnInteract(GameObject interactor)
        {
            if (isOccupied && currentSeatedPlayer == interactor)
            {
                // Stand up
                StandUp(interactor);
                return;
            }

            if (!isOccupied)
            {
                SitDown(interactor);
            }
        }

        private void SitDown(GameObject player)
        {
            isOccupied = true;
            currentSeatedPlayer = player;

            Vector3 targetPos = sitAnchor != null ? sitAnchor.position : transform.position + Vector3.up * 0.45f;
            Quaternion targetRot = sitAnchor != null ? sitAnchor.rotation : transform.rotation;

            player.transform.position = targetPos;
            player.transform.rotation = targetRot;

            var netPlayer = player.GetComponent<NetworkPlayerController>();
            if (netPlayer != null)
            {
                netPlayer.RequestSetSeated(true);
            }

            var xrInput = player.GetComponent<XRInputHandler>();
            if (xrInput != null)
            {
                xrInput.ToggleSeatedMode();
            }

            Debug.Log($"[TherapyChair] Player {player.name} seated in circle.");
        }

        private void StandUp(GameObject player)
        {
            isOccupied = false;
            currentSeatedPlayer = null;

            // Step slightly forward
            player.transform.position += transform.forward * 0.8f;

            var netPlayer = player.GetComponent<NetworkPlayerController>();
            if (netPlayer != null)
            {
                netPlayer.RequestSetSeated(false);
            }

            Debug.Log($"[TherapyChair] Player stood up.");
        }
    }
}
