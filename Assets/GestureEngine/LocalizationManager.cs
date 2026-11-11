using System;
using System.Collections.Generic;
using UnityEngine;

namespace GestureEngine
{
    public class LocalizationManager : MonoBehaviour
    {
        public static LocalizationManager Instance { get; private set; }

        public GEngineLanguage CurrentLanguage { get; private set; }
            = GEngineLanguage.English;

        public event Action OnLanguageChanged;

        private readonly Dictionary<string, LocalizedText> _texts =
            new Dictionary<string, LocalizedText>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            // ALWAYS English when application starts.
            CurrentLanguage = GEngineLanguage.English;

            BuildTexts();
        }

        private void BuildTexts()
        {
            _texts.Clear();

            Add(
                "Language",
                "LANGUAGE",
                "மொழி",
                "भाषा");

            Add(
                "English",
                "English",
                "ஆங்கிலம்",
                "अंग्रेज़ी");

            Add(
                "Tamil",
                "Tamil",
                "தமிழ்",
                "तमिल");

            Add(
                "Hindi",
                "Hindi",
                "இந்தி",
                "हिंदी");

            Add(
                "ManualTitle",
                "V8 ENGINE - USER MANUAL",
                "V8 எஞ்சின் - பயனர் கையேடு",
                "V8 इंजन - उपयोगकर्ता मैनुअल");

            Add(
                "ManualHint",
                "<< Pinch thumb + pinky (left hand) to open/close User Manual",
                "<< பயனர் கையேட்டை திறக்க/மூட இடது கையின் கட்டைவிரல் + சுண்டுவிரலை இணைக்கவும்",
                "<< यूज़र मैनुअल खोलने/बंद करने के लिए बाएँ हाथ के अंगूठे + छोटी उंगली को पिंच करें");

            Add(
                "ManualOpen",
                "MANUAL OPEN",
                "கையேடு திறந்துள்ளது",
                "मैनुअल खुला है");

            Add(
                "ManualCloseHint",
                "Say \"Hide Manual\" or pinch thumb + pinky again to close",
                "\"Hide Manual\" என்று சொல்லவும் அல்லது கட்டைவிரல் + சுண்டுவிரலை மீண்டும் இணைக்கவும்",
                "\"Hide Manual\" बोलें या अंगूठे + छोटी उंगली को फिर से पिंच करें");

            Add(
                "EngineControl",
                "ENGINE CONTROL",
                "எஞ்சின் கட்டுப்பாடு",
                "इंजन नियंत्रण");

            Add(
                "Zoom",
                "ZOOM",
                "பெரிதாக்கு / சிறிதாக்கு",
                "ज़ूम");

            Add(
                "SpecialCommands",
                "SPECIAL COMMANDS",
                "சிறப்பு கட்டளைகள்",
                "विशेष कमांड");

            Add(
                "Manual",
                "MANUAL",
                "கையேடு",
                "मैनुअल");

            Add(
                "UndoRedo",
                "UNDO / REDO",
                "செயல்தவிர் / மீண்டும் செய்",
                "पूर्ववत / फिर से करें");

            Add(
                "VoiceCommands",
                "VOICE COMMANDS",
                "குரல் கட்டளைகள்",
                "वॉइस कमांड");

            Add(
                "Working",
                "Working",
                "செயல்பாடு",
                "कार्यप्रणाली");

            Add(
                "FuelType",
                "Fuel Type",
                "எரிபொருள் வகை",
                "ईंधन प्रकार");

            Add(
                "Description",
                "Description",
                "விளக்கம்",
                "विवरण");

            Add(
                "Features",
                "Features",
                "அம்சங்கள்",
                "विशेषताएँ");

            Add(
                "Use",
                "Use",
                "பயன்பாடு",
                "उपयोग");

            Add(
                "Application",
                "Application",
                "பயன்பாட்டு துறை",
                "अनुप्रयोग");

            Add(
                "Grabbing",
                "Grabbing:",
                "பிடித்துள்ளது:",
                "पकड़ा गया:");

            Add(
                "UndoLabel",
                "UNDO",
                "செயல்தவிர்",
                "पूर्ववत करें");

            Add(
                "RedoLabel",
                "REDO",
                "மீண்டும் செய்",
                "फिर से करें");

            Add(
                "NoneSuffix",
                "(none)",
                "(எதுவுமில்லை)",
                "(कोई नहीं)");

            Add(
                "NoDetailsYet",
                "No details added for this part yet.",
                "இந்த பாகத்திற்கான விவரங்கள் இன்னும் சேர்க்கப்படவில்லை.",
                "इस पार्ट के लिए अभी विवरण उपलब्ध नहीं है।");

            Add(
                "RightHand",
                "RIGHT HAND",
                "வலது கை",
                "दायाँ हाथ");

            Add(
                "LeftHand",
                "LEFT HAND",
                "இடது கை",
                "बायाँ हाथ");

            Add(
                "Tracked",
                "tracked",
                "கண்காணிக்கப்படுகிறது",
                "ट्रैक செய்யப்படுகிறது");

            Add(
                "NotTracked",
                "not tracked",
                "கண்காணிக்கப்படவில்லை",
                "ट्रैक नहीं किया गया");

            Add(
                "Action",
                "action",
                "செயல்",
                "क्रिया");

            Add(
                "ZoomState",
                "zoom",
                "பெரிதாக்கு",
                "ज़ूम");

            Add(
                "None",
                "None",
                "எதுவுமில்லை",
                "कोई नहीं");

            Add(
                "Grab",
                "Grab",
                "பிடி",
                "पकड़ें");

            Add(
                "Rotate",
                "Rotate",
                "சுழற்று",
                "घुमाएँ");

            Add(
                "Freeze",
                "Freeze",
                "நிறுத்து",
                "स्थिरப்படுத்து");

            Add(
                "Reset",
                "Reset",
                "மீட்டமை",
                "रीसेट");

            Add(
                "Restore",
                "Restore",
                "மீட்டமைத்து மீட்க",
                "पुनर्स्थापित करें");

            Add(
                "ZoomIn",
                "Zoom In",
                "பெரிதாக்கு",
                "ज़ूम इन");

            Add(
                "ZoomOut",
                "Zoom Out",
                "சிறிதாக்கு",
                "ज़ूम आउट");

            Add(
                "Explode",
                "Explode",
                "பிரித்து காட்டு",
                "अलग करें");

            Add(
                "Reassemble",
                "Reassemble",
                "மீண்டும் இணை",
                "पुनः जोड़ें");
        }

        private void Add(
            string key,
            string english,
            string tamil,
            string hindi)
        {
            _texts[key] =
                new LocalizedText(
                    english,
                    tamil,
                    hindi);
        }

        public void SetLanguage(GEngineLanguage language)
        {
            if (language != GEngineLanguage.English &&
                language != GEngineLanguage.Tamil &&
                language != GEngineLanguage.Hindi)
            {
                language = GEngineLanguage.English;
            }

            CurrentLanguage = language;

            OnLanguageChanged?.Invoke();
        }

        public string Get(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return "";

            if (_texts.TryGetValue(key, out LocalizedText value))
            {
                return value.Get(CurrentLanguage);
            }

            return key;
        }

        public string GetLanguageName()
        {
            switch (CurrentLanguage)
            {
                case GEngineLanguage.Tamil:
                    return "தமிழ்";

                case GEngineLanguage.Hindi:
                    return "हिन्दी";

                default:
                    return "English";
            }
        }
    }
}