using UnityEngine;

namespace Athanor.Game
{
    /// <summary>A WorldSeed's card on the seeds page: its picture, name, deepest planting and eight chapter boxes.</summary>
    public sealed class JournalSeed : MonoBehaviour
    {
        public SpriteRenderer face, well, glow, icon;
        public Label title, depth;
        public JournalChapter[] chapters;
        public Clickable click;
    }
}
