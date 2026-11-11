using System;
using System.Diagnostics;
using UnityEngine;

namespace GestureEngine
{
    public class VoiceAIAssistant : MonoBehaviour
    {
        public static VoiceAIAssistant Instance { get; private set; }

        [Header("SPEECH")]
        [SerializeField] private bool enableSpeech = true;

        private Process _speechProcess;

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

            UnityEngine.Debug.Log(
                "[Nova AI] VoiceAIAssistant READY - Speech Output Only"
            );
        }

        // =========================================================
        // LISTENING COMPATIBILITY
        // =========================================================

        public void SetAIListening(bool enabled)
        {
            UnityEngine.Debug.Log(
                "[Nova AI] Listening state = " +
                enabled
            );
        }

        // =========================================================
        // NOVA ACTIVATION
        // =========================================================

        public void ActivateNova()
        {
            SpeakText(
                GetLocalizedText(
                    "Nova is active. How can I help you?",
                    "நோவா செயல்பாட்டில் உள்ளது. நான் உங்களுக்கு எப்படி உதவலாம்?",
                    "नोवा सक्रिय है। मैं आपकी कैसे मदद कर सकता हूँ?"
                )
            );
        }

        // =========================================================
        // NOVA DEACTIVATION
        // =========================================================

        public void DeactivateNova()
        {
            StopSpeaking();
        }

        // =========================================================
        // ENGINE INFORMATION
        // =========================================================

        public void GiveEngineInfo()
        {
            if (EngineInfo.Instance == null)
            {
                SpeakText(
                    GetLocalizedText(
                        "Engine information is not available.",
                        "எஞ்சின் தகவல் கிடைக்கவில்லை.",
                        "इंजन की जानकारी उपलब्ध नहीं है।"
                    )
                );

                return;
            }

            string name =
                Safe(
                    EngineInfo.Instance.GetEngineName()
                );

            string working =
                Safe(
                    EngineInfo.Instance.GetWorking()
                );

            string fuel =
                Safe(
                    EngineInfo.Instance.GetFuelType()
                );

            string description =
                Safe(
                    EngineInfo.Instance.GetDescription()
                );

            string application =
                Safe(
                    EngineInfo.Instance.GetApplication()
                );

            string language =
                GetCurrentLanguage();

            // =====================================================
            // TAMIL
            // =====================================================

            if (language == "Tamil")
            {
                SpeakText(
                    "எஞ்சின் பெயர்: " +
                    name +
                    ". " +

                    "விளக்கம்: " +
                    description +
                    ". " +

                    "எரிபொருள் வகை: " +
                    fuel +
                    ". " +

                    "இது செயல்படும் விதம்: " +
                    working +
                    ". " +

                    "பயன்பாடு: " +
                    application +
                    "."
                );

                return;
            }

            // =====================================================
            // HINDI
            // =====================================================

            if (language == "Hindi")
            {
                SpeakText(
                    "इंजन का नाम: " +
                    name +
                    "। " +

                    "विवरण: " +
                    description +
                    "। " +

                    "ईंधन प्रकार: " +
                    fuel +
                    "। " +

                    "यह इस प्रकार काम करता है: " +
                    working +
                    "। " +

                    "उपयोग: " +
                    application +
                    "।"
                );

                return;
            }

            // =====================================================
            // ENGLISH
            // =====================================================

            SpeakText(
                "Engine name: " +
                name +
                ". " +

                "Description: " +
                description +
                ". " +

                "Fuel type: " +
                fuel +
                ". " +

                "How it works: " +
                working +
                ". " +

                "Application: " +
                application +
                "."
            );
        }

        // =========================================================
        // COMPONENT INFORMATION
        // =========================================================

