using UnityEngine;

namespace Athanor.Game
{
    /// <summary>One line of a material's page: a recipe in pictures (item + item = result, its name, the heat it needs), or a hint in words.</summary>
    public sealed class JournalRow : MonoBehaviour
    {
        /// <summary>The pictures (the result is the one after the last item) and the signs between them.</summary>
        public JournalCell[] cells;
        public Label[] signs;
        public Label result, heat, hint;
    }
}
