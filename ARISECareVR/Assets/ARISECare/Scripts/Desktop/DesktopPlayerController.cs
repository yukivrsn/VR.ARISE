using UnityEngine;
using ARISECare.Networking;
using ARISECare.Interaction;
using ARISECare.Core;

namespace ARISECare.Desktop
{
    [RequireComponent(typeof(CharacterController))]
    public class DesktopPlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 3.0f;
        [SerializeField] private float sprintSpeed = 5.0f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float jumpHeight = 0.8f;

        [Header("Camera & Look")]
        [SerializeField] private Transform cameraHolder;
        [SerializeField] private float mouseSensitivity = 2.0f;
        [SerializeField] private float minPitch = -80f;
        [SerializeField] private float maxPitch = 80f;

        [Header("Interaction Raycast")]
        [SerializeField] private float interactionDistance = 2.5f;
        [SerializeField] private LayerMask interactableLayer = ~0;

        private CharacterController characterController;
        private NetworkPlayerController networkPlayer;
        private float verticalVelocity;
        private float pitch;
        private bool isCursorLocked = true;
        private IInteractable currentHoveredInteractable;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            networkPlayer = GetComponent<NetworkPlayerController>();
        }

        private void Start()
        {
            SetCursorLock(true);
        }

        private void Update()
        {
            HandleKeyShortcuts();

            if (isCursorLocked)
            {
                HandleLook();
                HandleMovement();
                HandleInteractionRaycast();
            }
        }

        private void HandleLook()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            // Yaw (horizontal on body)
            transform.Rotate(Vector3.up * mouseX);

            // Pitch (vertical on camera holder)
            pitch -= mouseY;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            if (cameraHolder != null)
            {
                cameraHolder.localEulerAngles = new Vector3(pitch, 0, 0);
            }
        }

        private void HandleMovement()
        {
            bool isGrounded = characterController.isGrounded;
            if (isGrounded && verticalVelocity < 0)
            {
                verticalVelocity = -2f;
            }

            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            Vector3 moveDirection = (transform.right * horizontal + transform.forward * vertical).normalized;
            float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;

            // Jump
            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = moveDirection * currentSpeed + Vector3.up * verticalVelocity;
            characterController.Move(velocity * Time.deltaTime);
        }

        private void HandleInteractionRaycast()
        {
            Ray ray = cameraHolder != null 
                ? new Ray(cameraHolder.position, cameraHolder.forward)
                : new Ray(transform.position + Vector3.up * 1.6f, transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactableLayer))
            {
                var interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable != null)
                {
                    if (currentHoveredInteractable != interactable)
                    {
                        currentHoveredInteractable?.OnHoverExit();
                        currentHoveredInteractable = interactable;
                        currentHoveredInteractable.OnHoverEnter();
                    }

                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        currentHoveredInteractable.OnInteract(gameObject);
                    }
                    return;
                }
            }

            if (currentHoveredInteractable != null)
            {
                currentHoveredInteractable.OnHoverExit();
                currentHoveredInteractable = null;
            }
        }

        private void HandleKeyShortcuts()
        {
            // Toggle cursor with Escape
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                SetCursorLock(!isCursorLocked);
            }

            // Hand Raise (H)
            if (Input.GetKeyDown(KeyCode.H) && networkPlayer != null)
            {
                networkPlayer.RequestToggleHandRaise();
            }

            // Mute / Unmute (M)
            if (Input.GetKeyDown(KeyCode.M) && networkPlayer != null)
            {
                networkPlayer.RequestToggleMute();
            }
        }

        public void SetCursorLock(bool locked)
        {
            isCursorLocked = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