        public void GiveComponentInfo()
        {
            if (PartGrabController.Instance == null)
            {
                SpeakText(
                    GetLocalizedText(
                        "No component is currently selected.",
                        "தற்போது எந்த பாகமும் தேர்ந்தெடுக்கப்படவில்லை.",
                        "अभी कोई पार्ट चयनित नहीं है।"
                    )
                );

                return;
            }

            PartInfoEntry info =
                PartGrabController.Instance.GrabbedInfo;

            if (info == null)
            {
                string grabbedName =
                    PartGrabController.Instance.GrabbedName;

                if (string.IsNullOrWhiteSpace(
                    grabbedName))
                {
                    SpeakText(
                        GetLocalizedText(
                            "No component is currently selected.",
                            "தற்போது எந்த பாகமும் தேர்ந்தெடுக்கப்படவில்லை.",
                            "अभी कोई पार्ट चयनित नहीं है।"
                        )
                    );
                }
                else
                {
                    SpeakText(
                        grabbedName
                    );
                }

                return;
            }

            string name =
                Safe(
                    info.GetDisplayName()
                );

            string description =
                Safe(
                    info.GetDescription()
                );

            string features =
                Safe(
                    info.GetFeatures()
                );

            string use =
                Safe(
                    info.GetUse()
                );

            string language =
                GetCurrentLanguage();

            // =====================================================
            // TAMIL
            // =====================================================

            if (language == "Tamil")
            {
                SpeakText(
                    "பாகத்தின் பெயர்: " +
                    name +
                    ". " +

                    "விளக்கம்: " +
                    description +
                    ". " +

                    "அம்சங்கள்: " +
                    features +
                    ". " +

                    "பயன்பாடு: " +
                    use +
                    "."
                );

                return;
            }

            // =====================================================
            // HINDI
            // =====================================================

            if (language == "Hindi")
            {
                SpeakText(
                    "पार्ट का नाम: " +
                    name +
                    "। " +

                    "विवरण: " +
                    description +
                    "। " +

                    "विशेषताएँ: " +
                    features +
                    "। " +

                    "उपयोग: " +
                    use +
                    "।"
                );

                return;
            }

            // =====================================================
            // ENGLISH
            // =====================================================

            SpeakText(
                "Part name: " +
                name +
                ". " +

                "Description: " +
                description +
                ". " +

                "Features: " +
                features +
                ". " +

                "Use: " +
                use +
                "."
            );
        }

        // =========================================================
        // HELP
        // =========================================================

        public void GiveHelp()
        {
            SpeakText(
                GetLocalizedText(
                    "",
                    "குரல் கட்டளைகள் மூலம் எஞ்சினை கட்டுப்படுத்த முடியும். எஞ்சின் அல்லது எந்த பாகத்தைப் பற்றியும் என்னிடம் கேட்கலாம்.",
                    "मैं वॉइस कमांड से इंजन को नियंत्रित कर सकता हूँ। आप मुझसे इंजन या किसी भी पार्ट के बारे में पूछ सकते हैं।"
                )
            );
        }

        // =========================================================
        // SPEAK
        // =========================================================

