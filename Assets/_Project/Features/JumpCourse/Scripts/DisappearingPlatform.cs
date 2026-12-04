using Game.Core;
using UnityEngine;

namespace Game.Features.JumpCourse
{
    /// <summary>
    /// Solid platform that blinks after the player steps on it, vanishes, then comes back.
    /// Needs a trigger collider on this object (slightly taller than the platform top) to sense
    /// the player; <see cref="_solid"/> is the walkable collider.
    /// </summary>
    public sealed class DisappearingPlatform : MonoBehaviour
    {
        [SerializeField] private Collider _solid;
        [SerializeField] private Renderer _renderer;
        [Tooltip("Seconds between first touch and vanishing.")]
        [SerializeField] private float _delay = 0.8f;
        [Tooltip("Seconds the platform stays gone.")]
        [SerializeField] private float _hiddenTime = 2f;
        [Tooltip("Blink frequency while about to vanish (Hz).")]
        [SerializeField] private float _blinkRate = 8f;

        private enum State { Idle, Warning, Hidden }

        private State _state = State.Idle;
        private float _timer;

        private void OnTriggerEnter(Collider other)
        {
            if (_state == State.Idle && other.GetComponentInParent<IRespawnable>() != null)
            {
                _state = State.Warning;
                _timer = _delay;
            }
        }

        private void Update()
        {
            if (_state == State.Idle)
            {
                return;
            }

            _timer -= Time.deltaTime;
            if (_state == State.Warning)
            {
                _renderer.enabled = Mathf.Repeat(_timer * _blinkRate, 1f) > 0.35f;
                if (_timer <= 0f)
                {
                    SetSolid(false);
                    _state = State.Hidden;
                    _timer = _hiddenTime;
                }
            }
            else if (_timer <= 0f)
            {
                SetSolid(true);
                _state = State.Idle;
            }
        }

        private void SetSolid(bool solid)
        {
            _solid.enabled = solid;
            _renderer.enabled = solid;
        }
    }
}
