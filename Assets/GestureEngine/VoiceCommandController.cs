using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows.Speech;

namespace GestureEngine
{
    public class VoiceCommandController : MonoBehaviour
    {
        public static VoiceCommandController Instance { get; private set; }

        [Header("VOICE COMMANDS")]
        [SerializeField] private bool enableVoice = true;

        [SerializeField]
        private ConfidenceLevel confidenceLevel = ConfidenceLevel.Low;

        [Header("VOICE TIMING")]
        [SerializeField] private float grabDuration = 2f;
        [SerializeField] private float rotateDuration = 2f;
        [SerializeField] private float freezeDuration = 2f;
        [SerializeField] private float zoomDuration = 1.5f;
        [SerializeField] private float explodeDuration = 2f;

        [Header("REASSEMBLE")]
        [SerializeField] private float reassembleProtectionDuration = 2f;

        private KeywordRecognizer _recognizer;

        private Dictionary<string, string> _commands;

        private bool _voiceListening;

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
        }

        // =========================================================
        // START
        // =========================================================

        private void Start()
        {
            if (!enableVoice)
            {
                Debug.Log(
                    "VOICE COMMANDS: Disabled."
                );

                return;
            }

            CreateCommands();

            Debug.Log(
                "VOICE COMMAND CONTROLLER: READY."
            );

            Debug.Log(
                "VOICE COMMANDS will start only after Hey Nova."
            );
        }

        // =========================================================
        // CREATE COMMANDS
        // =========================================================

        private void CreateCommands()
        {
            /*
             * IMPORTANT:
             *
             * The dictionary uses OrdinalIgnoreCase.
             *
             * Therefore:
             *
             * "Exit Nova"
             * "Exit nova"
             *
             * are the SAME key.
             *
             * Never add both.
             */

            _commands =
                new Dictionary<string, string>(
                    StringComparer.OrdinalIgnoreCase)
                {
                    // =================================================
                    // NOVA CONTROL
                    // =================================================

                    { "Exit Nova", "Exit Nova" },
                    { "Nova exit", "Exit Nova" },
                    { "Go to sleep", "Exit Nova" },
                    { "Sleep Nova", "Exit Nova" },

                    // =================================================
                    // ENGINE CONTROL
                    // =================================================

                    { "Explode", "Explode" },
                    { "Open engine", "Explode" },

                    { "Reassemble", "Reassemble" },
                    { "Assemble", "Reassemble" },
                    { "Assemble engine", "Reassemble" },

                    { "Reset", "Reset" },
                    { "Reset engine", "Reset" },

                    { "Grab", "Grab" },
                    { "Grab part", "Grab" },
                    { "Grab engine", "Grab" },

                    { "Rotate", "Rotate" },
                    { "Rotate engine", "Rotate" },

                    { "Freeze", "Freeze" },
                    { "Freeze engine", "Freeze" },

                    // =================================================
                    // UNDO / REDO
                    // =================================================

                    { "Undo", "Undo" },
                    { "Undo last", "Undo" },

                    { "Redo", "Redo" },
                    { "Redo last", "Redo" },

                    // =================================================
                    // ZOOM
                    // =================================================

                    { "Zoom in", "Zoom in" },
                    { "Zoom in engine", "Zoom in" },

                    { "Zoom out", "Zoom out" },
                    { "Zoom out engine", "Zoom out" },

                    // =================================================
                    // MANUAL
                    // =================================================

                    { "Show manual", "Show manual" },
                    { "Open manual", "Show manual" },
                    { "Manual", "Show manual" },

                    { "Hide manual", "Hide manual" },
                    { "Close manual", "Hide manual" },

                    // =================================================
                    // INFORMATION
                    // =================================================

                    { "Engine information", "Engine Info" },
                    { "Engine info", "Engine Info" },
                    { "Tell me about the engine", "Engine Info" },
                    { "Tell me about engine", "Engine Info" },
                    { "What is this engine", "Engine Info" },
                    { "How does the engine work", "Engine Info" },

                    { "Component information", "Component Info" },
                    { "Component info", "Component Info" },
                    { "Part information", "Component Info" },
                    { "Part info", "Component Info" },
                    { "Tell me about this component", "Component Info" },
                    { "Tell me about this part", "Component Info" },
                    { "What is this component", "Component Info" },
                    { "What is this part", "Component Info" },

                    // =================================================
                    // HELP
                    // =================================================

                    { "Help", "Help" },
                    { "What can you do", "Help" },
                    { "What can I say", "Help" },
                    { "Voice help", "Help" }
                };

            Debug.Log(
                "VOICE COMMANDS: " +
                _commands.Count +
                " unique phrases loaded."
            );
        }

