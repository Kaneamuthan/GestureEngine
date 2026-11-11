using UnityEngine;

namespace GestureEngine
{
    public class PartHighlighter : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private ExplodeManager explodeManager;
        [SerializeField] private float hoverScreenThreshold = 200f;
        [SerializeField] private Color highlightColor = new Color(1f, 0.85f, 0.2f);
        [SerializeField] private float assembledThreshold = 0.05f;
        [SerializeField] private bool invertX = true;

        private const int THUMB_TIP = 4;
        private const int INDEX_TIP = 8;

        private Renderer _currentHighlighted;
        private Color _originalColor;
        private bool _hasOriginalColor;

        private void Start()
        {
            if (cam == null) cam = Camera.main;
        }

        private void Update()
        {
            if (cam == null || explodeManager == null || HandTrackingBridge.Instance == null)
            {
                ClearHighlight();
                return;
            }

            bool exploded = explodeManager.ExplosionProgress >= assembledThreshold;

            bool currentlyGrabbing = GestureModeResolver.Instance != null
                                      && GestureModeResolver.Instance.RightHandTracked
                                      && GestureModeResolver.Instance.RightAction == RightHandAction.Grab;

            if (!exploded || currentlyGrabbing)
            {
                ClearHighlight();
                return;
            }

            Vector3? handScreenPos = GetRightHandPinchScreenPos();
            if (!handScreenPos.HasValue)
            {
                ClearHighlight();
                return;
            }

            Transform nearest = FindNearestPart(handScreenPos.Value);
            Renderer rend = nearest != null ? nearest.GetComponent<Renderer>() : null;

            if (rend != _currentHighlighted)
            {
                ClearHighlight();
                if (rend != null)
                {
                    _currentHighlighted = rend;
                    if (rend.material.HasProperty("_BaseColor"))
                    {
                        _originalColor = rend.material.GetColor("_BaseColor");
                        _hasOriginalColor = true;
                        rend.material.SetColor("_BaseColor", highlightColor);
                    }
                }
            }
        }

        private Vector3? GetRightHandPinchScreenPos()
        {
            if (GestureModeResolver.Instance == null || !GestureModeResolver.Instance.RightHandTracked)
            {
                return null;
            }

            var hand = GestureModeResolver.Instance.RightHandState;
            if (hand.landmarks == null || hand.landmarks.Length <= INDEX_TIP)
            {
                return null;
            }

            Vector3 mid = (hand.landmarks[THUMB_TIP] + hand.landmarks[INDEX_TIP]) * 0.5f;
            float x = (invertX ? 1f - mid.x : mid.x) * Screen.width;
            float y = (1f - mid.y) * Screen.height;
            return new Vector3(x, y, 0f);
        }

        private Transform FindNearestPart(Vector3 screenPos)
        {
            Transform best = null;
            float bestDist = hoverScreenThreshold;

            foreach (var part in explodeManager.GetAllParts())
            {
                Vector3 sp = cam.WorldToScreenPoint(part.position);
                if (sp.z < 0) continue;
                float d = Vector2.Distance(new Vector2(sp.x, sp.y), new Vector2(screenPos.x, screenPos.y));
                if (d < bestDist)
                {
                    bestDist = d;
                    best = part;
                }
            }
            return best;
        }

        private void ClearHighlight()
        {
            if (_currentHighlighted != null && _hasOriginalColor && _currentHighlighted.material.HasProperty("_BaseColor"))
            {
                _currentHighlighted.material.SetColor("_BaseColor", _originalColor);
            }
            _currentHighlighted = null;
            _hasOriginalColor = false;
        }
    }
}