using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// One line of the Goals page: a box that is ticked when done, the goal, what it gives (a chip naming the kind, or the item once it is won),
    /// its count and a thin bar, all in the rarity's colour.
    /// </summary>
    public sealed class GoalRow : MonoBehaviour
    {
        public Label text, count, reward;
        [SerializeField] SpriteRenderer box;
        [SerializeField] GameObject tick;
        [SerializeField] KitChip chip;
        [SerializeField] KitGauge bar;
        [SerializeField] Color chipText;

        /// <summary>Writes the line; item is the name of what the goal gave, used only when it is done.</summary>
        public void Show(GoalData goal, long progress, bool done, string item, Color color)
        {
            var kit = Art.Palette.kit;
            text.Text = Wording.GoalText(goal); text.Color = done ? kit.paperCaption : Art.Palette.ink;
            box.color = done ? color : kit.paperCell; tick.SetActive(done);
            chip.gameObject.SetActive(!done);
            if (!done) chip.Show(Loc.T(goal.rewardKind == RewardKinds.Starter ? "ui.goals.chip_starter" : "ui.goals.chip_catalyst"), color, chipText);
            reward.Text = done ? item : ""; reward.Color = color;
            count.Text = done ? "" : Loc.T("ui.goals.count", ("have", Wording.Number(progress)), ("all", Wording.Number(goal.target)));
            bar.Paint(color); bar.Value = done ? 1 : progress / (float)goal.target;
        }
    }
}
