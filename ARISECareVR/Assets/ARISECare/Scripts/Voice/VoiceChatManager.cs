using UnityEngine;
using System;

namespace ARISECare.Voice
{
    public class VoiceChatManager : MonoBehaviour
    {
        public static VoiceChatManager Instance { get; private set; }

        [Header("Microphone Settings")]
        [SerializeField] private bool isPushToTalk = true;
        [SerializeField] private KeyCode pushToTalkKey = KeyCode.V;
        [SerializeField] private bool isMuted = false;
        [SerializeField] private float micSensitivity = 0.02f;

        [Header("Runtime State")]
        [SerializeField] private bool isTransmitting = false;
        [SerializeField] private float currentVolumeLevel = 0f;

        public event Action<bool> OnMuteStateChanged;
        public event Action<bool> OnTransmissionStateChanged;

        public bool IsMuted => isMuted;
        public bool IsTransmitting => isTransmitting;
        public float VolumeLevel => currentVolumeLevel;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            if (isMuted)
            {
                if (isTransmitting) SetTransmitting(false);
                return;
            }

            if (isPushToTalk)
            {
                bool keyHeld = Input.GetKey(pushToTalkKey);
                if (keyHeld != isTransmitting)
                {
                    SetTransmitting(keyHeld);
                }
            }
            else
            {
                // Voice Activity Detection (simulated level check)
                if (currentVolumeLevel > micSensitivity != isTransmitting)
                {
                    SetTransmitting(currentVolumeLevel > micSensitivity);
                }
            }
        }

        public void SetMute(bool mute)
        {
            isMuted = mute;
            if (isMuted) SetTransmitting(false);
            OnMuteStateChanged?.Invoke(isMuted);
            Debug.Log($"[VoiceChatManager] Mic Muted: {isMuted}");
        }

        private void SetTransmitting(bool active)
        {
            isTransmitting = active;
            OnTransmissionStateChanged?.Invoke(isTransmitting);
        }
    }
}
