using System;
using UnityEngine;

namespace GestureEngine
{
    public class PartGrabController : MonoBehaviour
    {
        public static PartGrabController Instance { get; private set; }

        [Header("References")]
        [SerializeField] private Camera cam;
        [SerializeField] private Transform engineRoot;
        [SerializeField] private ExplodeManager explodeManager;

        [Header("Settings")]
        [SerializeField] private float assembledThreshold = 0.05f;
        [SerializeField] private float nearestPartScreenThreshold = 200f;
        [SerializeField] private float wholeEngineDragDistance = 3f;
        [SerializeField] private bool invertDragX = true;

        [Header("Grab Zoom Effect")]
        [SerializeField] private float grabScaleMultiplier = 1.15f;
        [SerializeField] private float scaleEaseSpeed = 8f;

        public string GrabbedName { get; private set; } = "";
        public bool IsGrabbingWholeEngine { get; private set; }
        public PartInfoEntry GrabbedInfo { get; private set; }
        public Transform GrabbedTransform => _grabbedTransform;

        private Transform _grabbedTransform;
        private bool _grabbingWholeEngine;
        private Vector3 _lastHandScreenPos;
        private Vector3 _originalScale;
        private bool _hasOriginalScale;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (cam == null)
                cam = Camera.main;
        }

        private void Update()
        {
            if (GestureModeResolver.Instance == null || cam == null)
            {
                ReleaseGrab();
                return;
            }

            if (engineRoot == null)
            {
                ReleaseGrab();
                return;
            }

            bool rightHandGrabbing =
                GestureModeResolver.Instance.RightHandTracked &&
                GestureModeResolver.Instance.RightAction == RightHandAction.Grab;

            if (!rightHandGrabbing)
            {
                ReleaseGrab();
                return;
            }

            var activeHand =
                GestureModeResolver.Instance.RightHandState;

            if (activeHand.landmarks == null ||
                activeHand.landmarks.Length < 9)
            {
                ReleaseGrab();
                return;
            }

            Vector3 thumb = activeHand.landmarks[4];
            Vector3 index = activeHand.landmarks[8];

            Vector3 normalizedPinch =
                (thumb + index) * 0.5f;

            float screenX =
                (invertDragX
                    ? 1f - normalizedPinch.x
                    : normalizedPinch.x) *
                Screen.width;

            float screenY =
                (1f - normalizedPinch.y) *
                Screen.height;

            Vector3 handScreenPos =
                new Vector3(screenX, screenY, 0f);

            if (_grabbedTransform == null)
            {
                if (UndoRedoManager.Instance != null)
                    UndoRedoManager.Instance.PushState();

                bool assembled =
                    explodeManager == null ||
                    explodeManager.ExplosionProgress < assembledThreshold;

                if (assembled)
                {
                    _grabbedTransform = engineRoot;
                    _grabbingWholeEngine = true;
                    IsGrabbingWholeEngine = true;
                    GrabbedInfo = null;
                    GrabbedName = GetEngineDisplayName();
                    _hasOriginalScale = false;
                }
                else
                {
                    Transform nearest =
                        FindNearestPart(handScreenPos);

                    if (nearest != null)
                    {
                        _grabbedTransform = nearest;
                        _grabbingWholeEngine = false;
                        IsGrabbingWholeEngine = false;

                        if (explodeManager != null)
                            explodeManager.SetPartGrabbed(nearest, true);

                        _originalScale = nearest.localScale;
                        _hasOriginalScale = true;

                        GrabbedInfo =
                            PartInfoDatabase.Instance != null
                                ? PartInfoDatabase.Instance.GetInfo(nearest.name)
                                : null;

                        GrabbedName =
                            GetLocalizedPartName(nearest);
                    }
                    else
                    {
                        GrabbedName = "";
                        GrabbedInfo = null;
                        _hasOriginalScale = false;
                    }
                }

                _lastHandScreenPos = handScreenPos;
                return;
            }

            Vector3 screenDelta =
                handScreenPos - _lastHandScreenPos;

            _lastHandScreenPos = handScreenPos;

            float distanceFromCam =
                _grabbingWholeEngine
                    ? Vector3.Distance(
                        cam.transform.position,
                        _grabbedTransform.position)
                    : wholeEngineDragDistance;

            if (distanceFromCam < 0.01f)
                distanceFromCam = wholeEngineDragDistance;

            float worldUnitsPerPixel =
                2f *
                distanceFromCam *
                Mathf.Tan(
                    cam.fieldOfView *
                    0.5f *
                    Mathf.Deg2Rad) /
                Screen.height;

            Vector3 move =
                cam.transform.right *
                (screenDelta.x * worldUnitsPerPixel) +
                cam.transform.up *
                (screenDelta.y * worldUnitsPerPixel);

            _grabbedTransform.position += move;
        }