        // =========================================================
        // NOVA VOICE LISTENING
        // =========================================================

        public void SetVoiceListening(bool enabled)
        {
            if (!enableVoice)
                return;

            if (_voiceListening == enabled)
                return;

            _voiceListening = enabled;

            if (enabled)
            {
                StartCommandRecognition();
            }
            else
            {
                StopCommandRecognition();
            }
        }

        // =========================================================
        // START RECOGNITION
        // =========================================================

        private void StartCommandRecognition()
        {
            if (_recognizer != null)
            {
                Debug.Log(
                    "VOICE COMMANDS: Already active."
                );

                return;
            }

            if (_commands == null)
            {
                CreateCommands();
            }

            try
            {
                string[] phrases =
                    new List<string>(
                        _commands.Keys
                    ).ToArray();

                if (phrases.Length == 0)
                {
                    Debug.LogError(
                        "VOICE COMMAND ERROR: No phrases available."
                    );

                    _voiceListening = false;

                    return;
                }

                _recognizer =
                    new KeywordRecognizer(
                        phrases,
                        confidenceLevel
                    );

                _recognizer.OnPhraseRecognized +=
                    OnPhraseRecognized;

                _recognizer.Start();

                Debug.Log(
                    "VOICE COMMANDS: ACTIVE"
                );

                Debug.Log(
                    "VOICE COMMANDS: " +
                    phrases.Length +
                    " phrases listening."
                );
            }
            catch (Exception e)
            {
                Debug.LogError(
                    "VOICE COMMAND ERROR: Could not start.\n" +
                    e
                );

                _recognizer = null;
                _voiceListening = false;
            }
        }

        // =========================================================
        // STOP RECOGNITION
        // =========================================================

        private void StopCommandRecognition()
        {
            if (_recognizer == null)
            {
                Debug.Log(
                    "VOICE COMMANDS: STANDBY"
                );

                return;
            }

            try
            {
                _recognizer.OnPhraseRecognized -=
                    OnPhraseRecognized;

                if (_recognizer.IsRunning)
                {
                    _recognizer.Stop();
                }

                _recognizer.Dispose();
            }
            catch (Exception e)
            {
                Debug.LogWarning(
                    "VOICE COMMAND STOP WARNING: " +
                    e.Message
                );
            }

            _recognizer = null;

            Debug.Log(
                "VOICE COMMANDS: STANDBY"
            );
        }

        // =========================================================
        // PHRASE RECOGNIZED
        // =========================================================

        private void OnPhraseRecognized(
            PhraseRecognizedEventArgs args)
        {
            if (!_voiceListening)
                return;

            string phrase =
                args.text.Trim();

            Debug.Log(
                "VOICE COMMAND HEARD: " +
                phrase
            );

            if (_commands == null)
                return;

            if (!_commands.TryGetValue(
                    phrase,
                    out string command))
            {
                Debug.Log(
                    "VOICE COMMAND: Phrase not mapped."
                );

                return;
            }

            Debug.Log(
                "VOICE COMMAND RESOLVED: " +
                command
            );

            // =====================================================
            // EXIT NOVA
            // =====================================================

            if (command.Equals(
                    "Exit Nova",
                    StringComparison.OrdinalIgnoreCase))
            {
                Debug.Log(
                    "VOICE COMMAND: EXIT NOVA"
                );

                ExecuteCommand(command);

                return;
            }

            // =====================================================
            // NORMAL COMMAND
            // =====================================================

            ExecuteCommand(command);

            NovaWakeWord nova =
                NovaWakeWord.Instance;

            if (nova != null &&
                nova.IsNovaActive())
            {
                nova.ExtendListening();
            }
        }

