using UnityEngine;

namespace GestureEngine
{
    /// <summary>
    /// Bottom language selector.
    /// Shows a LANGUAGE button at the bottom of the screen.
    /// Clicking it expands English / Tamil / Hindi options.
    /// Default language is English.
    /// </summary>
    public class LanguageSelectionScreen : MonoBehaviour
    {
        [Header("UI Position")]
        [SerializeField] private float buttonWidth = 150f;
        [SerializeField] private float buttonHeight = 45f;
        [SerializeField] private float optionHeight = 40f;
        [SerializeField] private float bottomMargin = 20f;

        [Header("UI")]
        [SerializeField] private bool startExpanded = false;

        private bool _expanded;

        private GUIStyle _mainButtonStyle;
        private GUIStyle _optionButtonStyle;
        private GUIStyle _selectedButtonStyle;

        private void Awake()
        {
            _expanded = startExpanded;
        }

        private void OnEnable()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged += RefreshLanguage;
            }
        }

        private void OnDisable()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged -= RefreshLanguage;
            }
        }

        private void Start()
        {
            _expanded = startExpanded;
        }

        private void RefreshLanguage()
        {
            // UI is redrawn automatically by OnGUI.
        }

        private void CreateStyles()
        {
            if (_mainButtonStyle != null)
                return;

            _mainButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };

            _optionButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 17,
                alignment = TextAnchor.MiddleCenter
            };

            _selectedButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
        }

        private void OnGUI()
        {
            CreateStyles();

            LocalizationManager localization =
                LocalizationManager.Instance;

            string languageButtonText = "LANGUAGE";

            if (localization != null)
            {
                languageButtonText =
                    localization.Get("Language") +
                    ": " +
                    localization.GetLanguageName();
            }

            float x =
                (Screen.width - buttonWidth) * 0.5f;

            float mainY =
                Screen.height -
                bottomMargin -
                buttonHeight;

            Rect mainButtonRect =
                new Rect(
                    x,
                    mainY,
                    buttonWidth,
                    buttonHeight);

            if (GUI.Button(
                mainButtonRect,
                languageButtonText,
                _mainButtonStyle))
            {
                _expanded = !_expanded;
            }

            if (!_expanded)
                return;

            float optionY =
                mainY -
                optionHeight * 3f -
                10f;

            DrawLanguageOption(
                new Rect(
                    x,
                    optionY,
                    buttonWidth,
                    optionHeight),
                "English",
                GEngineLanguage.English,
                localization);

            DrawLanguageOption(
                new Rect(
                    x,
                    optionY + optionHeight,
                    buttonWidth,
                    optionHeight),
                "தமிழ்",
                GEngineLanguage.Tamil,
                localization);

            DrawLanguageOption(
                new Rect(
                    x,
                    optionY + optionHeight * 2f,
                    buttonWidth,
                    optionHeight),
                "हिन्दी",
                GEngineLanguage.Hindi,
                localization);
        }

        private void DrawLanguageOption(
            Rect rect,
            string displayText,
            GEngineLanguage language,
            LocalizationManager localization)
        {
            bool isSelected =
                localization != null &&
                localization.CurrentLanguage == language;

            GUIStyle style =
                isSelected
                    ? _selectedButtonStyle
                    : _optionButtonStyle;

            string text = displayText;

            if (isSelected)
            {
                text += " ✓";
            }

            if (GUI.Button(rect, text, style))
            {
                SelectLanguage(language);
            }
        }

        private void SelectLanguage(GEngineLanguage language)
        {
            if (LocalizationManager.Instance == null)
                return;

            LocalizationManager.Instance.SetLanguage(language);

            _expanded = false;
        }
    }
}