using UnityEngine;
using ARISECare.Core;
using ARISECare.Networking;

namespace ARISECare.NPC
{
    public class ActivityFacilitatorNPC : NPCStateMachine
    {
        private int activityStep = 0;

        private readonly string[] facilitationSteps = new string[]
        {
            "Welcome everyone to today's ARISE Care Circle. Please take a seat in our circular pavilion.",
            "Let us begin with a shared grounding exercise. Direct your attention toward the central Breathing Orb.",
            "Now let's move into our Mood Reflection. If you feel comfortable, select a card in the Mood Garden.",
            "The circle is now open for gentle sharing. If anyone would like to speak, raise your hand using 'H' or your controller.",
            "Thank you everyone for holding space for one another today. Take this peace into your day."
        };

        protected override void Start()
        {
            botName = "Dr. Elena (Facilitator)";
            botRoleDescription = "Session Activity Facilitator";
            base.Start();
        }

        public override string GetInteractionPrompt()
        {
            return "Ask Facilitator to Advance Activity";
        }

        public override void OnInteract(GameObject interactor)
        {
            currentTargetPlayer = interactor.transform;
            string text = facilitationSteps[activityStep % facilitationSteps.Length];
            DisplayDialogue(text, 7.0f);

            // Advance state if local host or authority
            activityStep++;
            SessionState nextState = (SessionState)(Mathf.Clamp(activityStep, 1, 6));

            if (NetworkRoomState.Instance != null && NetworkRoomState.Instance.IsServer)
            {
                NetworkRoomState.Instance.SetSessionPhaseServerRpc((int)nextState);
            }
            else if (GameManager.Instance != null)
            {
                GameManager.Instance.SetSessionState(nextState);
            }
        }
    }
}
