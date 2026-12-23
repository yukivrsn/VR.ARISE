using UnityEngine;
using TMPro;
using ARISECare.Core;

namespace ARISECare.Interaction
{
    public class MoodGardenManager : MonoBehaviour
    {
        [Header("Affirmation Display")]
        [SerializeField] private TextMeshPro reflectionBannerText;
        [SerializeField] private TextMeshPro selectedMoodLabel;

        [Header("Garden Ambient Light")]
        [SerializeField] private Light gardenAmbientGlow;

        public void OnCardSelected(InteractiveMoodCard card)
        {
            if (reflectionBannerText != null)
            {
                reflectionBannerText.text = $"\"{card.Affirmation}\"";
            }

            if (selectedMoodLabel != null)
            {
                selectedMoodLabel.text = $"Current Reflection: {card.Title}";
            }

            if (gardenAmbientGlow != null)
            {
                gardenAmbientGlow.color = card.GetComponentInChildren<Renderer>().material.color;
            }

            Debug.Log($"[MoodGardenManager] Reflective focus updated to: {card.Title}");
        }
    }
}
