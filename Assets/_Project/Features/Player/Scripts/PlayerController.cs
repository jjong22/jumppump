using System;
using Game.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Features.Player
{
    /// <summary>
    /// Third-person platforming movement on a CharacterController: camera-relative walk/sprint,
    /// jump with coyote time, jump buffering and variable height, and riding moving platforms.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour, IRespawnable
    {
        private const float GroundNormalMinY = 0.5f;

        [SerializeField] private PlayerMovementSettings _settings;
        [Tooltip("Actions asset with a 'Player' map (Move, Jump, Sprint). Empty = project-wide actions.")]
        [SerializeField] private InputActionAsset _actions;
        [Tooltip("Camera that defines 'forward' for movement. Empty = Camera.main.")]
        [SerializeField] private Transform _cameraTransform;

        private CharacterController _controller;
        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputAction _sprintAction;

        private Vector3 _horizontalVelocity;
        private float _verticalVelocity;
        private bool _isGrounded;
        private bool _isJumping;
        private float _lastGroundedTime = float.NegativeInfinity;
        private float _lastJumpPressedTime = float.NegativeInfinity;

        // Platform riding: the transform we stand on and our position/rotation relative to it.
        private Transform _groundTransform;
        private Transform _pendingGroundTransform;
        private Vector3 _groundLocalPoint;
        private Quaternion _groundLastRotation;

        /// <summary>Raised after a teleport (respawn) so followers like the camera can snap.</summary>
        public event Action Teleported;

        public bool IsGrounded => _isGrounded;
        public Vector3 Velocity => _horizontalVelocity + Vector3.up * _verticalVelocity;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            var asset = _actions != null ? _actions : InputSystem.actions;
            var map = asset.FindActionMap("Player", true);
            _moveAction = map.FindAction("Move", true);
            _jumpAction = map.FindAction("Jump", true);
            _sprintAction = map.FindAction("Sprint", true);
            if (_cameraTransform == null && Camera.main != null)
            {
                _cameraTransform = Camera.main.transform;
            }
        }

        private void OnEnable()
        {
            _moveAction.Enable();
            _jumpAction.Enable();
            _sprintAction.Enable();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            // Moving platforms move in their own Update (earlier execution order); make the
            // physics scene see their new poses before we move against them.
            Physics.SyncTransforms();
            ApplyPlatformMotion();

            if (_jumpAction.WasPressedThisFrame())
            {
                _lastJumpPressedTime = Time.time;
            }

            UpdateHorizontal(dt);
            UpdateVertical(dt);

            _pendingGroundTransform = null;
            Vector3 motion = (_horizontalVelocity + Vector3.up * _verticalVelocity) * dt;
            CollisionFlags flags = _controller.Move(motion);

            bool wasGrounded = _isGrounded;
            _isGrounded = (flags & CollisionFlags.Below) != 0;
            if (_isGrounded)
            {
                _lastGroundedTime = Time.time;
                _isJumping = false;
                if (_verticalVelocity < 0f)
                {
                    _verticalVelocity = -_settings.GroundStickSpeed;
                }
            }
            else if (wasGrounded && _verticalVelocity < 0f)
            {
                // Walked off a ledge: start falling from zero instead of the stick speed.
                _verticalVelocity = 0f;
            }

            if ((flags & CollisionFlags.Above) != 0 && _verticalVelocity > 0f)
            {
                _verticalVelocity = 0f;
            }

            SetGround(_isGrounded ? _pendingGroundTransform : null);
        }

        private void UpdateHorizontal(float dt)
        {
            Vector2 input = _moveAction.ReadValue<Vector2>();
            if (input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }

            Vector3 forward = Vector3.forward;
            Vector3 right = Vector3.right;
            if (_cameraTransform != null)
            {
                forward = Vector3.ProjectOnPlane(_cameraTransform.forward, Vector3.up).normalized;
                right = Vector3.ProjectOnPlane(_cameraTransform.right, Vector3.up).normalized;
            }

            Vector3 wishDir = forward * input.y + right * input.x;
            float speed = _sprintAction.IsPressed() ? _settings.SprintSpeed : _settings.WalkSpeed;
            Vector3 target = wishDir * speed;

            bool hasInput = wishDir.sqrMagnitude > 0.0001f;
            float rate = _isGrounded
                ? (hasInput ? _settings.GroundAcceleration : _settings.GroundDeceleration)
                : (hasInput ? _settings.AirAcceleration : _settings.AirDeceleration);
            _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, target, rate * dt);

            if (hasInput)
            {
                Quaternion look = Quaternion.LookRotation(wishDir, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, look, _settings.TurnSpeed * dt);
            }
        }

        private void UpdateVertical(float dt)
        {
            bool canCoyoteJump = Time.time - _lastGroundedTime <= _settings.CoyoteTime && !_isJumping;
            bool jumpBuffered = Time.time - _lastJumpPressedTime <= _settings.JumpBufferTime;
            if (jumpBuffered && (_isGrounded || canCoyoteJump))
            {
                _verticalVelocity = _settings.JumpVelocity;
                _isJumping = true;
                _isGrounded = false;
                _lastJumpPressedTime = float.NegativeInfinity;
                _lastGroundedTime = float.NegativeInfinity;
                SetGround(null);
                return;
            }

            if (_isGrounded)
            {
                return;
            }

            float gravityScale = 1f;
            if (_verticalVelocity < 0f)
            {
                gravityScale = _settings.FallGravityMultiplier;
            }
            else if (_isJumping && !_jumpAction.IsPressed())
            {
                gravityScale = _settings.JumpCutGravityMultiplier;
            }

            _verticalVelocity -= _settings.Gravity * gravityScale * dt;
            if (_verticalVelocity < -_settings.MaxFallSpeed)
            {
                _verticalVelocity = -_settings.MaxFallSpeed;
            }
        }

        private void ApplyPlatformMotion()
        {
            if (_groundTransform == null)
            {
                return;
            }

            if (!_groundTransform.gameObject.activeInHierarchy)
            {
                SetGround(null);
                return;
            }

            Vector3 delta = _groundTransform.TransformPoint(_groundLocalPoint) - transform.position;
            if (delta.sqrMagnitude > 0f)
            {
                _controller.Move(delta);
            }

            Quaternion rotationDelta = _groundTransform.rotation * Quaternion.Inverse(_groundLastRotation);
            float yaw = rotationDelta.eulerAngles.y;
            if (Mathf.Abs(Mathf.DeltaAngle(0f, yaw)) > 0.001f)
            {
                transform.Rotate(0f, yaw, 0f, Space.World);
            }
        }

        private void SetGround(Transform ground)
        {
            _groundTransform = ground;
            if (ground != null)
            {
                _groundLocalPoint = ground.InverseTransformPoint(transform.position);
                _groundLastRotation = ground.rotation;
            }
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.normal.y >= GroundNormalMinY)
            {
                _pendingGroundTransform = hit.collider.transform;
            }
        }

        public void Respawn(Vector3 position, Quaternion rotation)
        {
            _controller.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            _controller.enabled = true;
            Physics.SyncTransforms();

            _horizontalVelocity = Vector3.zero;
            _verticalVelocity = 0f;
            _isGrounded = false;
            _isJumping = false;
            _lastGroundedTime = float.NegativeInfinity;
            _lastJumpPressedTime = float.NegativeInfinity;
            SetGround(null);
            Teleported?.Invoke();
        }
    }
}
