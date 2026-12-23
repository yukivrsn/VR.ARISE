using UnityEngine;
using TMPro;
using ARISECare.Core;

namespace ARISECare.Interaction
{
    public class InteractiveMoodCard : MonoBehaviour, IInteractable
    {
        [Header("Mood Configuration")]
        [SerializeField] private MoodType moodType = MoodType.Peaceful;
        [SerializeField] private string moodTitle = "Peaceful";
        [SerializeField] private string moodAffirmation = "I am present and breathing at my own pace.";
        [SerializeField] private Color cardColor = new Color(0.48f, 0.62f, 0.52f);

        [Header("Visuals")]
        [SerializeField] private Renderer cardRenderer;
        [SerializeField] private TextMeshPro labelText;
        [SerializeField] private GameObject selectionGlow;

        private bool isSelected = false;
        private Vector3 defaultPosition;

        private void Start()
        {
            defaultPosition = transform.position;
            if (labelText != null) labelText.text = moodTitle;
            if (cardRenderer != null) cardRenderer.material.color = cardColor;
            if (selectionGlow != null) selectionGlow.SetActive(false);
        }

        public string GetInteractionPrompt()
        {
            return $"Select '{moodTitle}' Card";
        }

        public void OnHoverEnter()
        {
            if (!isSelected)
            {
                transform.position = defaultPosition + Vector3.up * 0.08f;
            }
        }

        public void OnHoverExit()
        {
            if (!isSelected)
            {
                transform.position = defaultPosition;
            }
        }

        public void OnInteract(GameObject interactor)
        {
            isSelected = !isSelected;
            if (selectionGlow != null) selectionGlow.SetActive(isSelected);
            transform.position = isSelected ? defaultPosition + Vector3.up * 0.15f : defaultPosition;

            Debug.Log($"[MoodCard] Selected: {moodTitle} - \"{moodAffirmation}\"");

            // Notify MoodGardenManager or SessionBoard
            var garden = FindFirstObjectByType<MoodGardenManager>();
            if (garden != null)
            {
                garden.OnCardSelected(this);
            }
        }

        public MoodType Mood => moodType;
        public string Title => moodTitle;
        public string Affirmation => moodAffirmation;
    }
}
