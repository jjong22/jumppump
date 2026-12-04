using Game.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Features.JumpCourse
{
    /// <summary>
    /// Owns run state: respawn point, elapsed time, death count, clear. Course pieces
    /// (checkpoints, kill zone, goal) report to it; it raises <see cref="CourseEvents"/>.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class CourseManager : MonoBehaviour
    {
        [Tooltip("Where a run starts. Its forward is the respawn facing.")]
        [SerializeField] private Transform _startPoint;
        [Tooltip("The player (any component implementing Game.Core.IRespawnable). Used for Restart.")]
        [SerializeField] private MonoBehaviour _player;
        [Tooltip("Actions asset with a 'Player/Restart' action. Empty = project-wide actions.")]
        [SerializeField] private InputActionAsset _actions;

        private IRespawnable _respawnable;
        private InputAction _restartAction;
        private Vector3 _respawnPosition;
        private Quaternion _respawnRotation;
        private Checkpoint _currentCheckpoint;
        private float _startTime;
        private float _finishTime;

        public float ElapsedTime => IsCleared ? _finishTime : Time.time - _startTime;
        public int DeathCount { get; private set; }
        public bool IsCleared { get; private set; }

        private void Awake()
        {
            _respawnable = _player as IRespawnable;
            if (_player != null && _respawnable == null)
            {
                Debug.LogError($"{name}: '{_player.name}' does not implement IRespawnable.", this);
            }

            var asset = _actions != null ? _actions : InputSystem.actions;
            _restartAction = asset.FindActionMap("Player", true).FindAction("Restart", true);
        }

        private void OnEnable()
        {
            _restartAction.Enable();
        }

        private void Start()
        {
            RestartRun();
        }

        private void Update()
        {
            if (_restartAction.WasPressedThisFrame())
            {
                RestartRun();
            }
        }

        /// <summary>Back to the start: clears checkpoints, timer and deaths.</summary>
        public void RestartRun()
        {
            if (_currentCheckpoint != null)
            {
                _currentCheckpoint.SetActive(false);
            }

            _currentCheckpoint = null;
            _respawnPosition = _startPoint != null ? _startPoint.position : transform.position;
            _respawnRotation = _startPoint != null ? _startPoint.rotation : transform.rotation;
            DeathCount = 0;
            IsCleared = false;
            _startTime = Time.time;
            _respawnable?.Respawn(_respawnPosition, _respawnRotation);
            CourseEvents.RaiseRunStarted();
        }

        public void ReachCheckpoint(Checkpoint checkpoint)
        {
            if (checkpoint == _currentCheckpoint)
            {
                return;
            }

            if (_currentCheckpoint != null)
            {
                _currentCheckpoint.SetActive(false);
            }

            _currentCheckpoint = checkpoint;
            checkpoint.SetActive(true);
            _respawnPosition = checkpoint.RespawnPosition;
            _respawnRotation = checkpoint.RespawnRotation;
            CourseEvents.RaiseCheckpointReached(checkpoint.Index);
        }

        public void KillPlayer(IRespawnable respawnable)
        {
            DeathCount++;
            respawnable.Respawn(_respawnPosition, _respawnRotation);
            CourseEvents.RaisePlayerDied(DeathCount);
        }

        public void ReachGoal()
        {
            if (IsCleared)
            {
                return;
            }

            _finishTime = Time.time - _startTime;
            IsCleared = true;
            CourseEvents.RaiseGoalReached(_finishTime);
        }
    }
}