        // =========================================================
        // EXECUTE COMMAND
        // =========================================================

        private void ExecuteCommand(
            string command)
        {
            if (string.IsNullOrWhiteSpace(command))
                return;

            // =====================================================
            // EXIT NOVA
            // =====================================================

            if (command.Equals(
                    "Exit Nova",
                    StringComparison.OrdinalIgnoreCase))
            {
                ExitNova();

                return;
            }

            GestureModeResolver resolver =
                GestureModeResolver.Instance;

            switch (command)
            {
                // =================================================
                // EXPLODE
                // =================================================

                case "Explode":

                    if (resolver != null)
                    {
                        resolver.SetVoiceExplode(
                            0.08f,
                            explodeDuration
                        );

                        Debug.Log(
                            "VOICE ACTION: EXPLODE"
                        );
                    }

                    break;

                // =================================================
                // REASSEMBLE
                // =================================================

                case "Reassemble":

                    if (resolver != null)
                    {
                        resolver.ClearVoiceOverride();

                        Debug.Log(
                            "VOICE: EXPLODE OVERRIDE CLEARED."
                        );
                    }

                    if (ExplodeManager.Instance != null)
                    {
                        ExplodeManager.Instance
                            .ResetToAssembled();

                        ExplodeManager.Instance
                            .StartReassembleProtection(
                                reassembleProtectionDuration
                            );

                        Debug.Log(
                            "VOICE ACTION: REASSEMBLE"
                        );
                    }

                    break;

                // =================================================
                // RESET
                // =================================================

                case "Reset":

                    if (resolver != null)
                    {
                        resolver.ClearVoiceOverride();
                    }

                    if (ExplodeManager.Instance != null)
                    {
                        ExplodeManager.Instance
                            .ResetToAssembled();
                    }

                    Debug.Log(
                        "VOICE ACTION: RESET"
                    );

                    break;

                // =================================================
                // GRAB
                // =================================================

                case "Grab":

                    if (resolver != null)
                    {
                        resolver.SetVoiceGrab(
                            grabDuration
                        );

                        Debug.Log(
                            "VOICE ACTION: GRAB"
                        );
                    }

                    break;

                // =================================================
                // ROTATE
                // =================================================

                case "Rotate":

                    if (resolver != null)
                    {
                        resolver.SetVoiceRotate(
                            rotateDuration
                        );

                        Debug.Log(
                            "VOICE ACTION: ROTATE"
                        );
                    }

                    break;

                // =================================================
                // FREEZE
                // =================================================

                case "Freeze":

                    if (resolver != null)
                    {
                        resolver.SetVoiceFreeze(
                            freezeDuration
                        );

                        Debug.Log(
                            "VOICE ACTION: FREEZE"
                        );
                    }

                    break;

                // =================================================
                // UNDO
                // =================================================

                case "Undo":

                    if (UndoRedoManager.Instance != null)
                    {
                        UndoRedoManager.Instance.Undo();

                        Debug.Log(
                            "VOICE ACTION: UNDO"
                        );
                    }

                    break;

                // =================================================
                // REDO
                // =================================================

                case "Redo":

                    if (UndoRedoManager.Instance != null)
                    {
                        UndoRedoManager.Instance.Redo();

                        Debug.Log(
                            "VOICE ACTION: REDO"
                        );
                    }

                    break;

                // =================================================
                // ZOOM IN
                // =================================================

                case "Zoom in":

                    if (resolver != null)
                    {
                        resolver.SetVoiceZoomIn(
                            zoomDuration
                        );

                        Debug.Log(
                            "VOICE ACTION: ZOOM IN"
                        );
                    }

                    break;

                // =================================================
                // ZOOM OUT
                // =================================================

                case "Zoom out":

                    if (resolver != null)
                    {
                        resolver.SetVoiceZoomOut(
                            zoomDuration
                        );

                        Debug.Log(
                            "VOICE ACTION: ZOOM OUT"
                        );
                    }

                    break;

                // =================================================
                // SHOW MANUAL
                // =================================================

                case "Show manual":

                    ShowManual();

                    break;

                // =================================================
                // HIDE MANUAL
                // =================================================

                case "Hide manual":

                    HideManual();

                    break;

                // =================================================
                // ENGINE INFO
                // =================================================

                case "Engine Info":

                    GiveEngineInfo();

                    break;

                // =================================================
                // COMPONENT INFO
                // =================================================

                case "Component Info":

                    GiveComponentInfo();

                    break;

                // =================================================
                // HELP
                // =================================================

                case "Help":

                    GiveHelp();

                    break;
            }
        }

