using UnityEngine;

namespace ARISECare.NPC
{
    public class WellbeingCompanionNPC : NPCStateMachine
    {
        private int promptIndex = 0;

        private readonly string[] groundingPrompts = new string[]
        {
            "Let's ground ourselves with the 5-4-3-2-1 exercise. Look around: can you spot 5 things you can see?",
            "Notice 4 physical textures around you: your chair, the floor beneath your feet, or the fabric of your clothes.",
            "Listen closely for 3 gentle sounds: ambient air, soft chime tones, or your own slow breath.",
            "Take a deep breath in through your nose... and let it out through your mouth with a soft sigh.",
            "Remember: You don't have to carry everything all at once. Being here right now is enough."
        };

        protected override void Start()
        {
            botName = "Milo";
            botRoleDescription = "Mindfulness & Grounding Companion";
            base.Start();
        }

        protected override void EnterState(NPCState state)
        {
            if (state == NPCState.Greeting)
            {
                DisplayDialogue("Hi there! Whenever you'd like a moment to pause or breathe, I'm right here.");
            }
        }

        public override string GetInteractionPrompt()
        {
            return "Practice Grounding with Milo";
        }

        public override void OnInteract(GameObject interactor)
        {
            currentTargetPlayer = interactor.transform;
            string text = groundingPrompts[promptIndex % groundingPrompts.Length];
            promptIndex++;
            DisplayDialogue(text, 7.0f);
        }
    }
}
