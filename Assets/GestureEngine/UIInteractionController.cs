using UnityEngine;

namespace GestureEngine
{
    public class UIInteractionController : MonoBehaviour
    {
        [Header("Undo / Redo Button Positions")]
        [SerializeField] private Rect undoButtonRect = new Rect(30, 300, 160, 80);
        [SerializeField] private Rect redoButtonRect = new Rect(30, 400, 160, 80);

        [Header("Gesture Settings")]
        [SerializeField] private float holdSecondsToTrigger = 0.6f;
        [SerializeField] private float cooldownSeconds = 1.0f;

        [Header("Hand Tracking")]
        [SerializeField] private bool invertX = true;
        [SerializeField] private bool invertHandednessLabels = true;

        [Header("Debug")]
        [SerializeField] private bool showDebugCrosshair = true;

        private float _undoHoverTime = 0f;
        private float _redoHoverTime = 0f;
        private float _lastTriggerTime = -10f;

        private Vector3? _lastFingerPos = null;

        private GUIStyle _buttonStyle;
        private GUIStyle _highlightStyle;
        private Texture2D _highlightTex;

        private const int INDEX_TIP = 8;

        private string GetEffectiveHandedness(string rawLabel)
        {
            if (!invertHandednessLabels)
                return rawLabel;

            if (rawLabel == "Left")
                return "Right";

            if (rawLabel == "Right")
                return "Left";

            return rawLabel;
        }

        private void Update()
        {
            if (HandTrackingBridge.Instance == null)
                return;

            Vector3? fingerScreenPos = GetRightHandIndexFingerScreenPos();

            _lastFingerPos = fingerScreenPos;

            bool overUndo =
                fingerScreenPos.HasValue &&
                undoButtonRect.Contains(
                    new Vector2(
                        fingerScreenPos.Value.x,
                        fingerScreenPos.Value.y
                    )
                );

            bool overRedo =
                fingerScreenPos.HasValue &&
                redoButtonRect.Contains(
                    new Vector2(
                        fingerScreenPos.Value.x,
                        fingerScreenPos.Value.y
                    )
                );

            _undoHoverTime = overUndo
                ? _undoHoverTime + Time.deltaTime
                : 0f;

            _redoHoverTime = overRedo
                ? _redoHoverTime + Time.deltaTime
                : 0f;

            if (Time.time - _lastTriggerTime > cooldownSeconds)
            {
                if (_undoHoverTime >= holdSecondsToTrigger &&
                    UndoRedoManager.Instance != null &&
                    UndoRedoManager.Instance.CanUndo)
                {
                    UndoRedoManager.Instance.Undo();

                    _lastTriggerTime = Time.time;
                    _undoHoverTime = 0f;
                }
                else if (_redoHoverTime >= holdSecondsToTrigger &&
                         UndoRedoManager.Instance != null &&
                         UndoRedoManager.Instance.CanRedo)
                {
                    UndoRedoManager.Instance.Redo();

                    _lastTriggerTime = Time.time;
                    _redoHoverTime = 0f;
                }
            }
        }

        private Vector3? GetRightHandIndexFingerScreenPos()
        {
            var hands = HandTrackingBridge.Instance.Hands;

            foreach (var hand in hands)
            {
                if (!hand.isTracked ||
                    hand.landmarks == null ||
                    hand.landmarks.Length <= INDEX_TIP)
                {
                    continue;
                }

                string effectiveHandedness =
                    GetEffectiveHandedness(hand.handedness);

                if (effectiveHandedness != "Right")
                    continue;

                Vector3 tip = hand.landmarks[INDEX_TIP];

                // Horizontal movement
                float x = (invertX ? 1f - tip.x : tip.x) * Screen.width;

                // FIX:
                // Do NOT invert Y.
                // This makes:
                // Hand UP   -> Box UP
                // Hand DOWN -> Box DOWN
                float y = tip.y * Screen.height;

                return new Vector3(x, y, 0f);
            }

            return null;
        }

        private void OnGUI()
        {
            if (_buttonStyle == null)
            {
                _buttonStyle = new GUIStyle(GUI.skin.box)
                {
                    fontSize = 22,
                    normal =
                    {
                        textColor = Color.white
                    }
                };

                _highlightTex = MakeSolidTexture(
                    new Color(0.3f, 0.7f, 1f, 0.6f)
                );

                _highlightStyle = new GUIStyle(_buttonStyle);
                _highlightStyle.normal.background = _highlightTex;
            }

            bool undoEnabled =
                UndoRedoManager.Instance != null &&
                UndoRedoManager.Instance.CanUndo;

            bool redoEnabled =
                UndoRedoManager.Instance != null &&
                UndoRedoManager.Instance.CanRedo;

            GUI.Box(
                undoButtonRect,
                undoEnabled ? "UNDO" : "UNDO\n(none)",
                _undoHoverTime > 0.05f
                    ? _highlightStyle
                    : _buttonStyle
            );

            GUI.Box(
                redoButtonRect,
                redoEnabled ? "REDO" : "REDO\n(none)",
                _redoHoverTime > 0.05f
                    ? _highlightStyle
                    : _buttonStyle
            );

            if (_undoHoverTime > 0f)
            {
                float pct = Mathf.Clamp01(
                    _undoHoverTime / holdSecondsToTrigger
                );

                GUI.Box(
                    new Rect(
                        undoButtonRect.x,
                        undoButtonRect.yMax + 4,
                        undoButtonRect.width * pct,
                        8
                    ),
                    ""
                );
            }

            if (_redoHoverTime > 0f)
            {
                float pct = Mathf.Clamp01(
                    _redoHoverTime / holdSecondsToTrigger
                );

                GUI.Box(
                    new Rect(
                        redoButtonRect.x,
                        redoButtonRect.yMax + 4,
                        redoButtonRect.width * pct,
                        8
                    ),
                    ""
                );
            }

            if (showDebugCrosshair &&
                _lastFingerPos.HasValue)
            {
                float x = _lastFingerPos.Value.x;
                float y = _lastFingerPos.Value.y;

                GUI.Box(
                    new Rect(
                        x - 10,
                        y - 10,
                        20,
                        20
                    ),
                    ""
                );
            }
        }

        private Texture2D MakeSolidTexture(Color c)
        {
            var tex = new Texture2D(1, 1);

            tex.SetPixel(0, 0, c);
            tex.Apply();

            return tex;
        }
    }
}