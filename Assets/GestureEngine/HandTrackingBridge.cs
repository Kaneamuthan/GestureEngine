using Mediapipe.Tasks.Vision.HandLandmarker;
using UnityEngine;

namespace GestureEngine
{
    public class HandTrackingBridge : MonoBehaviour
    {
        public static HandTrackingBridge Instance { get; private set; }

        private const int WRIST = 0;
        private const int THUMB_TIP = 4;
        private const int INDEX_PIP = 6, INDEX_TIP = 8;
        private const int MIDDLE_MCP = 9, MIDDLE_PIP = 10, MIDDLE_TIP = 12;
        private const int RING_PIP = 14, RING_TIP = 16;
        private const int PINKY_PIP = 18, PINKY_TIP = 20;

        [Header("Pose Detection Thresholds")]
        [SerializeField] private float pinchThreshold = 0.3f;
        [SerializeField] private int poseHoldFrames = 5;
        [SerializeField] private int oneShotHoldFrames = 10;

        public struct HandState
        {
            public bool isTracked;
            public string handedness;
            public Vector3[] landmarks;
            public bool isThumbIndexPinch;
            public bool isThumbMiddlePinch;
            public bool isThumbRingPinch;
            public bool isThumbPinkyPinch;
            public bool isOpenHand;
            public bool isFist;
        }

        public HandState[] Hands = new HandState[2] { new HandState(), new HandState() };

        private readonly object _lock = new object();
        private HandLandmarkerResult _latestResult;
        private bool _hasNewResult;

        private int[] _thumbIndexCounter = new int[2];
        private int[] _thumbMiddleCounter = new int[2];
        private int[] _thumbRingCounter = new int[2];
        private int[] _thumbPinkyCounter = new int[2];
        private int[] _openCounter = new int[2];
        private int[] _fistCounter = new int[2];

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void SubmitResult(HandLandmarkerResult result)
        {
            lock (_lock)
            {
                _latestResult = result;
                _hasNewResult = true;
            }
        }

        private void Update()
        {
            HandLandmarkerResult result;
            lock (_lock)
            {
                if (!_hasNewResult) return;
                result = _latestResult;
                _hasNewResult = false;
            }
            ProcessResult(result);
        }

        private void ProcessResult(HandLandmarkerResult result)
        {
            for (int i = 0; i < 2; i++) Hands[i].isTracked = false;

            if (result.handLandmarks == null) return;

            int count = Mathf.Min(result.handLandmarks.Count, 2);
            for (int i = 0; i < count; i++)
            {
                var landmarkList = result.handLandmarks[i];
                var points = new Vector3[landmarkList.landmarks.Count];
                for (int j = 0; j < landmarkList.landmarks.Count; j++)
                {
                    var lm = landmarkList.landmarks[j];
                    points[j] = new Vector3(lm.x, lm.y, lm.z);
                }

                string handedness = "Unknown";
                if (result.handedness != null && i < result.handedness.Count &&
                    result.handedness[i].categories.Count > 0)
                {
                    handedness = result.handedness[i].categories[0].categoryName;
                }

                Hands[i].isTracked = true;
                Hands[i].handedness = handedness;
                Hands[i].landmarks = points;

                ClassifyPose(i, points);
            }
        }

        private void ClassifyPose(int handIndex, Vector3[] p)
        {
            float handScale = Vector3.Distance(p[WRIST], p[MIDDLE_MCP]);
            if (handScale < 0.0001f) handScale = 0.0001f;

            float thumbIndexDist = Vector3.Distance(p[THUMB_TIP], p[INDEX_TIP]) / handScale;
            float thumbMiddleDist = Vector3.Distance(p[THUMB_TIP], p[MIDDLE_TIP]) / handScale;
            float thumbRingDist = Vector3.Distance(p[THUMB_TIP], p[RING_TIP]) / handScale;
            float thumbPinkyDist = Vector3.Distance(p[THUMB_TIP], p[PINKY_TIP]) / handScale;

            bool indexExtended = Vector3.Distance(p[INDEX_TIP], p[WRIST]) > Vector3.Distance(p[INDEX_PIP], p[WRIST]);
            bool middleExtended = Vector3.Distance(p[MIDDLE_TIP], p[WRIST]) > Vector3.Distance(p[MIDDLE_PIP], p[WRIST]);
            bool ringExtended = Vector3.Distance(p[RING_TIP], p[WRIST]) > Vector3.Distance(p[RING_PIP], p[WRIST]);
            bool pinkyExtended = Vector3.Distance(p[PINKY_TIP], p[WRIST]) > Vector3.Distance(p[PINKY_PIP], p[WRIST]);

            float bestDist = thumbIndexDist;
            int bestFinger = 0;

            if (thumbMiddleDist < bestDist) { bestDist = thumbMiddleDist; bestFinger = 1; }
            if (thumbRingDist < bestDist) { bestDist = thumbRingDist; bestFinger = 2; }
            if (thumbPinkyDist < bestDist) { bestDist = thumbPinkyDist; bestFinger = 3; }

            bool anyPinch = bestDist < pinchThreshold;

            bool thumbIndexPinchRaw = anyPinch && bestFinger == 0 && (middleExtended || ringExtended || pinkyExtended);
            bool thumbMiddlePinchRaw = anyPinch && bestFinger == 1 && (indexExtended || pinkyExtended);
            bool thumbRingPinchRaw = anyPinch && bestFinger == 2 && indexExtended;
            bool thumbPinkyPinchRaw = anyPinch && bestFinger == 3 && indexExtended;

            bool openRaw = indexExtended && middleExtended && ringExtended && pinkyExtended && !anyPinch;
            bool fistRaw = !indexExtended && !middleExtended && !ringExtended && !pinkyExtended;

            Hands[handIndex].isThumbIndexPinch = UpdateHysteresis(ref _thumbIndexCounter[handIndex], thumbIndexPinchRaw, poseHoldFrames);
            Hands[handIndex].isThumbMiddlePinch = UpdateHysteresis(ref _thumbMiddleCounter[handIndex], thumbMiddlePinchRaw, poseHoldFrames);
            Hands[handIndex].isThumbRingPinch = UpdateHysteresis(ref _thumbRingCounter[handIndex], thumbRingPinchRaw, oneShotHoldFrames);
            Hands[handIndex].isThumbPinkyPinch = UpdateHysteresis(ref _thumbPinkyCounter[handIndex], thumbPinkyPinchRaw, oneShotHoldFrames);
            Hands[handIndex].isOpenHand = UpdateHysteresis(ref _openCounter[handIndex], openRaw, poseHoldFrames);
            Hands[handIndex].isFist = UpdateHysteresis(ref _fistCounter[handIndex], fistRaw, poseHoldFrames);
        }

        private bool UpdateHysteresis(ref int counter, bool rawState, int requiredFrames)
        {
            if (rawState) counter = Mathf.Min(counter + 1, requiredFrames);
            else counter = Mathf.Max(counter - 1, 0);
            return counter >= requiredFrames;
        }
    }
}