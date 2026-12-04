using System;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// Course-wide events shared between features. Raised by the course, read by HUD,
    /// audio, analytics, etc. Subscribers must unsubscribe in OnDisable.
    /// </summary>
    public static class CourseEvents
    {
        /// <summary>A run (re)started from the start point.</summary>
        public static event Action RunStarted;

        /// <summary>Checkpoint index (0-based, in course order) became the respawn point.</summary>
        public static event Action<int> CheckpointReached;

        /// <summary>Player fell or died. Argument: total deaths in this run.</summary>
        public static event Action<int> PlayerDied;

        /// <summary>Goal reached. Argument: final run time in seconds.</summary>
        public static event Action<float> GoalReached;

        public static void RaiseRunStarted() => RunStarted?.Invoke();

        public static void RaiseCheckpointReached(int index) => CheckpointReached?.Invoke(index);

        public static void RaisePlayerDied(int deathCount) => PlayerDied?.Invoke(deathCount);

        public static void RaiseGoalReached(float time) => GoalReached?.Invoke(time);

        // Clear stale subscribers when domain reload is disabled (Enter Play Mode Options).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            RunStarted = null;
            CheckpointReached = null;
            PlayerDied = null;
            GoalReached = null;
        }
    }
}
