using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// Something the course can put back at a respawn point (the player).
    /// Course pieces find it on the collider that entered their trigger, so the
    /// course never references the Player feature directly.
    /// </summary>
    public interface IRespawnable
    {
        void Respawn(Vector3 position, Quaternion rotation);
    }
}
