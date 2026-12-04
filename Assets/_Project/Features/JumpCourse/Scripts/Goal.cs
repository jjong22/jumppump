using Game.Core;

namespace Game.Features.JumpCourse
{
    /// <summary>Trigger volume at the end of the course. Stops the timer and shows CLEAR.</summary>
    public sealed class Goal : CoursePiece
    {
        protected override void OnPlayerEnter(IRespawnable player)
        {
            Course.ReachGoal();
        }
    }
}
