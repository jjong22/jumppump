using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Features.Player
{
    /// <summary>
    /// Orbit camera around the player: mouse / right-stick look, pitch clamp, smoothed follow,
    /// and a sphere cast that pulls the camera in front of obstacles. Locks the cursor while
    /// playing; Esc unlocks it, clicking in the game view locks it again.
    /// </summary>
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        private const int HitBufferSize = 16;

        [SerializeField] private ThirdPersonCameraSettings _settings;
        [SerializeField] private PlayerController _target;
        [Tooltip("Actions asset with a 'Player' map (Look). Empty = project-wide actions.")]
        [SerializeField] private InputActionAsset _actions;

        private readonly RaycastHit[] _hits = new RaycastHit[HitBufferSize];
        private InputAction _lookAction;
        private Transform _targetTransform;
        private float _yaw;
        private float _pitch;
        private float _currentDistance;
        private Vector3 _pivot;
        private Vector3 _pivotVelocity;

        private void Awake()
        {
            var asset = _actions != null ? _actions : InputSystem.actions;
            _lookAction = asset.FindActionMap("Player", true).FindAction("Look", true);
            if (_target != null)
            {
                _targetTransform = _target.transform;
            }
        }

        private void OnEnable()
        {
            _lookAction.Enable();
            if (_target != null)
            {
                _target.Teleported += Snap;
            }

            LockCursor(true);
        }

        private void OnDisable()
        {
            if (_target != null)
            {
                _target.Teleported -= Snap;
            }

            LockCursor(false);
        }

        private void Start()
        {
            Snap();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                LockCursor(false);
            }

            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            {
                LockCursor(true);
            }
        }

        private void LateUpdate()
        {
            if (_targetTransform == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            ReadLook(dt);

            Vector3 targetPivot = _targetTransform.position + _settings.PivotOffset;
            _pivot = _settings.FollowSmoothTime > 0f
                ? Vector3.SmoothDamp(_pivot, targetPivot, ref _pivotVelocity, _settings.FollowSmoothTime)
                : targetPivot;

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 back = rotation * Vector3.back;
            float allowed = ComputeAllowedDistance(_pivot, back, _settings.Distance);

            // Pull in instantly when blocked, ease back out when clear.
            _currentDistance = allowed < _currentDistance
                ? allowed
                : Mathf.MoveTowards(_currentDistance, allowed, _settings.DistanceRecoverSpeed * dt);

            transform.SetPositionAndRotation(_pivot + back * _currentDistance, rotation);
        }

        private void ReadLook(float dt)
        {
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            Vector2 look = _lookAction.ReadValue<Vector2>();
            InputControl control = _lookAction.activeControl;
            bool isStick = control != null && control.device is Gamepad;
            Vector2 delta = isStick ? look * (_settings.StickSensitivity * dt) : look * _settings.MouseSensitivity;

            _yaw += delta.x;
            _pitch += _settings.InvertY ? delta.y : -delta.y;
            _pitch = Mathf.Clamp(_pitch, _settings.MinPitch, _settings.MaxPitch);
            _yaw = Mathf.Repeat(_yaw, 360f);
        }

        private float ComputeAllowedDistance(Vector3 pivot, Vector3 direction, float maxDistance)
        {
            int count = Physics.SphereCastNonAlloc(pivot, _settings.CollisionRadius, direction, _hits,
                maxDistance, _settings.CollisionMask, QueryTriggerInteraction.Ignore);
            float allowed = maxDistance;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = _hits[i];
                // Ignore the player's own colliders and overlaps at the start of the cast.
                if (hit.distance <= 0f || hit.collider.transform.IsChildOf(_targetTransform))
                {
                    continue;
                }

                if (hit.distance < allowed)
                {
                    allowed = hit.distance;
                }
            }

            return Mathf.Max(allowed, _settings.MinDistance);
        }

        /// <summary>Jump straight to the follow position (used on start and after respawn).</summary>
        public void Snap()
        {
            if (_targetTransform == null)
            {
                return;
            }

            _yaw = _targetTransform.eulerAngles.y;
            _pitch = _settings.StartPitch;
            _pivot = _targetTransform.position + _settings.PivotOffset;
            _pivotVelocity = Vector3.zero;
            _currentDistance = _settings.Distance;
        }

        private static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
