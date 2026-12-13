using System;
using System.Collections.Generic;
using System.Linq;
using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// The Goals page: every long-term goal with its progress, grouped by the rarity of what it unlocks.
    /// Before a goal is done its reward is named only by kind and rarity; afterwards the item it gave is shown.
    /// </summary>
    public sealed class GoalsView : MonoBehaviour
    {
        public event Action Closed;
        public bool IsOpen => gameObject.activeSelf;

        /// <summary>
        /// Where the lines stand (art px, y down), stored in Goals.prefab by JournalPrefabTool: each column's left edge, the first caption's top,
        /// the heights of a caption and of a line, and the gap before a second caption.
        /// </summary>
        [Serializable]
        public struct Layout { public int leftX, rightX, top, headH, rowH, gap; }
        [SerializeField] Layout layout;

        [SerializeField] GoalRow rowPrefab;
        [SerializeField] Transform rowGroup;
        [SerializeField] KitPart[] heads = new KitPart[3];
        [SerializeField] Label found;
        [SerializeField] Clickable outside;
        [SerializeField] KitLink close;
        ContentDb db;
        readonly List<GoalRow> rows = new List<GoalRow>();
        bool wired;

        // which column each rarity's section is in, and in what order: Uncommon and Legendary on the left, Rare on the right
        static readonly string[] Sections = { Rarities.Uncommon, Rarities.Legendary, Rarities.Rare };

        /// <summary>The "Close" link at the top right of the page.</summary>
        public Clickable CloseClick => close.GetComponent<Clickable>();

        /// <summary>
        /// Takes the content and makes one row per goal from the GoalRow part (rows are not baked: a new goal needs its row).
        /// Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab.
        /// </summary>
        public void Bind(ContentDb content)
        {
            db = content;
            if (wired) return;
            wired = true;
            outside.onClick = Close;                          // a click outside the page closes it
            close.Bind(); close.Clicked += Close; close.ClickCue = null;      // Close plays its own
            for (int i = 0; i < db.Goals.Count; i++)
            {
                var r = Instantiate(rowPrefab, rowGroup);       // Open places them
                r.name = "Goal " + i;
                rows.Add(r);
            }
        }

        public void Open(Profile profile, Journal journal)
        {
            Sfx.Play(Cue.UiOpen);
            int done = 0, used = 0;
            int[] y = { layout.top, layout.top };       // the next free line of each column
            for (int s = 0; s < Sections.Length; s++)
            {
                int col = Sections[s] == Rarities.Rare ? 1 : 0, x = col == 0 ? layout.leftX : layout.rightX;
                // goals still open first, in the order of the content; the finished ones after them
                var goals = db.Goals.Where(g => g.rewardRarity == Sections[s]).OrderBy(g => profile.IsComplete(g.id)).ToList();
                heads[s].gameObject.SetActive(goals.Count > 0);
                if (goals.Count == 0) continue;
                int finished = goals.Count(g => profile.IsComplete(g.id));
                var color = Art.Palette.kit.Rarity(Sections[s]);
                heads[s].Text.Text = Loc.T("ui.goals.section", ("rarity", Wording.RarityWord(Sections[s])), ("done", finished), ("all", goals.Count));
                heads[s].Text.Color = Wording.RarityTone(Sections[s]);
                heads[s].transform.position = Px.At(x, y[col]);
                y[col] += layout.headH;
                foreach (var g in goals)
                {
                    bool complete = profile.IsComplete(g.id);
                    var r = rows[used++];
                    r.gameObject.SetActive(true);
                    r.transform.position = Px.At(x, y[col]);
                    r.Show(g, profile.Progress(g, db, journal), complete, complete ? Wording.ItemName(db, profile.RewardOf(g.id)) : "", color);
                    y[col] += layout.rowH;
                }
                done += finished;
                y[col] += layout.gap;
            }
            for (int i = used; i < rows.Count; i++) rows[i].gameObject.SetActive(false);
            found.Text = Loc.T("ui.goals.complete", ("done", done), ("all", db.Goals.Count));
            gameObject.SetActive(true);
        }

        public void Close()
        {
            if (!gameObject.activeSelf) return;
            gameObject.SetActive(false);
            Sfx.Play(Cue.UiBack);
            Closed?.Invoke();
        }

        void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Close();
        }
    }
}
