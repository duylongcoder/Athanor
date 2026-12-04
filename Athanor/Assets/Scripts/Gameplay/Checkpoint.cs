using System;

namespace Athanor.Gameplay
{
    /// <summary>A kept checkpoint: the depth it starts at and the run as it stood when it came down there (a replayable save).</summary>
    [Serializable]
    [Obsolete("Run-based play only (owner 2026-12-04): checkpoints are removed. Kept until Scripts/Game stops using it (0.7.0 wave 3).")]
    public class CheckpointData
    {
        public int depth;
        public RunSaveData run;
    }

    /// <summary>
    /// Release 2 checkpoints (handover D18): a run that comes down to one of rules.checkpointDepths is kept as a save of where that depth
    /// begins, and a later run may start there with the same catalysts, aspects and draws (hard rule H7 makes the replay exact).
    /// </summary>
    [Obsolete("Run-based play only (owner 2026-12-04): checkpoints are removed. Kept until Scripts/Game stops using it (0.7.0 wave 3).")]
    public static class Checkpoint
    {
        /// <summary>Always false: the rules keep no checkpoint depths any more (rules.checkpointDepths is gone).</summary>
        public static bool JustReached(RunState run, ContentDb db) => false;

        /// <summary>Whether a checkpoint at this depth takes the place of the kept one (none kept: keptDepth 0): the deepest stays, a tie goes to the newer.</summary>
        public static bool Replaces(int depth, int keptDepth) => depth >= keptDepth;

        /// <summary>The checkpoint of this run as it stands now.</summary>
        public static CheckpointData Capture(RunState run) => new CheckpointData { depth = run.Depth, run = RunSave.Capture(run) };
    }
}
