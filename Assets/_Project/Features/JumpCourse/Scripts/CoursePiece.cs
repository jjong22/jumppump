using Game.Core;
using UnityEngine;

namespace Game.Features.JumpCourse
{
    /// <summary>Base for trigger pieces that react to an <see cref="IRespawnable"/> entering them.</summary>
    [RequireComponent(typeof(Collider))]
    public abstract class CoursePiece : MonoBehaviour
    {
        [Tooltip("Empty = first CourseManager in the scene.")]
        [SerializeField] private CourseManager _course;

        protected CourseManager Course => _course;

        protected virtual void Awake()
        {
            if (_course == null)
            {
                _course = FindFirstObjectByType<CourseManager>();
            }

            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_course == null)
            {
                return;
            }

            var respawnable = other.GetComponentInParent<IRespawnable>();
            if (respawnable != null)
            {
                OnPlayerEnter(respawnable);
            }
        }

        protected abstract void OnPlayerEnter(IRespawnable player);
    }
}
