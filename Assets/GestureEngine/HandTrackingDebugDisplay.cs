using UnityEngine;

namespace GestureEngine
{
    public class HandTrackingDebugDisplay : MonoBehaviour
    {
        private GUIStyle _style;
        private GUIStyle _modeStyle;

        private void OnGUI()
        {
            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label) { fontSize = 20, normal = { textColor = Color.yellow } };
            }
            if (_modeStyle == null)
            {
                _modeStyle = new GUIStyle(_style) { fontSize = 28, normal = { textColor = Color.cyan } };
            }

            if (HandTrackingBridge.Instance == null)
            {
                GUI.Label(new Rect(20, 20, 600, 40), "HandTrackingBridge not found in scene", _style);
                return;
            }

            var hands = HandTrackingBridge.Instance.Hands;
            int y = 20;
            for (int i = 0; i < hands.Length; i++)
            {
                var h = hands[i];
                string line = h.isTracked
                    ? $"Hand {i} ({h.handedness}): Open={h.isOpenHand} ThumbIndex={h.isThumbIndexPinch} ThumbMiddle={h.isThumbMiddlePinch} ThumbRing={h.isThumbRingPinch} ThumbPinky={h.isThumbPinkyPinch} Fist={h.isFist}"
                    : $"Hand {i}: not tracked";
                GUI.Label(new Rect(20, y, 1400, 26), line, _style);
                y += 26;
            }

            if (GestureModeResolver.Instance != null)
            {
                string rightLine = $"RIGHT HAND: tracked={GestureModeResolver.Instance.RightHandTracked}  action={GestureModeResolver.Instance.RightAction}";
                string leftLine = $"LEFT HAND: tracked={GestureModeResolver.Instance.LeftHandTracked}  zoom={GestureModeResolver.Instance.LeftZoom}";

                GUI.Label(new Rect(20, y + 10, 900, 40), rightLine, _modeStyle);
                GUI.Label(new Rect(20, y + 50, 900, 40), leftLine, _modeStyle);
            }
        }
    }
}