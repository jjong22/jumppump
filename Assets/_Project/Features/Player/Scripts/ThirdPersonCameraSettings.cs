using UnityEngine;

namespace Game.Features.Player
{
    /// <summary>Tuning values for <see cref="ThirdPersonCamera"/>. Edit the asset in Features/Player/Data.</summary>
    [CreateAssetMenu(menuName = "Game/Player/Camera Settings", fileName = "ThirdPersonCameraSettings")]
    public sealed class ThirdPersonCameraSettings : ScriptableObject
    {
        [Header("Framing")]
        [Tooltip("Pivot offset above the player's origin (m).")]
        [SerializeField] private Vector3 _pivotOffset = new Vector3(0f, 1.5f, 0f);
        [Tooltip("Distance from pivot to camera (m).")]
        [SerializeField] private float _distance = 6f;
        [Tooltip("Initial pitch (deg).")]
        [SerializeField] private float _startPitch = 15f;
        [SerializeField] private float _minPitch = -30f;
        [SerializeField] private float _maxPitch = 70f;

        [Header("Look")]
        [Tooltip("Degrees per pixel of mouse movement.")]
        [SerializeField] private float _mouseSensitivity = 0.12f;
        [Tooltip("Degrees per second at full stick deflection.")]
        [SerializeField] private float _stickSensitivity = 180f;
        [SerializeField] private bool _invertY;

        [Header("Follow")]
        [Tooltip("Time for the pivot to catch up with the player (s). 0 = rigid.")]
        [SerializeField] private float _followSmoothTime = 0.06f;

        [Header("Collision")]
        [Tooltip("Sphere radius used to keep the camera out of geometry (m).")]
        [SerializeField] private float _collisionRadius = 0.25f;
        [Tooltip("Closest the camera may get to the pivot (m).")]
        [SerializeField] private float _minDistance = 0.8f;
        [Tooltip("Speed the camera returns to full distance after an obstruction clears (m/s).")]
        [SerializeField] private float _distanceRecoverSpeed = 8f;
        [SerializeField] private LayerMask _collisionMask = ~0;

        public Vector3 PivotOffset => _pivotOffset;
        public float Distance => _distance;
        public float StartPitch => _startPitch;
        public float MinPitch => _minPitch;
        public float MaxPitch => _maxPitch;
        public float MouseSensitivity => _mouseSensitivity;
        public float StickSensitivity => _stickSensitivity;
        public bool InvertY => _invertY;
        public float FollowSmoothTime => _followSmoothTime;
        public float CollisionRadius => _collisionRadius;
        public float MinDistance => _minDistance;
        public float DistanceRecoverSpeed => _distanceRecoverSpeed;
        public LayerMask CollisionMask => _collisionMask;
    }
}
