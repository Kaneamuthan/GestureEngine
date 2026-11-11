using UnityEngine;

namespace GestureEngine
{
    public class PartGrabDisplay : MonoBehaviour
    {
        private GUIStyle _style;

        private void OnGUI()
        {
            if (PartGrabController.Instance == null ||
                GestureModeResolver.Instance == null)
            {
                return;
            }

            bool grabbing =
                GestureModeResolver.Instance.RightHandTracked &&
                GestureModeResolver.Instance.RightAction ==
                RightHandAction.Grab;

            if (!grabbing)
                return;

            string name =
                PartGrabController.Instance.GrabbedName;

            if (string.IsNullOrWhiteSpace(name))
                return;

            if (_style == null)
            {
                _style =
                    new GUIStyle(GUI.skin.box)
                    {
                        fontSize = 26,
                        alignment =
                            TextAnchor.MiddleCenter
                    };
            }

            string label =
                LocalizationManager.Instance != null
                    ? LocalizationManager.Instance.Get(
                        "Grabbing")
                    : "Grabbing:";

            GUI.Box(
                new Rect(
                    Screen.width / 2f - 220f,
                    40f,
                    440f,
                    55f),
                label + " " + name,
                _style);
        }
    }
}