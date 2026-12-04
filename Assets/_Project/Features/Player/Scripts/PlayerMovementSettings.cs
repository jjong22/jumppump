using UnityEngine;

namespace Game.Features.Player
{
    /// <summary>Tuning values for <see cref="PlayerController"/>. Edit the asset in Features/Player/Data.</summary>
    [CreateAssetMenu(menuName = "Game/Player/Movement Settings", fileName = "PlayerMovementSettings")]
    public sealed class PlayerMovementSettings : ScriptableObject
    {
        [Header("Ground movement")]
        [Tooltip("Walk speed (m/s).")]
        [SerializeField] private float _walkSpeed = 6f;
        [Tooltip("Speed while Sprint is held (m/s).")]
        [SerializeField] private float _sprintSpeed = 9.5f;
        [Tooltip("How fast horizontal speed reaches the target on the ground (m/s²).")]
        [SerializeField] private float _groundAcceleration = 60f;
        [Tooltip("How fast horizontal speed drops to zero on the ground with no input (m/s²).")]
        [SerializeField] private float _groundDeceleration = 70f;
        [Tooltip("Turn speed toward the move direction (deg/s).")]
        [SerializeField] private float _turnSpeed = 900f;

        [Header("Air movement")]
        [Tooltip("Horizontal acceleration while airborne (m/s²).")]
        [SerializeField] private float _airAcceleration = 30f;
        [Tooltip("Horizontal deceleration while airborne with no input (m/s²).")]
        [SerializeField] private float _airDeceleration = 8f;

        [Header("Jump")]
        [Tooltip("Apex height of a full jump (m).")]
        [SerializeField] private float _jumpHeight = 2.2f;
        [Tooltip("Base gravity (m/s², positive number).")]
        [SerializeField] private float _gravity = 32f;
        [Tooltip("Gravity multiplier while falling, for a snappier arc.")]
        [SerializeField] private float _fallGravityMultiplier = 1.7f;
        [Tooltip("Gravity multiplier while rising after Jump is released (variable jump height).")]
        [SerializeField] private float _jumpCutGravityMultiplier = 3f;
        [Tooltip("Terminal fall speed (m/s).")]
        [SerializeField] private float _maxFallSpeed = 40f;
        [Tooltip("Seconds after leaving a ledge during which a jump still counts.")]
        [SerializeField] private float _coyoteTime = 0.12f;
        [Tooltip("Seconds a Jump press is remembered before landing.")]
        [SerializeField] private float _jumpBufferTime = 0.15f;
        [Tooltip("Small downward speed kept while grounded so the controller stays snapped (m/s).")]
        [SerializeField] private float _groundStickSpeed = 2f;

        public float WalkSpeed => _walkSpeed;
        public float SprintSpeed => _sprintSpeed;
        public float GroundAcceleration => _groundAcceleration;
        public float GroundDeceleration => _groundDeceleration;
        public float TurnSpeed => _turnSpeed;
        public float AirAcceleration => _airAcceleration;
        public float AirDeceleration => _airDeceleration;
        public float JumpHeight => _jumpHeight;
        public float Gravity => _gravity;
        public float FallGravityMultiplier => _fallGravityMultiplier;
        public float JumpCutGravityMultiplier => _jumpCutGravityMultiplier;
        public float MaxFallSpeed => _maxFallSpeed;
        public float CoyoteTime => _coyoteTime;
        public float JumpBufferTime => _jumpBufferTime;
        public float GroundStickSpeed => _groundStickSpeed;

        /// <summary>Initial upward speed that reaches <see cref="JumpHeight"/> under base gravity.</summary>
        public float JumpVelocity => Mathf.Sqrt(2f * _jumpHeight * _gravity);
    }
}
