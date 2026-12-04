using Game.Core;
using UnityEngine;

namespace Game.Features.JumpCourse
{
    /// <summary>Trigger volume. The last checkpoint touched becomes the respawn point.</summary>
    public sealed class Checkpoint : CoursePiece
    {
        [Tooltip("Order along the course (0-based). Shown in events / HUD.")]
        [SerializeField] private int _index;
        [Tooltip("Respawn spot. Empty = this transform. Its forward is the respawn facing.")]
        [SerializeField] private Transform _spawnPoint;
        [Tooltip("Renderer recolored when this checkpoint is active (e.g. the flag).")]
        [SerializeField] private Renderer _indicator;
        [SerializeField] private Material _inactiveMaterial;
        [SerializeField] private Material _activeMaterial;

        public int Index => _index;
        public Vector3 RespawnPosition => (_spawnPoint != null ? _spawnPoint : transform).position;
        public Quaternion RespawnRotation => (_spawnPoint != null ? _spawnPoint : transform).rotation;

        protected override void Awake()
        {
            base.Awake();
            SetActive(false);
        }

        protected override void OnPlayerEnter(IRespawnable player)
        {
            Course.ReachCheckpoint(this);
        }

        public void SetActive(bool active)
        {
            Material material = active ? _activeMaterial : _inactiveMaterial;
            if (_indicator != null && material != null)
            {
                _indicator.sharedMaterial = material;
            }
        }
    }
}
