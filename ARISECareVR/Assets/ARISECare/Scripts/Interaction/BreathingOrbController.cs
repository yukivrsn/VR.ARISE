using UnityEngine;
using TMPro;
using ARISECare.Core;
using ARISECare.Networking;

namespace ARISECare.Interaction
{
    public class BreathingOrbController : MonoBehaviour, IInteractable
    {
        [Header("Orb Geometry & Rendering")]
        [SerializeField] private Transform orbSphere;
        [SerializeField] private Renderer orbRenderer;
        [SerializeField] private ParticleSystem glowParticles;
        [SerializeField] private TextMeshPro phaseInstructionText;
        [SerializeField] private TextMeshPro timerText;

        [Header("Scale Range")]
        [SerializeField] private float minScale = 0.8f;
        [SerializeField] private float maxScale = 2.4f;

        [Header("Phase Colors")]
        [SerializeField] private Color inhaleColor = new Color(0.48f, 0.75f, 0.58f, 0.85f); // Soft Sage Green
        [SerializeField] private Color holdColor = new Color(0.95f, 0.84f, 0.55f, 0.85f);   // Warm Golden Light
        [SerializeField] private Color exhaleColor = new Color(0.38f, 0.65f, 0.85f, 0.85f); // Soft Blue-Teal
        [SerializeField] private Color restColor = new Color(0.60f, 0.55f, 0.75f, 0.85f);   // Gentle Lavender

        [Header("Current Mode")]
        [SerializeField] private BreathingTechnique activeTechnique = BreathingTechnique.BoxBreathing4444;
        [SerializeField] private bool isRunning = true;

        private float cycleTime = 0f;
        private BreathingPhase currentPhase = BreathingPhase.Inhale;

        private void Update()
        {
            if (!isRunning) return;

            // Use networked time if in multiplayer session
            if (NetworkRoomState.Instance != null && NetworkRoomState.Instance.IsSpawned)
            {
                cycleTime = NetworkRoomState.Instance.SharedBreathingTime.Value;
                activeTechnique = (BreathingTechnique)NetworkRoomState.Instance.CurrentBreathingTechnique.Value;
            }
            else
            {
                cycleTime += Time.deltaTime;
            }

            UpdateBreathingCycle();
        }

        private void UpdateBreathingCycle()
        {
            float inhaleDur = 4f, holdFullDur = 4f, exhaleDur = 4f, holdEmptyDur = 4f;

            switch (activeTechnique)
            {
                case BreathingTechnique.BoxBreathing4444:
                    inhaleDur = 4f; holdFullDur = 4f; exhaleDur = 4f; holdEmptyDur = 4f;
                    break;
                case BreathingTechnique.Calming478:
                    inhaleDur = 4f; holdFullDur = 7f; exhaleDur = 8f; holdEmptyDur = 0f;
                    break;
                case BreathingTechnique.GentleDeepBreathing:
                    inhaleDur = 5f; holdFullDur = 0f; exhaleDur = 5f; holdEmptyDur = 0f;
                    break;
            }

            float totalCycle = inhaleDur + holdFullDur + exhaleDur + holdEmptyDur;
            float t = cycleTime % totalCycle;

            float currentScale = minScale;
            Color targetColor = inhaleColor;
            string instruction = "Breathe In Slowly";

            if (t < inhaleDur)
            {
                currentPhase = BreathingPhase.Inhale;
                float progress = t / inhaleDur;
                float eased = Mathf.SmoothStep(0f, 1f, progress);
                currentScale = Mathf.Lerp(minScale, maxScale, eased);
                targetColor = inhaleColor;
                instruction = "Inhale...";
                if (timerText != null) timerText.text = $"{Mathf.CeilToInt(inhaleDur - t)}s";
            }
            else if (t < inhaleDur + holdFullDur)
            {
                currentPhase = BreathingPhase.HoldFull;
                float holdT = t - inhaleDur;
                currentScale = maxScale;
                targetColor = holdColor;
                instruction = "Hold gently...";
                if (timerText != null) timerText.text = $"{Mathf.CeilToInt(holdFullDur - holdT)}s";
            }
            else if (t < inhaleDur + holdFullDur + exhaleDur)
            {
                currentPhase = BreathingPhase.Exhale;
                float exhaleT = t - (inhaleDur + holdFullDur);
                float progress = exhaleT / exhaleDur;
                float eased = Mathf.SmoothStep(0f, 1f, progress);
                currentScale = Mathf.Lerp(maxScale, minScale, eased);
                targetColor = exhaleColor;
                instruction = "Exhale slowly...";
                if (timerText != null) timerText.text = $"{Mathf.CeilToInt(exhaleDur - exhaleT)}s";
            }
            else
            {
                currentPhase = BreathingPhase.HoldEmpty;
                float emptyT = t - (inhaleDur + holdFullDur + exhaleDur);
                currentScale = minScale;
                targetColor = restColor;
                instruction = "Rest...";
                if (timerText != null) timerText.text = $"{Mathf.CeilToInt(holdEmptyDur - emptyT)}s";
            }

            // Apply Scale
            if (orbSphere != null)
            {
                orbSphere.localScale = Vector3.one * currentScale;
            }

            // Apply Color
            if (orbRenderer != null)
            {
                orbRenderer.material.color = Color.Lerp(orbRenderer.material.color, targetColor, Time.deltaTime * 5f);
            }

            // Apply Instruction Text
            if (phaseInstructionText != null)
            {
                phaseInstructionText.text = instruction;
            }
        }

        public string GetInteractionPrompt()
        {
            return $"Change Breathing Pattern (Current: {activeTechnique})";
        }

        public void OnHoverEnter()
        {
            if (orbRenderer != null) orbRenderer.material.SetFloat("_Glossiness", 0.9f);
        }

        public void OnHoverExit()
        {
            if (orbRenderer != null) orbRenderer.material.SetFloat("_Glossiness", 0.5f);
        }

        public void OnInteract(GameObject interactor)
        {
            // Cycle through techniques
            int next = ((int)activeTechnique + 1) % 3;
            activeTechnique = (BreathingTechnique)next;
            cycleTime = 0f;

            if (NetworkRoomState.Instance != null && NetworkRoomState.Instance.IsServer)
            {
                NetworkRoomState.Instance.SetBreathingTechniqueServerRpc(next);
            }
            Debug.Log($"[BreathingOrb] Switched to technique: {activeTechnique}");
        }
    }
}