        public void SpeakText(string text)
        {
            if (!enableSpeech)
            {
                UnityEngine.Debug.LogWarning(
                    "[Nova Speech] Speech is disabled."
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                UnityEngine.Debug.LogWarning(
                    "[Nova Speech] Empty speech text."
                );

                return;
            }

            StopCurrentSpeechProcess();

            string language =
                GetCurrentLanguage();

            string culture =
                GetCulture(language);

            UnityEngine.Debug.Log(
                "[Nova Speech] Requested Language = " +
                language +
                " | Culture = " +
                culture
            );

            try
            {
                string escapedText =
                    text.Replace(
                        "'",
                        "''"
                    );

                string escapedCulture =
                    culture.Replace(
                        "'",
                        "''"
                    );

                string script =
                    "$ErrorActionPreference='Stop';" +

                    "Add-Type -AssemblyName System.Speech;" +

                    "$s = New-Object System.Speech.Synthesis.SpeechSynthesizer;" +

                    "$culture = '" +
                    escapedCulture +
                    "';" +

                    "$voiceFound = $false;" +

                    "$voices = $s.GetInstalledVoices();" +

                    "Write-Host 'NOVA VOICES:';" +

                    "foreach($v in $voices) {" +

                    "Write-Host ($v.VoiceInfo.Name + ' | ' + $v.VoiceInfo.Culture.Name);" +

                    "if($v.VoiceInfo.Culture.Name -eq $culture) {" +

                    "$s.SelectVoice($v.VoiceInfo.Name);" +

                    "$voiceFound = $true;" +

                    "Write-Host ('SELECTED VOICE: ' + $v.VoiceInfo.Name);" +

                    "break;" +

                    "}" +

                    "}" +

                    "if(-not $voiceFound) {" +

                    "foreach($v in $voices) {" +

                    "if($v.VoiceInfo.Culture.Name -like ($culture + '*')) {" +

                    "$s.SelectVoice($v.VoiceInfo.Name);" +

                    "$voiceFound = $true;" +

                    "Write-Host ('SELECTED VOICE: ' + $v.VoiceInfo.Name);" +

                    "break;" +

                    "}" +

                    "}" +

                    "}" +

                    "if(-not $voiceFound) {" +

                    "throw ('No installed Windows speech voice found for ' + $culture);" +

                    "}" +

                    "$s.Rate = 0;" +

                    "$s.Volume = 100;" +

                    "$s.Speak('" +

                    escapedText +

                    "');" +

                    "$s.Dispose();";

                ProcessStartInfo psi =
                    new ProcessStartInfo();

                psi.FileName =
                    "powershell.exe";

                psi.Arguments =
                    "-NoProfile " +
                    "-ExecutionPolicy Bypass " +
                    "-Command \"" +
                    script.Replace(
                        "\"",
                        "\\\""
                    ) +
                    "\"";

                psi.CreateNoWindow = true;

                psi.UseShellExecute = false;

                psi.WindowStyle =
                    ProcessWindowStyle.Hidden;

                _speechProcess =
                    Process.Start(psi);

                UnityEngine.Debug.Log(
                    "[Nova Speech] Speaking in " +
                    language +
                    ": " +
                    text
                );
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError(
                    "[Nova Speech] FAILED: " +
                    e.Message
                );
            }
        }

        // =========================================================
        // STOP SPEAKING
        // =========================================================

        public void StopSpeaking()
        {
            StopCurrentSpeechProcess();

            try
            {
                ProcessStartInfo psi =
                    new ProcessStartInfo();

                psi.FileName =
                    "powershell.exe";

                psi.Arguments =
                    "-NoProfile -Command " +
                    "\"Get-Process powershell " +
                    "-ErrorAction SilentlyContinue | " +
                    "Where-Object {$_.MainWindowTitle -eq ''} | " +
                    "Stop-Process -Force " +
                    "-ErrorAction SilentlyContinue\"";

                psi.CreateNoWindow = true;

                psi.UseShellExecute = false;

                psi.WindowStyle =
                    ProcessWindowStyle.Hidden;

                Process.Start(psi);
            }
            catch
            {
            }
        }

        // =========================================================
        // STOP CURRENT SPEECH PROCESS
        // =========================================================

        private void StopCurrentSpeechProcess()
        {
            try
            {
                if (_speechProcess != null)
                {
                    if (!_speechProcess.HasExited)
                    {
                        _speechProcess.Kill();
                    }

                    _speechProcess.Dispose();

                    _speechProcess = null;
                }
            }
            catch
            {
                _speechProcess = null;
            }
        }

        // =========================================================
        // CURRENT LANGUAGE
        // =========================================================

        private string GetCurrentLanguage()
        {
            if (LocalizationManager.Instance == null)
                return "English";

            return
                LocalizationManager.Instance
                    .CurrentLanguage
                    .ToString();
        }

        // =========================================================
        // CULTURE
        // =========================================================

        private string GetCulture(
            string language)
        {
            switch (language)
            {
                case "Tamil":
                    return "ta-IN";

                case "Hindi":
                    return "hi-IN";

                case "English":
                default:
                    return "en-US";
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
            string language =
                GetCurrentLanguage();

            if (language == "Tamil")
                return tamil;

            if (language == "Hindi")
                return hindi;

            return english;
        }

        // =========================================================
        // SAFE TEXT
        // =========================================================

        private string Safe(
            string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "Not available";

            return value.Trim();
        }

        // =========================================================
        // UPDATE
        // =========================================================

        private void Update()
        {
            // Speech output only.
            //
            // VoiceCommandController handles commands.
            // NovaWakeWord handles "Hey Nova".
        }

        // =========================================================
        // DESTROY
        // =========================================================

        private void OnDestroy()
        {
            StopSpeaking();

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}