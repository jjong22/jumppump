using Game.Core;

namespace Game.Features.JumpCourse
{
    /// <summary>Trigger volume (e.g. below the map). Entering it respawns the player at the checkpoint.</summary>
    public sealed class KillZone : CoursePiece
    {
        protected override void OnPlayerEnter(IRespawnable player)
        {
            Course.KillPlayer(player);
        }
    }
}
