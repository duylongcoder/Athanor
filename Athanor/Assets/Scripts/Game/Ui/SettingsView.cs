using System;
using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// The settings screen (Prefabs/Views/Settings.prefab), the same one over the title and over the pause menu: three volumes, the language, the
    /// switches and the "erase progress?" question, all in view. Every click applies at once and raises <see cref="Changed"/>.
    /// </summary>
    public sealed class SettingsView : MonoBehaviour
    {
        /// <summary>The volume rows, top to bottom.</summary>
        public enum Channel { Music, Sfx, Ambience }
        /// <summary>The switches, top to bottom. FullScreen, Vibration and DevMode show only where they mean something.</summary>
        public enum Option { Shake, Sway, Effects, LessFlash, FullScreen, Vibration, DevMode }

        [Serializable] sealed class VolumeRow { public Clickable[] steps; public SpriteRenderer[] bars, shines; public Label number; }
        [Serializable] sealed class SwitchRow { public Clickable hit; public Label name; public SpriteRenderer track, knob; }

        /// <summary>The colours of the steps and switches; where the knob stands (art px from the row's left); the first switch row's top below the window's and the
        /// pitch, also when more than <see cref="Roomy"/> rows show.</summary>
        [Serializable]
        public struct Look
        {
            public Color stepOn, stepOff, trackOn, trackOff, knobOn, knobOff, nameOver;
            public float knobLeft, knobRight;
            public int firstRow, pitch, tightPitch;
        }
        const int Roomy = 5;

        [SerializeField] Look look;
        [SerializeField] KitPart window;
        [SerializeField] GameObject question;
        [SerializeField] Clickable outside;
        [SerializeField] VolumeRow[] volumes = new VolumeRow[3];      // by Channel
        [SerializeField] SwitchRow[] switches = new SwitchRow[7];     // by Option
        [SerializeField] UiButton vietnamese, english, done, keep, erase;
        [SerializeField] GameObject vietnameseChosen, englishChosen;  // the red buttons, shown over the language in use
        [SerializeField] KitLink eraseLink;
        Settings settings;
        bool wired;

        /// <summary>A setting changed: the owner saves them.</summary>
        public event Action Changed;
        /// <summary>The player closed the screen.</summary>
        public event Action Closed;
        /// <summary>The player confirmed "Erase progress?".</summary>
        public event Action EraseConfirmed;

        public bool IsOpen => gameObject.activeSelf;

        /// <summary>The game runs in a window of its own (a standalone build): only there are full screen and quitting the game's business.</summary>
        public bool Standalone { get; set; } =
#if UNITY_STANDALONE && !UNITY_EDITOR
            true;
#else
            false;
#endif

        /// <summary>Takes the player's settings (they are edited in place) and hooks the clicks.</summary>
        public void Bind(Settings playerSettings)
        {
            settings = playerSettings;
            if (wired) return;
            wired = true;
            foreach (var b in new[] { vietnamese, english, done, keep, erase }) b.Bind();      // their Awake runs only when the screen first opens
            eraseLink.Bind();
            done.ClickCue = keep.ClickCue = null;             // Close and Ask play ui.back
            vietnamese.ClickCue = english.ClickCue = Cue.UiToggle;
            outside.onClick = Back;
            done.Clicked += Close;
            vietnamese.Clicked += () => SetLanguage(Loc.Vietnamese);
            english.Clicked += () => SetLanguage(Loc.English);
            eraseLink.Clicked += () => Ask(true);
            keep.Clicked += Back;
            erase.Clicked += () => { Ask(false); EraseConfirmed?.Invoke(); };
            for (int c = 0; c < volumes.Length; c++)
                for (int s = 0; s < volumes[c].steps.Length; s++)
                {
                    var channel = (Channel)c; int step = s + 1;
                    volumes[c].steps[s].onClick = () => Press(channel, step);
                }
            for (int i = 0; i < switches.Length; i++)
            {
                var option = (Option)i; var row = switches[i];
                row.hit.onClick = () => Flip(option);
                row.hit.onEnter = () => row.name.Color = look.nameOver;
                row.hit.onExit = () => row.name.Color = Art.Palette.kit.text;
            }
        }

        /// <summary>Shows the screen. canErase: offer to erase the progress (the title only: a run in play still writes to it).</summary>
        public void Open(bool canErase)
        {
            eraseLink.gameObject.SetActive(canErase);
            Ask(false);
            foreach (Channel c in Enum.GetValues(typeof(Channel))) PaintVolume(c);
            PaintLanguage();
            PlaceSwitches();
            gameObject.SetActive(true);
            window.DropIn();
        }

        /// <summary>Esc, or a click outside: leaves the question, else the screen.</summary>
        public void Back()
        {
            if (!question.activeSelf) { Close(); return; }
            Ask(false);
            Sfx.Play(Cue.UiBack);
        }

        void Close()
        {
            Hide();
            Sfx.Play(Cue.UiBack);
            Closed?.Invoke();
        }

        /// <summary>Takes the screen away without a sound or an event (the menu under it closes).</summary>
        public void Hide() => gameObject.SetActive(false);

        void Ask(bool erasing) { question.SetActive(erasing); window.gameObject.SetActive(!erasing); }

        // ---- volumes ----

        ref int Level(Channel c)
        {
            if (c == Channel.Music) return ref settings.music;
            if (c == Channel.Sfx) return ref settings.sfx;
            return ref settings.ambience;
        }

        /// <summary>A click on a step sets that level; the first step, when it is the level already, turns the sound off. The click is heard at the new effects level.</summary>
        public void Press(Channel channel, int step)
        {
            ref int level = ref Level(channel);
            level = step == 1 && level == 1 ? 0 : step;
            Sfx.Volume = settings.sfx;
            Sfx.Play(Cue.UiClick);
            PaintVolume(channel);
            Changed?.Invoke();
        }

        void PaintVolume(Channel channel)
        {
            var row = volumes[(int)channel]; int level = Level(channel);
            row.number.Text = level.ToString();
            for (int i = 0; i < row.bars.Length; i++)
            {
                row.bars[i].color = i < level ? look.stepOn : look.stepOff;
                row.shines[i].enabled = i < level;
            }
        }

        // ---- switches ----

        bool Shown(Option o) => o == Option.FullScreen ? Standalone : o == Option.Vibration ? Haptics.Supported : o != Option.DevMode || Dev.Available;

        bool IsOn(Option o)
        {
            switch (o)
            {
                case Option.Shake: return settings.shake;
                case Option.Sway: return settings.sway;
                case Option.Effects: return settings.effects;
                case Option.LessFlash: return settings.lessFlash;
                case Option.FullScreen: return Screen.fullScreen;
                case Option.Vibration: return settings.haptics;
                default: return settings.devMode;
            }
        }

        /// <summary>Turns a switch over. The game reads most of them every frame, so they show at once.</summary>
        public void Flip(Option option)
        {
            bool on = !IsOn(option);
            Sfx.Play(Cue.UiToggle);
            switch (option)
            {
                case Option.Shake: settings.shake = on; break;
                case Option.Sway: settings.sway = on; break;
                case Option.Effects: settings.effects = on; break;
                case Option.LessFlash: settings.lessFlash = on; break;
                case Option.FullScreen: Screen.fullScreen = on; break;      // Unity remembers it, and changes it at the end of the frame
                case Option.Vibration:
                    settings.haptics = Haptics.Enabled = on;
                    if (on) Haptics.Pulse(Haptics.Discovery);               // felt once when turned on
                    break;
                default: settings.devMode = on; break;
            }
            PaintSwitch(option, on);
            Changed?.Invoke();
        }

        void PaintSwitch(Option option, bool on)
        {
            var row = switches[(int)option];
            row.track.color = on ? look.trackOn : look.trackOff;
            row.knob.color = on ? look.knobOn : look.knobOff;
            var at = row.knob.transform.localPosition; at.x = on ? look.knobRight : look.knobLeft;
            row.knob.transform.localPosition = at;
        }

        void PlaceSwitches()
        {
            int shown = 0, at = 0;
            foreach (Option o in Enum.GetValues(typeof(Option))) if (Shown(o)) shown++;
            int pitch = shown > Roomy ? look.tightPitch : look.pitch;
            for (int i = 0; i < switches.Length; i++)
            {
                var row = switches[i].hit.transform;
                row.gameObject.SetActive(Shown((Option)i));
                if (!row.gameObject.activeSelf) continue;
                var p = row.localPosition; p.y = -(look.firstRow + at++ * pitch);
                row.localPosition = p;
                PaintSwitch((Option)i, IsOn((Option)i));
            }
        }

        // ---- language ----

        void SetLanguage(string code)
        {
            settings.language = code;
            Dev.Hook("[loc] " + code);
            Loc.Set(code);
            PaintLanguage();
            Changed?.Invoke();
        }

        void PaintLanguage()
        {
            vietnameseChosen.SetActive(Loc.Vi); vietnamese.gameObject.SetActive(!Loc.Vi);
            englishChosen.SetActive(!Loc.Vi); english.gameObject.SetActive(Loc.Vi);
        }
    }
}
