using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// Feeds the screen state to the two loop layers: asks <see cref="SoundPlan"/> what each should do and calls Apply only when an input
    /// changed. The first pointer-down starts them (browser autoplay).
    /// </summary>
    public sealed class SoundDirector : MonoBehaviour
    {
        [SerializeField] LoopPlayer music, bed;
        [SerializeField] AmbienceSpots spots;

        GameManager game;
        bool has;
        FlowState lastState; int lastDepth, lastScene; bool lastInRun, lastPaused, lastCutscene;

        /// <summary>Sets the two layers (the builder and tests; the scene serializes them).</summary>
        public void Bind(LoopPlayer musicLayer, LoopPlayer bedLayer) { music = musicLayer; bed = bedLayer; has = false; }

        /// <summary>Hooks the volume settings (0..10) to the layers: music to Settings.music, the bed to Settings.ambience.</summary>
        public void SetVolumes(System.Func<int> musicVolume, System.Func<int> bedVolume) { music.Volume = musicVolume; bed.Volume = bedVolume; }

        /// <summary>Apply the plan for these inputs to both layers, unless they are the same as last time.</summary>
        public void Tick(FlowState state, int depth, bool inRun, bool paused, bool cutscene, int introScene = 0)
        {
            if (has && state == lastState && depth == lastDepth && inRun == lastInRun && paused == lastPaused && cutscene == lastCutscene && introScene == lastScene) return;
            has = true; lastState = state; lastDepth = depth; lastInRun = inRun; lastPaused = paused; lastCutscene = cutscene; lastScene = introScene;
            music.Apply(SoundPlan.Music(state, depth, inRun, paused, cutscene, introScene));
            bed.Apply(SoundPlan.Bed(state, depth, inRun, paused, cutscene));
        }

        void Start() => TryGetComponent(out game);

        void Update()
        {
            if (game == null) return;
            if (PointerInput.Down) { music.Resume(); bed.Resume(); }
            Tick(game.State, game.SoundDepth, game.SoundInRun, game.Paused, game.Flow.InCutscene, game.IntroScene);
            // spots: only at the bench, with the window in view, not paused and not in a cutscene
            if (spots != null) spots.Tick(Time.deltaTime, SoundPlan.Group(game.SoundDepth), (game.State == FlowState.Bench || game.State == FlowState.Resolving) && !game.Paused && !game.Flow.InCutscene);
        }
    }
}
