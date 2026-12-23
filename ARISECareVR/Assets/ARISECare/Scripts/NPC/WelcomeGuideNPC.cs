using UnityEngine;

namespace ARISECare.NPC
{
    public class WelcomeGuideNPC : NPCStateMachine
    {
        private int dialogueStep = 0;

        private readonly string[] dialogues = new string[]
        {
            "Hello and welcome to ARISE Care! I'm your Welcome Guide. This is a calm, judgment-free space designed for student wellbeing.",
            "Controls are easy: WASD to walk, Mouse to look, 'E' to interact, 'H' to raise your hand, and 'M' to mute.",
            "In VR, use your thumbsticks to move and turn, and point your ray interactor to select objects.",
            "Straight ahead is the Virtual Calm Room with circular seating. To your right is the Guided Breathing Garden.",
            "Take your time, breathe deeply, and feel free to explore whenever you're ready."
        };

        protected override void Start()
        {
            botName = "Aria";
            botRoleDescription = "Welcome Guide & Navigation";
            base.Start();
        }

        protected override void EnterState(NPCState state)
        {
            if (state == NPCState.Greeting)
            {
                DisplayDialogue("Welcome to ARISE Care! Press 'E' to chat with me anytime.");
            }
        }

        public override string GetInteractionPrompt()
        {
            return "Talk to Aria (Welcome Guide)";
        }

        public override void OnInteract(GameObject interactor)
        {
            currentTargetPlayer = interactor.transform;
            string currentLine = dialogues[dialogueStep % dialogues.Length];
            dialogueStep++;
            DisplayDialogue(currentLine, 6.0f);
        }
    }
}
