using System.Collections.Generic;
using UnityEngine;

namespace GestureEngine
{
    public class SceneState
    {
        public Dictionary<Transform, Vector3> positions;
        public float explosionProgress;
    }

    public class UndoRedoManager : MonoBehaviour
    {
        public static UndoRedoManager Instance { get; private set; }

        [SerializeField] private int maxHistory = 5;

        private Stack<SceneState> _undoStack = new Stack<SceneState>();
        private Stack<SceneState> _redoStack = new Stack<SceneState>();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void PushState()
        {
            if (ExplodeManager.Instance == null) return;

            var state = new SceneState
            {
                positions = ExplodeManager.Instance.CaptureAllPositions(),
                explosionProgress = ExplodeManager.Instance.ExplosionProgress
            };

            _undoStack.Push(state);

            if (_undoStack.Count > maxHistory)
            {
                var temp = new Stack<SceneState>(_undoStack);
                _undoStack = new Stack<SceneState>();
                int skip = temp.Count - maxHistory;
                int i = 0;
                foreach (var s in temp)
                {
                    i++;
                    if (i > skip) _undoStack.Push(s);
                }
            }

            _redoStack.Clear();
        }

        public void Undo()
        {
            if (_undoStack.Count == 0 || ExplodeManager.Instance == null) return;

            var current = new SceneState
            {
                positions = ExplodeManager.Instance.CaptureAllPositions(),
                explosionProgress = ExplodeManager.Instance.ExplosionProgress
            };
            _redoStack.Push(current);

            var previous = _undoStack.Pop();
            ExplodeManager.Instance.ApplyPositions(previous.positions, previous.explosionProgress);
        }

        public void Redo()
        {
            if (_redoStack.Count == 0 || ExplodeManager.Instance == null) return;

            var current = new SceneState
            {
                positions = ExplodeManager.Instance.CaptureAllPositions(),
                explosionProgress = ExplodeManager.Instance.ExplosionProgress
            };
            _undoStack.Push(current);

            var next = _redoStack.Pop();
            ExplodeManager.Instance.ApplyPositions(next.positions, next.explosionProgress);
        }

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;
    }
}