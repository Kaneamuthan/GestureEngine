using UnityEngine;
using UnityEngine.Windows.Speech;
using System;

namespace GestureEngine
{
    public class NovaWakeWord : MonoBehaviour
    {
        public static NovaWakeWord Instance { get; private set; }

        [Header("Wake Word")]
        [SerializeField] private string wakeWord = "Hey Nova";

        [Header("Listening")]
        [SerializeField] private float listeningDuration = 15f;

        private KeywordRecognizer _keywordRecognizer;

        private bool _novaActive;
        private float _listeningEndTime;

        // =========================================================
        // AWAKE
        // =========================================================

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _novaActive = false;
        }

        // =========================================================
        // START
        // =========================================================

        private void Start()
        {
            StartWakeWordRecognition();
        }

        // =========================================================
        // UPDATE
        // =========================================================

        private void Update()
        {
            if (!_novaActive)
                return;

            // Keep Nova active while AI is processing.
            if (NovaMultilingualAI.Instance != null &&
                NovaMultilingualAI.Instance.IsProcessing())
            {
                ExtendListening();
                return;
            }

            if (Time.unscaledTime >= _listeningEndTime)
            {
                UnityEngine.Debug.Log(
                    "[Nova] Listening timeout reached."
                );

                DeactivateNova();
            }
        }

        // =========================================================
        // START WAKE WORD
        // =========================================================

        private void StartWakeWordRecognition()
        {
            StopWakeWordRecognition();

            try
            {
                _keywordRecognizer =
                    new KeywordRecognizer(
                        new[] { wakeWord },
                        ConfidenceLevel.Medium
                    );

                _keywordRecognizer.OnPhraseRecognized +=
                    OnWakeWordRecognized;

                _keywordRecognizer.Start();

                UnityEngine.Debug.Log(
                    "[Nova] Waiting for wake word: " +
                    wakeWord
                );
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError(
                    "[Nova] Failed to start wake-word recognition: " +
                    ex.Message
                );
            }
        }

        // =========================================================
        // STOP WAKE WORD
        // =========================================================

        private void StopWakeWordRecognition()
        {
            if (_keywordRecognizer == null)
                return;

            try
            {
                _keywordRecognizer.OnPhraseRecognized -=
                    OnWakeWordRecognized;

                if (_keywordRecognizer.IsRunning)
                {
                    _keywordRecognizer.Stop();
                }

                _keywordRecognizer.Dispose();
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning(
                    "[Nova] Wake-word shutdown warning: " +
                    ex.Message
                );
            }

            _keywordRecognizer = null;
        }

        // =========================================================
        // WAKE WORD DETECTED
        // =========================================================

