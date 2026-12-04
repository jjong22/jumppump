using UnityEngine;

namespace Game.Features.JumpCourse
{
    /// <summary>
    /// Moves between its start position and start + offset, easing at both ends (ping-pong).
    /// Runs before the player's Update so riders read this frame's pose.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class MovingPlatform : MonoBehaviour
    {
        [Tooltip("Second end point, relative to the start position (world axes, m).")]
        [SerializeField] private Vector3 _offset = new Vector3(0f, 0f, 6f);
        [Tooltip("Seconds for one leg (start → end).")]
        [SerializeField] private float _travelTime = 3f;
        [Tooltip("Seconds to wait at each end.")]
        [SerializeField] private float _waitTime = 0.6f;
        [Tooltip("Phase offset in seconds, to desync several platforms.")]
        [SerializeField] private float _timeOffset;

        private Vector3 _startPosition;

        private void Awake()
        {
            _startPosition = transform.position;
        }

        private void Update()
        {
            float cycle = 2f * (_travelTime + _waitTime);
            float t = Mathf.Repeat(Time.time + _timeOffset, cycle);
            float leg = _travelTime + _waitTime;
            float progress = t < leg
                ? Mathf.Clamp01(t / _travelTime)
                : 1f - Mathf.Clamp01((t - leg) / _travelTime);
            float eased = Mathf.SmoothStep(0f, 1f, progress);
            transform.position = _startPosition + _offset * eased;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 start = Application.isPlaying ? _startPosition : transform.position;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(start, start + _offset);
            Gizmos.DrawWireCube(start + _offset, transform.lossyScale);
        }
    }
}
