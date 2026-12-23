using UnityEngine;

namespace ARISECare.Interaction
{
    public interface IInteractable
    {
        string GetInteractionPrompt();
        void OnHoverEnter();
        void OnHoverExit();
        void OnInteract(GameObject interactor);
    }
}
