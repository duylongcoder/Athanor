using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// When each beat of the descent happens, in seconds from its start, worked out from the serialized timing structs of
    /// <see cref="SimpleCutscene"/> (nothing here is a new number except <see cref="NightFraction"/>). The coroutine and the
    /// tests read the same figures, so the total is pinned in one place. Clicks only shorten the holds, so this is the longest run.
    /// </summary>
    public readonly struct DescentTimeline
    {
        /// <summary>Where in the leave the window goes to night: halfway; the rest of the leave is the beat of night before the new picture.</summary>
        public const float NightFraction = 0.5f;

        /// <summary>The banner is in place and held; the UI starts to slide out.</summary>
        public readonly float LeaveStart;
        /// <summary>The window goes to the night sky.</summary>
        public readonly float NightAt;
        /// <summary>The UI is out of frame; the new depth's picture is shown (the flow's midway call) and the name begins.</summary>
        public readonly float PictureAt;
        /// <summary>The name and its line are fully in, held; the arrival begins.</summary>
        public readonly float ArriveStart;
        /// <summary>The descent is over.</summary>
        public readonly float Total;

        public DescentTimeline(SimpleCutscene.DescentBanner banner, SimpleCutscene.DescentLeave leave, SimpleCutscene.DescentName name,
            SimpleCutscene.DescentArrive arrive, bool hasIntro)
        {
            LeaveStart = banner.rise + banner.hold;
            float leaveSeconds = Mathf.Max(leave.fade, leave.seconds);
            NightAt = LeaveStart + leaveSeconds * NightFraction;
            PictureAt = LeaveStart + leaveSeconds;
            ArriveStart = PictureAt + Mathf.Max(name.fade, name.rise) + (hasIntro ? name.introFade : 0) + name.hold;
            Total = ArriveStart + Mathf.Max(arrive.fade, arrive.runeFade, arrive.seconds);
        }
    }
}