        // =========================================================
        // EXIT NOVA
        // =========================================================

        private void ExitNova()
        {
            Debug.Log(
                "VOICE ACTION: EXIT NOVA"
            );

            _voiceListening = false;

            StopCommandRecognition();

            NovaWakeWord nova =
                NovaWakeWord.Instance;

            if (nova != null)
            {
                nova.ExitNova();
            }
            else
            {
                Debug.LogWarning(
                    "VOICE: NovaWakeWord instance not found."
                );
            }
        }

        // =========================================================
        // ENGINE INFORMATION
        // =========================================================

        private void GiveEngineInfo()
        {
            VoiceAIAssistant assistant =
                VoiceAIAssistant.Instance;

            if (assistant == null)
            {
                Debug.LogWarning(
                    "VOICE: VoiceAIAssistant not found."
                );

                return;
            }

            assistant.GiveEngineInfo();
        }

        // =========================================================
        // COMPONENT INFORMATION
        // =========================================================

        private void GiveComponentInfo()
        {
            VoiceAIAssistant assistant =
                VoiceAIAssistant.Instance;

            if (assistant == null)
            {
                Debug.LogWarning(
                    "VOICE: VoiceAIAssistant not found."
                );

                return;
            }

            assistant.GiveComponentInfo();
        }

        // =========================================================
        // HELP
        // =========================================================

        private void GiveHelp()
        {
            VoiceAIAssistant assistant =
                VoiceAIAssistant.Instance;

            if (assistant == null)
            {
                Debug.LogWarning(
                    "VOICE: VoiceAIAssistant not found."
                );

                return;
            }

            assistant.GiveHelp();
        }

        // =========================================================
        // SHOW MANUAL
        // =========================================================

        private void ShowManual()
        {
            UserManualController manual =
                UserManualController.Instance;

            if (manual == null)
            {
                manual =
                    FindFirstObjectByType<
                        UserManualController>();
            }

            if (manual != null)
            {
                manual.OpenManual();

                SpeakConfirmation(
                    GetLocalizedText(
                        "The user manual is now open.",
                        "பயனர் கையேடு இப்போது திறக்கப்பட்டுள்ளது.",
                        "यूज़र मैनुअल अब खुला है।"
                    )
                );
            }
        }

        // =========================================================
        // HIDE MANUAL
        // =========================================================

        private void HideManual()
        {
            UserManualController manual =
                UserManualController.Instance;

            if (manual == null)
            {
                manual =
                    FindFirstObjectByType<
                        UserManualController>();
            }

            if (manual != null)
            {
                manual.CloseManual();

                SpeakConfirmation(
                    GetLocalizedText(
                        "The user manual is now closed.",
                        "பயனர் கையேடு இப்போது மூடப்பட்டுள்ளது.",
                        "यूज़र मैनुअल अब बंद है।"
                    )
                );
            }
        }

        // =========================================================
        // SPEECH CONFIRMATION
        // =========================================================

        private void SpeakConfirmation(
            string text)
        {
            VoiceAIAssistant assistant =
                VoiceAIAssistant.Instance;

            if (assistant != null)
            {
                assistant.SpeakText(text);
            }
        }

        // =========================================================
        // LOCALIZED TEXT
        // =========================================================

        private string GetLocalizedText(
            string english,
            string tamil,
            string hindi)
        {
            if (LocalizationManager.Instance == null)
                return english;

            switch (
                LocalizationManager.Instance.CurrentLanguage)
            {
                case GEngineLanguage.Tamil:
                    return tamil;

                case GEngineLanguage.Hindi:
                    return hindi;

                default:
                    return english;
            }
        }

        // =========================================================
        // DESTROY
        // =========================================================

        private void OnDestroy()
        {
            StopCommandRecognition();

            _voiceListening = false;

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}