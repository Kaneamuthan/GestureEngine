using UnityEngine;

namespace GestureEngine
{
    /// <summary>
    /// Minimal on-screen readout of the current GestureMode, for diagnosing
    /// cases where the wrong mode fires (e.g. ZoomIn instead of PartGrab).
    /// Attach to any GameObject in the scene.
    /// </summary>
    public class GestureModeDebugHUD : MonoBehaviour
    {
        [SerializeField] private bool show = true;
        private GUIStyle _style;

        private void OnGUI()
        {
            if (!show || GestureModeResolver.Instance == null) return;

            if (_style == null)
            {
                _style = new GUIStyle { fontSize = 24, normal = { textColor = Color.yellow } };
            }

            string mode = GestureModeResolver.Instance.CurrentMode.ToString();
            GUI.Label(new Rect(20, 20, 400, 40), $"Mode: {mode}", _style);
        }
    }
}