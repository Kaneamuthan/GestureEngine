using UnityEngine;

namespace GestureEngine
{
    public class UserManualDisplay : MonoBehaviour
    {
        private GUIStyle _titleStyle;
        private GUIStyle _sectionStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _hintStyle;

        private void EnsureStyles()
        {
            if (_titleStyle != null)
                return;

            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 26,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true
            };

            _sectionStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 19,
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };

            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                wordWrap = true
            };

            _hintStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter
            };
        }

        private string L(
            string english,
            string tamil,
            string hindi)
        {
            if (LocalizationManager.Instance == null)
                return english;

            switch (LocalizationManager.Instance.CurrentLanguage)
            {
                case GEngineLanguage.Tamil:
                    return tamil;

                case GEngineLanguage.Hindi:
                    return hindi;

                default:
                    return english;
            }
        }

        private void OnGUI()
        {
            if (UserManualController.Instance == null)
                return;

            if (!UserManualController.Instance.IsManualOpen)
                return;

            EnsureStyles();

            float width = Mathf.Min(
                850f,
                Screen.width - 60f);

            float height = Mathf.Min(
                650f,
                Screen.height - 100f);

            float x =
                (Screen.width - width) * 0.5f;

            float y =
                (Screen.height - height) * 0.5f;

            GUI.Box(
                new Rect(x, y, width, height),
                GUIContent.none);

            GUILayout.BeginArea(
                new Rect(
                    x + 25f,
                    y + 20f,
                    width - 50f,
                    height - 40f));

            GUILayout.Label(
                L(
                    "V8 ENGINE - USER MANUAL",
                    "V8 எஞ்சின் - பயனர் கையேடு",
                    "V8 इंजन - उपयोगकर्ता मैनुअल"),
                _titleStyle);

            GUILayout.Space(12);

            GUILayout.Label(
                L(
                    "ENGINE CONTROL",
                    "எஞ்சின் கட்டுப்பாடு",
                    "इंजन नियंत्रण"),
                _sectionStyle);

            GUILayout.Label(
                L(
                    "• Right-hand gestures are used to interact with the engine.\n" +
                    "• Pinch to grab a component.\n" +
                    "• Move the hand to reposition the selected component.\n" +
                    "• Use the two-hand gesture to rotate the engine.",

                    "• வலது கை சைகைகள் எஞ்சினுடன் தொடர்பு கொள்ள பயன்படும்.\n" +
                    "• பிஞ்ச் செய்து ஒரு பாகத்தைப் பிடிக்கவும்.\n" +
                    "• கையை நகர்த்தி தேர்ந்தெடுத்த பாகத்தை மாற்றி அமைக்கவும்.\n" +
                    "• இரண்டு கை சைகையை பயன்படுத்தி எஞ்சினை சுழற்றவும்.",

                    "• दाएँ हाथ के इशारों का उपयोग इंजन के साथ इंटरैक्ट करने के लिए करें।\n" +
                    "• पिंच करके किसी पार्ट को पकड़ें।\n" +
                    "• हाथ को हिलाकर चयनित पार्ट को स्थानांतरित करें।\n" +
                    "• दो हाथों के इशारे से इंजन को घुमाएँ।"),
                _bodyStyle);

            GUILayout.Space(12);

            GUILayout.Label(
                L(
                    "ZOOM",
                    "பெரிதாக்கு / சிறிதாக்கு",
                    "ज़ूम"),
                _sectionStyle);

            GUILayout.Label(
                L(
                    "• Left-hand gesture: move the fingers to control zoom.\n" +
                    "• Zoom In brings the engine closer.\n" +
                    "• Zoom Out moves the engine farther away.",

                    "• இடது கை சைகை மூலம் பெரிதாக்கல் கட்டுப்படுத்தப்படுகிறது.\n" +
                    "• Zoom In எஞ்சினை அருகில் கொண்டு வரும்.\n" +
                    "• Zoom Out எஞ்சினை தொலைவில் நகர்த்தும்.",

                    "• बाएँ हाथ के इशारे से ज़ूम नियंत्रित करें।\n" +
                    "• Zoom In इंजन को पास लाता है।\n" +
                    "• Zoom Out इंजन को दूर ले जाता है।"),
                _bodyStyle);

            GUILayout.Space(12);

            GUILayout.Label(
                L(
                    "SPECIAL COMMANDS",
                    "சிறப்பு கட்டளைகள்",
                    "विशेष कमांड"),
                _sectionStyle);

            GUILayout.Label(
                L(
                    "• Explode - separates the engine components.\n" +
                    "• Reassemble - returns the engine to its assembled state.\n" +
                    "• Reset - resets the engine position.\n" +
                    "• Restore - restores the previous saved state.\n" +
                    "• Freeze - temporarily freezes the current interaction.\n" +
                    "• Undo / Redo - changes the previous action.",

                    "• Explode - எஞ்சின் பாகங்களை பிரித்து காட்டும்.\n" +
                    "• Reassemble - எஞ்சினை மீண்டும் இணைக்கும்.\n" +
                    "• Reset - எஞ்சின் நிலையை மீட்டமைக்கும்.\n" +
                    "• Restore - முன்பு சேமிக்கப்பட்ட நிலையை மீட்டெடுக்கும்.\n" +
                    "• Freeze - தற்போதைய தொடர்பை தற்காலிகமாக நிறுத்தும்.\n" +
                    "• Undo / Redo - முந்தைய செயலை மாற்றும்.",

                    "• Explode - इंजन के पार्ट्स को अलग करता है।\n" +
                    "• Reassemble - इंजन को फिर से जोड़ता है।\n" +
                    "• Reset - इंजन की स्थिति रीसेट करता है।\n" +
                    "• Restore - पिछली सेव की गई स्थिति को पुनर्स्थापित करता है।\n" +
                    "• Freeze - वर्तमान इंटरैक्शन को अस्थायी रूप से रोकता है।\n" +
                    "• Undo / Redo - पिछली कार्रवाई को बदलता है।"),
                _bodyStyle);

            GUILayout.Space(12);

            GUILayout.Label(
                L(
                    "VOICE COMMANDS",
                    "குரல் கட்டளைகள்",
                    "वॉइस कमांड"),
                _sectionStyle);

            GUILayout.Label(
                L(
                    "Say \"Hey Nova\" to activate Nova.\n" +
                    "Then you can say commands such as Explode, Reassemble, Zoom In, Zoom Out, Reset, or Restore.\n" +
                    "You can also ask Nova about the engine or a selected component.",

                    "\"Hey Nova\" என்று சொல்லி நோவாவை செயல்படுத்தவும்.\n" +
                    "பின்னர் Explode, Reassemble, Zoom In, Zoom Out, Reset அல்லது Restore போன்ற கட்டளைகளை சொல்லலாம்.\n" +
                    "எஞ்சின் அல்லது தேர்ந்தெடுத்த பாகத்தைப் பற்றியும் நோவாவிடம் கேட்கலாம்.",

                    "\"Hey Nova\" बोलकर नोवा को सक्रिय करें।\n" +
                    "फिर Explode, Reassemble, Zoom In, Zoom Out, Reset या Restore जैसे कमांड बोलें।\n" +
                    "आप इंजन या चयनित पार्ट के बारे में भी नोवा से पूछ सकते हैं।"),
                _bodyStyle);

            GUILayout.Space(15);

            GUILayout.Label(
                L(
                    "Say \"Hide Manual\" or pinch thumb + pinky again to close.",
                    "\"Hide Manual\" बोलें या கட்டைவிரல் + சுண்டுவிரலை மீண்டும் பிஞ்ச் செய்யவும்.",
                    "\"Hide Manual\" बोलें या अंगूठे + छोटी उंगली को फिर से पिंच करें।"),
                _hintStyle);

            GUILayout.EndArea();
        }
    }
}