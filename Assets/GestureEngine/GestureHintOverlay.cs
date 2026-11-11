using UnityEngine;

namespace GestureEngine
{
    public class GestureHintOverlay : MonoBehaviour
    {
        private GUIStyle _titleStyle;
        private GUIStyle _lineStyle;

        private readonly string[] _lines = new string[]
        {
            "Both hands open, move apart/together — Explode / Reassemble",
            "Left hand: thumb+index pinch — Zoom In",
            "Left hand: thumb+middle pinch — Zoom Out",
            "Right hand: thumb+index pinch — Grab part / whole engine",
            "Right hand: thumb+middle pinch — Freeze",
            "Right hand: thumb+ring pinch — Reset to assembled",
            "Right hand: thumb+pinky pinch — Restore last grab snapshot",
            "Either hand: closed fist, drag — Rotate"
        };

        private void OnGUI()
        {
            if (_titleStyle == null)
            {
                _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
                _lineStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, normal = { textColor = new Color(0.85f, 0.85f, 0.85f) } };
            }

            float width = 420f;
            float height = 30f + _lines.Length * 22f;
            float x = Screen.width - width - 20f;
            float y = Screen.height - height - 20f;

            GUI.Box(new Rect(x, y, width, height), "");
            GUI.Label(new Rect(x + 10, y + 5, width - 20, 24), "Gesture Guide", _titleStyle);

            for (int i = 0; i < _lines.Length; i++)
            {
                GUI.Label(new Rect(x + 10, y + 30 + i * 22, width - 20, 22), _lines[i], _lineStyle);
            }
        }
    }
}