using UnityEngine;
using TMPro;
using ARISECare.Interaction;

namespace ARISECare.NPC
{
    public enum NPCState
    {
        Idle = 0,
        Walking = 1,
        Greeting = 2,
        Listening = 3,
        Speaking = 4,
        Activity = 5
    }

    public abstract class NPCStateMachine : MonoBehaviour, IInteractable
    {
        [Header("NPC Identity")]
        [SerializeField] protected string botName = "Guide";
        [SerializeField] protected string botRoleDescription = "Virtual Wellbeing Assistant";

        [Header("Dialogue Bubble")]
        [SerializeField] protected GameObject speechBubble;
        [SerializeField] protected TextMeshPro speechText;
        [SerializeField] protected TextMeshPro nameTagText;

        [Header("Waypoints & Navigation")]
        [SerializeField] protected Transform[] patrolWaypoints;
        [SerializeField] protected float walkSpeed = 1.2f;
        [SerializeField] protected float stoppingDistance = 1.8f;
        [SerializeField] protected float interactionRange = 3.0f;

        [Header("Current State")]
        [SerializeField] protected NPCState currentState = NPCState.Idle;

        protected int currentWaypointIndex = 0;
        protected float stateTimer = 0f;
        protected Transform currentTargetPlayer;

        public NPCState CurrentState => currentState;
        public string BotName => botName;

        protected virtual void Start()
        {
            if (nameTagText != null)
            {
                nameTagText.text = $"[AI Bot] {botName}\n<size=70%>{botRoleDescription}</size>";
            }
            if (speechBubble != null) speechBubble.SetActive(false);
            ChangeState(NPCState.Idle);
        }

        protected virtual void Update()
        {
            stateTimer += Time.deltaTime;

            switch (currentState)
            {
                case NPCState.Idle:
                    UpdateIdle();
                    break;
                case NPCState.Walking:
                    UpdateWalking();
                    break;
                case NPCState.Greeting:
                    UpdateGreeting();
                    break;
                case NPCState.Listening:
                    UpdateListening();
                    break;
                case NPCState.Speaking:
                    UpdateSpeaking();
                    break;
                case NPCState.Activity:
                    UpdateActivity();
                    break;
            }

            CheckNearbyPlayers();
        }

        public void ChangeState(NPCState newState)
        {
            if (currentState == newState) return;
            ExitState(currentState);
            currentState = newState;
            stateTimer = 0f;
            EnterState(currentState);
        }

        protected virtual void EnterState(NPCState state) { }
        protected virtual void ExitState(NPCState state) { }

        protected virtual void UpdateIdle()
        {
            if (patrolWaypoints != null && patrolWaypoints.Length > 0 && stateTimer > 6.0f)
            {
                ChangeState(NPCState.Walking);
            }
        }

        protected virtual void UpdateWalking()
        {
            if (patrolWaypoints == null || patrolWaypoints.Length == 0)
            {
                ChangeState(NPCState.Idle);
                return;
            }

            Transform target = patrolWaypoints[currentWaypointIndex];
            Vector3 direction = (target.position - transform.position);
            direction.y = 0;

            if (direction.magnitude <= 0.3f)
            {
                currentWaypointIndex = (currentWaypointIndex + 1) % patrolWaypoints.Length;
                ChangeState(NPCState.Idle);
                return;
            }

            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 4f);
            transform.position += transform.forward * walkSpeed * Time.deltaTime;
        }

        protected virtual void UpdateGreeting()
        {
            if (currentTargetPlayer != null)
            {
                Vector3 lookDir = currentTargetPlayer.position - transform.position;
                lookDir.y = 0;
                if (lookDir != Vector3.zero)
                {
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 5f);
                }
            }

            if (stateTimer > 4.0f)
            {
                ChangeState(NPCState.Idle);
            }
        }

        protected virtual void UpdateListening() { }
        protected virtual void UpdateSpeaking()
        {
            if (stateTimer > 6.0f)
            {
                HideDialogue();
                ChangeState(NPCState.Idle);
            }
        }
        protected virtual void UpdateActivity() { }

        protected void CheckNearbyPlayers()
        {
            // Simple distance check to local or networked players
            var players = GameObject.FindGameObjectsWithTag("Player");
            foreach (var p in players)
            {
                float dist = Vector3.Distance(transform.position, p.transform.position);
                if (dist < interactionRange && currentState == NPCState.Idle)
                {
                    currentTargetPlayer = p.transform;
                    ChangeState(NPCState.Greeting);
                    return;
                }
            }
        }

        public void DisplayDialogue(string text, float duration = 5f)
        {
            if (speechBubble != null) speechBubble.SetActive(true);
            if (speechText != null) speechText.text = text;
            stateTimer = 0f;
            ChangeState(NPCState.Speaking);
        }

        public void HideDialogue()
        {
            if (speechBubble != null) speechBubble.SetActive(false);
        }

        public abstract string GetInteractionPrompt();
        public virtual void OnHoverEnter() { }
        public virtual void OnHoverExit() { }
        public abstract void OnInteract(GameObject interactor);
    }
}
