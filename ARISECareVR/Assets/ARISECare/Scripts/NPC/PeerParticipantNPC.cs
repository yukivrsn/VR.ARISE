using UnityEngine;

namespace ARISECare.NPC
{
    public class PeerParticipantNPC : NPCStateMachine
    {
        [Header("Simulated Peer Responses")]
        [SerializeField] private bool hasRaisedHand = false;
        private int shareIndex = 0;

        private readonly string[] peerShares = new string[]
        {
            "Honestly, exams have felt pretty overwhelming this week, so taking 15 minutes to slow down here has helped a lot.",
            "I picked the 'Reflective' mood card today. Just trying to be kinder to myself when things get busy.",
            "The breathing orb is my favorite part. Watching it expand really helps me synchronize my thoughts.",
            "Thanks everyone for creating such a safe space to share."
        };

        protected override void Start()
        {
            botName = "Alex";
            botRoleDescription = "Simulated Peer Participant";
            base.Start();
        }

        public override string GetInteractionPrompt()
        {
            return "Listen to Alex's Reflection";
        }

        public override void OnInteract(GameObject interactor)
        {
            currentTargetPlayer = interactor.transform;
            string text = peerShares[shareIndex % peerShares.Length];
            shareIndex++;
            DisplayDialogue(text, 6.0f);
        }

        public void SimulateRaiseHand()
        {
            hasRaisedHand = true;
            DisplayDialogue("*Alex raised a hand to share*", 3f);
        }
    }
}
