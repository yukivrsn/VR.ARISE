using UnityEngine;
using ARISECare.Networking;

namespace ARISECare.XR
{
    public class XRInputHandler : MonoBehaviour
    {
        [Header("Locomotion Options")]
        [SerializeField] private bool useTeleportation = false;
        [SerializeField] private bool useSnapTurn = true;
        [SerializeField] private float snapTurnAngle = 45f;
        [SerializeField] private float smoothTurnSpeed = 60f;
        [SerializeField] private float vrMoveSpeed = 2.5f;

        [Header("Rig References")]
        [SerializeField] private Transform cameraOffset;
        [SerializeField] private Transform headCamera;
        [SerializeField] private Transform leftController;
        [SerializeField] private Transform rightController;

        [Header("Seated Mode Settings")]
        [SerializeField] private bool isSeatedMode = false;
        [SerializeField] private float seatedHeightOffset = 0.45f;

        private NetworkPlayerController networkPlayer;
        private Vector3 initialCameraOffsetPos;

        private void Awake()
        {
            networkPlayer = GetComponent<NetworkPlayerController>();
            if (cameraOffset != null)
            {
                initialCameraOffsetPos = cameraOffset.localPosition;
            }
        }

        private void Update()
        {
            HandleVRInputs();
        }

        private void HandleVRInputs()
        {
            // Primary hand-raise button or gesture
            // When trigger/button pressed on right controller
            if (Input.GetKeyDown(KeyCode.JoystickButton0) && networkPlayer != null)
            {
                networkPlayer.RequestToggleHandRaise();
            }

            // Quick Seated Recalibrate toggle
            if (Input.GetKeyDown(KeyCode.JoystickButton1))
            {
                ToggleSeatedMode();
            }
        }

        public void ToggleSeatedMode()
        {
            isSeatedMode = !isSeatedMode;
            RecalibrateHeight();
            if (networkPlayer != null)
            {
                networkPlayer.RequestSetSeated(isSeatedMode);
            }
        }

        public void RecalibrateHeight()
        {
            if (cameraOffset == null) return;

            if (isSeatedMode)
            {
                // Elevate seated user to eye-level with standing circle
                cameraOffset.localPosition = initialCameraOffsetPos + Vector3.up * seatedHeightOffset;
            }
            else
            {
                cameraOffset.localPosition = initialCameraOffsetPos;
            }
            Debug.Log($"[XRInputHandler] Height recalibrated. SeatedMode: {isSeatedMode}");
        }

        public void ApplySnapTurn(float direction)
        {
            float angle = Mathf.Sign(direction) * snapTurnAngle;
            transform.Rotate(Vector3.up, angle);
        }
    }
}
