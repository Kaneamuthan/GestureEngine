using UnityEngine;

namespace GestureEngine
{
    public class InfoPanelDisplay : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private float panelWidth = 360f;

        [Header("Display")]
        [SerializeField] private bool showEngineInfoWhenWholeEngineGrabbed = true;

        private GUIStyle _titleStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _boxStyle;

        // =========================================================
        // GUI STYLES
        // =========================================================

        private void EnsureStyles()
        {
            if (_titleStyle != null)
                return;

            _boxStyle =
                new GUIStyle(GUI.skin.box);

            _titleStyle =
                new GUIStyle(GUI.skin.label)
                {
                    fontSize = 25,
                    fontStyle = FontStyle.Bold,
                    wordWrap = true
                };

            _labelStyle =
                new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16,
                    fontStyle = FontStyle.Bold,
                    wordWrap = true
                };

            _bodyStyle =
                new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16,
                    wordWrap = true
                };
        }

        // =========================================================
        // LOCALIZATION
        // =========================================================

        private string L(string key)
        {
            if (LocalizationManager.Instance == null)
                return key;

            return LocalizationManager.Instance.Get(key);
        }

        // =========================================================
        // MAIN GUI
        // =========================================================

        private void OnGUI()
        {
            if (GestureModeResolver.Instance == null)
                return;

            if (PartGrabController.Instance == null)
                return;

            bool rightHandTracked =
                GestureModeResolver.Instance.RightHandTracked;

            RightHandAction action =
                GestureModeResolver.Instance.RightAction;

            bool grabbing =
                rightHandTracked &&
                action == RightHandAction.Grab;

            if (!grabbing)
                return;

            EnsureStyles();

            float x =
                Screen.width -
                panelWidth -
                20f;

            float y = 20f;

            float height =
                Screen.height -
                40f;

            GUILayout.BeginArea(
                new Rect(
                    x,
                    y,
                    panelWidth,
                    height),
                _boxStyle);

            GUILayout.Space(10);

            DrawCurrentInformation();

            GUILayout.EndArea();
        }

        // =========================================================
        // SELECT ENGINE OR PART INFORMATION
        // =========================================================

        private void DrawCurrentInformation()
        {
            PartGrabController grab =
                PartGrabController.Instance;

            if (grab == null)
                return;

            // -----------------------------------------------------
            // WHOLE ENGINE
            // -----------------------------------------------------

            if (showEngineInfoWhenWholeEngineGrabbed &&
                grab.IsGrabbingWholeEngine)
            {
                DrawEngineInfo();
                return;
            }

            // -----------------------------------------------------
            // PART
            // -----------------------------------------------------

            DrawPartInfo();
        }

        // =========================================================
        // ENGINE INFORMATION
        // =========================================================

        private void DrawEngineInfo()
        {
            EngineInfo info =
                EngineInfo.Instance;

            if (info == null)
            {
                GUILayout.Label(
                    "EngineInfo component not found.",
                    _bodyStyle);

                return;
            }

            string engineName =
                SafeText(
                    info.GetEngineName(),
                    "V8 Engine");

            string working =
                SafeText(
                    info.GetWorking(),
                    "Engine working information is not available.");

            string fuel =
                SafeText(
                    info.GetFuelType(),
                    "Fuel information is not available.");

            string description =
                SafeText(
                    info.GetDescription(),
                    "Engine description is not available.");

            string application =
                SafeText(
                    info.GetApplication(),
                    "Application information is not available.");

            // -----------------------------------------------------
            // TITLE
            // -----------------------------------------------------

            GUILayout.Label(
                engineName,
                _titleStyle);

            GUILayout.Space(12);

            // -----------------------------------------------------
            // WORKING
            // -----------------------------------------------------

            GUILayout.Label(
                L("Working"),
                _labelStyle);

            GUILayout.Space(2);

            GUILayout.Label(
                working,
                _bodyStyle);

            GUILayout.Space(10);

            // -----------------------------------------------------
            // FUEL TYPE
            // -----------------------------------------------------

            GUILayout.Label(
                L("FuelType"),
                _labelStyle);

            GUILayout.Space(2);

            GUILayout.Label(
                fuel,
                _bodyStyle);

            GUILayout.Space(10);

            // -----------------------------------------------------
            // DESCRIPTION
            // -----------------------------------------------------

            GUILayout.Label(
                L("Description"),
                _labelStyle);

            GUILayout.Space(2);

            GUILayout.Label(
                description,
                _bodyStyle);

            GUILayout.Space(10);

            // -----------------------------------------------------
            // APPLICATION
            // -----------------------------------------------------

            GUILayout.Label(
                L("Application"),
                _labelStyle);

            GUILayout.Space(2);

            GUILayout.Label(
                application,
                _bodyStyle);
        }

        // =========================================================
        // PART INFORMATION
        // =========================================================

        private void DrawPartInfo()
        {
            PartGrabController grab =
                PartGrabController.Instance;

            if (grab == null)
                return;

            PartInfoEntry info =
                grab.GrabbedInfo;

            string name =
                grab.GrabbedName;

            if (string.IsNullOrWhiteSpace(name))
                name = "Component";

            // -----------------------------------------------------
            // TITLE
            // -----------------------------------------------------

            GUILayout.Label(
                name,
                _titleStyle);

            GUILayout.Space(12);

            // -----------------------------------------------------
            // NO DATABASE INFORMATION
            // -----------------------------------------------------

            if (info == null)
            {
                GUILayout.Label(
                    L("NoDetailsYet"),
                    _bodyStyle);

                return;
            }

            string description =
                SafeText(
                    info.GetDescription(),
                    "");

            string features =
                SafeText(
                    info.GetFeatures(),
                    "");

            string use =
                SafeText(
                    info.GetUse(),
                    "");

            // -----------------------------------------------------
            // DESCRIPTION
            // -----------------------------------------------------

            GUILayout.Label(
                L("Description"),
                _labelStyle);

            GUILayout.Space(2);

            GUILayout.Label(
                description,
                _bodyStyle);

            GUILayout.Space(10);

            // -----------------------------------------------------
            // FEATURES
            // -----------------------------------------------------

            GUILayout.Label(
                L("Features"),
                _labelStyle);

            GUILayout.Space(2);

            GUILayout.Label(
                features,
                _bodyStyle);

            GUILayout.Space(10);

            // -----------------------------------------------------
            // USE
            // -----------------------------------------------------

            GUILayout.Label(
                L("Use"),
                _labelStyle);

            GUILayout.Space(2);

            GUILayout.Label(
                use,
                _bodyStyle);
        }

        // =========================================================
        // SAFE TEXT
        // =========================================================

        private string SafeText(
            string value,
            string fallback)
        {
            if (string.IsNullOrWhiteSpace(value))
                return fallback;

            return value.Trim();
        }
    }
}