        private void OnWakeWordRecognized(
            PhraseRecognizedEventArgs args)
        {
            string recognized =
                args.text.Trim();

            UnityEngine.Debug.Log(
                "[Nova] Wake word recognized: " +
                recognized
            );

            if (!recognized.Equals(
                wakeWord,
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            ActivateNova();
        }

        // =========================================================
        // ACTIVATE NOVA
        // =========================================================

        public void ActivateNova()
        {
            if (_novaActive)
            {
                ExtendListening();

                return;
            }

            _novaActive = true;

            ExtendListening();

            // Stop "Hey Nova" listener.
            StopWakeWordRecognition();

            UnityEngine.Debug.Log(
                "[Nova] ACTIVE"
            );

            // -----------------------------------------------------
            // START COMMAND LISTENER
            // -----------------------------------------------------

            if (VoiceCommandController.Instance != null)
            {
                VoiceCommandController.Instance
                    .SetVoiceListening(true);

                UnityEngine.Debug.Log(
                    "[Nova] VoiceCommandController started."
                );
            }
            else
            {
                UnityEngine.Debug.LogWarning(
                    "[Nova] VoiceCommandController instance not found."
                );
            }

            // -----------------------------------------------------
            // START AI MICROPHONE
            // -----------------------------------------------------

            if (NovaMultilingualAI.Instance != null)
            {
                UnityEngine.Debug.Log(
                    "[Nova] Starting AI microphone..."
                );

                NovaMultilingualAI.Instance
                    .StartNovaListening();
            }
            else
            {
                UnityEngine.Debug.LogError(
                    "[Nova] NovaMultilingualAI instance NOT FOUND!"
                );
            }

            // -----------------------------------------------------
            // SPEECH OUTPUT
            // -----------------------------------------------------

            if (VoiceAIAssistant.Instance != null)
            {
                VoiceAIAssistant.Instance
                    .SetAIListening(true);

                // Short activation message only.
                VoiceAIAssistant.Instance
                    .SpeakText(
                        GetLocalizedActivationMessage()
                    );
            }
            else
            {
                UnityEngine.Debug.LogWarning(
                    "[Nova] VoiceAIAssistant instance not found."
                );
            }
        }

        // =========================================================
        // EXTEND LISTENING
        // =========================================================

        public void ExtendListening()
        {
            _listeningEndTime =
                Time.unscaledTime +
                Mathf.Max(
                    1f,
                    listeningDuration
                );
        }

        // =========================================================
        // DEACTIVATE NOVA
        // =========================================================

        public void DeactivateNova()
        {
            if (!_novaActive)
            {
                ResumeWakeWordListening();
                return;
            }

            _novaActive = false;

            UnityEngine.Debug.Log(
                "[Nova] DEACTIVATING"
            );

            StopNovaSystems();

            ResumeWakeWordListening();

            UnityEngine.Debug.Log(
                "[Nova] INACTIVE - waiting for Hey Nova"
            );
        }

        // =========================================================
        // EXIT NOVA
        // =========================================================

        public void ExitNova()
        {
            UnityEngine.Debug.Log(
                "[Nova] EXIT NOVA COMMAND RECEIVED"
            );

            _novaActive = false;

            StopNovaSystems();

            ResumeWakeWordListening();

            // Short exit message.
            if (VoiceAIAssistant.Instance != null)
            {
                VoiceAIAssistant.Instance
                    .SpeakText(
                        GetLocalizedExitMessage()
                    );
            }

            UnityEngine.Debug.Log(
                "[Nova] EXITED - waiting for Hey Nova"
            );
        }

        // =========================================================
        // STOP NOVA SYSTEMS
        // =========================================================

        private void StopNovaSystems()
        {
            // Stop AI microphone.
            if (NovaMultilingualAI.Instance != null)
            {
                NovaMultilingualAI.Instance
                    .StopNovaListening();

                UnityEngine.Debug.Log(
                    "[Nova] AI microphone stopped."
                );
            }

            // Stop command recognition.
            if (VoiceCommandController.Instance != null)
            {
                VoiceCommandController.Instance
                    .SetVoiceListening(false);
            }

            // Stop AI assistant listening.
            if (VoiceAIAssistant.Instance != null)
            {
                VoiceAIAssistant.Instance
                    .SetAIListening(false);

                VoiceAIAssistant.Instance
                    .StopSpeaking();
            }
        }

        // =========================================================
        // RESUME WAKE WORD
        // =========================================================

        public void ResumeWakeWordListening()
        {
            _novaActive = false;

            // Stop AI microphone.
            if (NovaMultilingualAI.Instance != null)
            {
                NovaMultilingualAI.Instance
                    .StopNovaListening();
            }

            // Stop normal voice commands.
            if (VoiceCommandController.Instance != null)
            {
                VoiceCommandController.Instance
                    .SetVoiceListening(false);
            }

            // Start ONLY Hey Nova recognition.
            StartWakeWordRecognition();

            UnityEngine.Debug.Log(
                "[Nova] Wake-word mode ACTIVE."
            );

            UnityEngine.Debug.Log(
                "[Nova] Waiting only for: " +
                wakeWord
            );
        }

        // =========================================================
        // STATUS
        // =========================================================

        public bool IsNovaActive()
        {
            return _novaActive;
        }

        // =========================================================
        // ACTIVATION MESSAGE
        // =========================================================

        private string GetLocalizedActivationMessage()
        {
            if (LocalizationManager.Instance == null)
            {
                return "Nova is active. How can I help?";
            }

            switch (
                LocalizationManager.Instance.CurrentLanguage)
            {
                case GEngineLanguage.Tamil:

                    return
                        "நோவா செயல்பாட்டில் உள்ளது. " +
                        "நான் எப்படி உதவ வேண்டும்?";

                case GEngineLanguage.Hindi:

                    return
                        "नोवा सक्रिय है। " +
                        "मैं आपकी कैसे मदद करूँ?";

                case GEngineLanguage.English:
                default:

                    return
                        "Nova is active. How can I help?";
            }
        }

        // =========================================================
        // EXIT MESSAGE
        // =========================================================

        private string GetLocalizedExitMessage()
        {
            if (LocalizationManager.Instance == null)
            {
                return "Nova is inactive.";
            }

            switch (
                LocalizationManager.Instance.CurrentLanguage)
            {
                case GEngineLanguage.Tamil:

                    return
                        "நோவா இப்போது செயலற்ற நிலையில் உள்ளது.";

                case GEngineLanguage.Hindi:

                    return
                        "नोवा अब निष्क्रिय है।";

                case GEngineLanguage.English:
                default:

                    return
                        "Nova is inactive.";
            }
        }

        // =========================================================
        // CLEANUP
        // =========================================================

        private void OnDestroy()
        {
            if (NovaMultilingualAI.Instance != null)
            {
                NovaMultilingualAI.Instance
                    .StopNovaListening();
            }

            StopWakeWordRecognition();

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}