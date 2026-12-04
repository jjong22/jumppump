using UnityEngine;

namespace Game.Features.JumpCourse
{
    /// <summary>Spins around its local up axis. Riders turn with it.</summary>
    [DefaultExecutionOrder(-50)]
    public sealed class RotatingPlatform : MonoBehaviour
    {
        [Tooltip("Degrees per second (negative = clockwise seen from above).")]
        [SerializeField] private float _degreesPerSecond = 45f;

        private void Update()
        {
            transform.Rotate(0f, _degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        }
    }
}