        private void LateUpdate()
        {
            if (_grabbedTransform != null &&
                !_grabbingWholeEngine &&
                _hasOriginalScale)
            {
                Vector3 target =
                    _originalScale * grabScaleMultiplier;

                _grabbedTransform.localScale =
                    Vector3.Lerp(
                        _grabbedTransform.localScale,
                        target,
                        Time.deltaTime * scaleEaseSpeed);
            }
        }

        private Transform FindNearestPart(Vector3 handScreenPos)
        {
            if (explodeManager == null)
                return null;

            Transform best = null;
            float bestScreenDist = nearestPartScreenThreshold;
            float bestCamDist = float.MaxValue;

            foreach (Transform part in explodeManager.GetAllParts())
            {
                if (part == null)
                    continue;

                Vector3 sp =
                    cam.WorldToScreenPoint(part.position);

                if (sp.z < 0)
                    continue;

                float screenDist =
                    Vector2.Distance(
                        new Vector2(sp.x, sp.y),
                        new Vector2(
                            handScreenPos.x,
                            handScreenPos.y));

                if (screenDist > nearestPartScreenThreshold)
                    continue;

                float camDist = sp.z;

                if (best == null)
                {
                    best = part;
                    bestScreenDist = screenDist;
                    bestCamDist = camDist;
                    continue;
                }

                bool currentClose = screenDist < 40f;
                bool bestClose = bestScreenDist < 40f;

                if (currentClose && bestClose)
                {
                    if (camDist < bestCamDist)
                    {
                        best = part;
                        bestScreenDist = screenDist;
                        bestCamDist = camDist;
                    }
                }
                else if (currentClose)
                {
                    best = part;
                    bestScreenDist = screenDist;
                    bestCamDist = camDist;
                }
                else if (!bestClose && screenDist < bestScreenDist)
                {
                    best = part;
                    bestScreenDist = screenDist;
                    bestCamDist = camDist;
                }
            }

            return best;
        }

        private string GetEngineDisplayName()
        {
            if (EngineInfo.Instance != null)
                return EngineInfo.Instance.GetEngineName();

            return GetLocalizedText(
                "V8 Combustion Engine",
                "V8 எரிப்பு இயந்திரம்",
                "V8 दहन इंजन");
        }

        private string GetLocalizedPartName(Transform part)
        {
            if (part == null)
                return "";

            if (PartInfoDatabase.Instance != null)
            {
                PartInfoEntry info =
                    PartInfoDatabase.Instance.GetInfo(part.name);

                if (info != null)
                    return info.GetDisplayName();
            }

            return GetDisplayName(part);
        }

        private string GetDisplayName(Transform leaf)
        {
            if (leaf == null)
                return "";

            Transform current = leaf;

            while (current != null &&
                   current != engineRoot.parent)
            {
                string n = current.name;

                if (!IsGenericName(n))
                    return n;

                current = current.parent;
            }

            return leaf.name;
        }

        private bool IsGenericName(string n)
        {
            if (string.IsNullOrEmpty(n))
                return true;

            if (n.StartsWith("Object_",
                StringComparison.OrdinalIgnoreCase))
                return true;

            if (n.StartsWith("Sketchfab_model",
                StringComparison.OrdinalIgnoreCase))
                return true;

            if (n.Equals("root",
                StringComparison.OrdinalIgnoreCase) ||
                n.Equals("scene",
                    StringComparison.OrdinalIgnoreCase) ||
                n.Equals("GLTF_SceneRootNode",
                    StringComparison.OrdinalIgnoreCase))
                return true;

            if (n.Length > 20 && IsMostlyHex(n))
                return true;

            return false;
        }

        private bool IsMostlyHex(string s)
        {
            int hexCount = 0;

            foreach (char c in s)
            {
                if (Uri.IsHexDigit(c))
                    hexCount++;
            }

            return hexCount >= s.Length - 2;
        }

        private string GetLocalizedText(
            string english,
            string tamil,
            string hindi)
        {
            if (LocalizationManager.Instance == null)
                return english;

            string language =
                LocalizationManager.Instance.CurrentLanguage.ToString();

            if (language.Equals(
                "Tamil",
                StringComparison.OrdinalIgnoreCase))
                return tamil;

            if (language.Equals(
                "Hindi",
                StringComparison.OrdinalIgnoreCase))
                return hindi;

            return english;
        }

        private void ReleaseGrab()
        {
            if (_grabbedTransform != null &&
                !_grabbingWholeEngine)
            {
                if (explodeManager != null)
                {
                    explodeManager.SetPartGrabbed(
                        _grabbedTransform,
                        false);
                }

                if (_hasOriginalScale)
                    _grabbedTransform.localScale = _originalScale;
            }

            _grabbedTransform = null;
            _grabbingWholeEngine = false;
            IsGrabbingWholeEngine = false;
            GrabbedName = "";
            GrabbedInfo = null;
            _hasOriginalScale = false;
        }
    }
}