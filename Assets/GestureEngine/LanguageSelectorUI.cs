using UnityEngine;

namespace GestureEngine
{
    public class LanguageSelectorUI : MonoBehaviour
    {
        [Header("Button Position")]
        [SerializeField] private float buttonWidth = 170f;
        [SerializeField] private float buttonHeight = 48f;

        [SerializeField] private float rightMargin = 20f;
        [SerializeField] private float bottomMargin = 20f;

        [Header("Expanded Menu")]
        [SerializeField] private float menuSpacing = 6f;

        private bool _expanded;

        private GUIStyle _buttonStyle;
        private GUIStyle _selectedButtonStyle;

        private GUIStyle _menuButtonStyle;
        private GUIStyle _languageTitleStyle;

        private void Awake()
        {
            Debug.Log("LANGUAGE SELECTOR: READY");
        }

        private void OnEnable()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged +=
                    HandleLanguageChanged;
            }
        }

        private void OnDisable()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged -=
                    HandleLanguageChanged;
            }
        }

        private void HandleLanguageChanged()
        {
            Debug.Log(
                "LANGUAGE SELECTOR: UI REFRESHED"
            );
        }

        private void EnsureStyles()
        {
            if (_buttonStyle != null)
                return;

            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };

            _selectedButtonStyle = new GUIStyle(_buttonStyle);

            _menuButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };

            _languageTitleStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
        }

        private void OnGUI()
        {
            EnsureStyles();

            float x =
                Screen.width -
                rightMargin -
                buttonWidth;

            float y =
                Screen.height -
                bottomMargin -
                buttonHeight;

            LocalizationManager localization =
                LocalizationManager.Instance;

            string languageText =
                localization != null
                    ? localization.Get("Language")
                    : "LANGUAGE";

            string currentLanguage =
                localization != null
                    ? localization.GetLanguageName()
                    : "English";

            // -----------------------------------------------------
            // MAIN LANGUAGE BUTTON
            // -----------------------------------------------------

            string buttonText =
                languageText +
                "  •  " +
                currentLanguage;

            if (GUI.Button(
                new Rect(
                    x,
                    y,
                    buttonWidth,
                    buttonHeight
                ),
                buttonText,
                _buttonStyle))
            {
                _expanded = !_expanded;
            }

            if (!_expanded)
                return;

            // -----------------------------------------------------
            // EXPANDED MENU
            // -----------------------------------------------------

            float menuY =
                y -
                (
                    buttonHeight * 3f
                    + menuSpacing * 3f
                    + 10f
                );

            float menuHeight =
                buttonHeight * 3f
                + menuSpacing * 3f
                + 10f;

            GUI.Box(
                new Rect(
                    x - 10f,
                    menuY,
                    buttonWidth + 20f,
                    menuHeight
                ),
                ""
            );

            float currentY =
                menuY + 5f;

            // ENGLISH
            if (DrawLanguageButton(
                "English",
                GEngineLanguage.English,
                x,
                currentY,
                localization))
            {
                _expanded = false;
            }

            currentY += buttonHeight + menuSpacing;

            // TAMIL
            if (DrawLanguageButton(
                "தமிழ்",
                GEngineLanguage.Tamil,
                x,
                currentY,
                localization))
            {
                _expanded = false;
            }

            currentY += buttonHeight + menuSpacing;

            // HINDI
            if (DrawLanguageButton(
                "हिन्दी",
                GEngineLanguage.Hindi,
                x,
                currentY,
                localization))
            {
                _expanded = false;
            }
        }

        private bool DrawLanguageButton(
            string label,
            GEngineLanguage language,
            float x,
            float y,
            LocalizationManager localization)
        {
            bool selected =
                localization != null &&
                localization.CurrentLanguage == language;

            GUIStyle style =
                selected
                    ? _selectedButtonStyle
                    : _menuButtonStyle;

            if (GUI.Button(
                new Rect(
                    x,
                    y,
                    buttonWidth,
                    buttonHeight
                ),
                selected
                    ? "✓  " + label
                    : label,
                style))
            {
                if (localization != null)
                {
                    localization.SetLanguage(language);

                    SpeakLanguageChange(language);
                }

                return true;
            }

            return false;
        }

        private void SpeakLanguageChange(
            GEngineLanguage language)
        {
            if (VoiceAIAssistant.Instance == null)
                return;

            switch (language)
            {
                case GEngineLanguage.Tamil:

                    VoiceAIAssistant.Instance.SpeakText(
                        "மொழி தமிழ் ஆக மாற்றப்பட்டது."
                    );

                    break;

                case GEngineLanguage.Hindi:

                    VoiceAIAssistant.Instance.SpeakText(
                        "भाषा हिंदी में बदल दी गई है।"
                    );

                    break;

                default:

                    VoiceAIAssistant.Instance.SpeakText(
                        "Language changed to English."
                    );

                    break;
            }
        }
    }
}