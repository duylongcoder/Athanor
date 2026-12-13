using System;
using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>One colour per rarity, for code that switches on the rarity.</summary>
    [Serializable]
    public struct RarityColors
    {
        public Color common, uncommon, rare, epic, legendary, mythic;
    }

    /// <summary>The colours of the shared UI parts (Scripts/Game/Ui/Kit), from the 2026-12 mock: on wood first, then on paper.</summary>
    [Serializable]
    public struct KitColors
    {
        /// <summary>On wood: big titles, plain text, quiet text, section captions, the rule under a caption, live numbers.</summary>
        public Color title, text, muted, caption, line, value;
        /// <summary>The outline and text of something pointed at; the dark hole behind a gauge, an icon or a slot; the drop shadow of text on wood.</summary>
        public Color hover, well, shadow;
        /// <summary>On paper: small text, section captions, the rule under a caption, an empty cell. Names use Palette.ink.</summary>
        public Color paperText, paperCaption, paperLine, paperCell;
        /// <summary>Card and slot frames, chips and strips by rarity; starter is for a material without one.</summary>
        public RarityColors rarity;
        public Color starter;

        /// <summary>The frame colour of a rarity; starter for null or "".</summary>
        public Color Rarity(string name)
        {
            if (string.IsNullOrEmpty(name)) return starter;
            switch (Rarities.Of(name))
            {
                case Rarities.Uncommon: return rarity.uncommon;
                case Rarities.Rare: return rarity.rare;
                case Rarities.Epic: return rarity.epic;
                case Rarities.Legendary: return rarity.legendary;
                case Rarities.Mythic: return rarity.mythic;
                default: return rarity.common;
            }
        }
    }

    /// <summary>
    /// The colours two or more files share, by role (Assets/Data/Palette.asset). A colour only one file uses stays on that file's view.
    /// GameManager publishes it as <see cref="Art.Palette"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "Athanor/Palette")]
    public sealed class Palette : ScriptableObject
    {
        [Header("Rarity")]
        /// <summary>Rarity word and stars on a dark panel.</summary>
        public RarityColors rarityText;
        /// <summary>Rarity word on parchment, and the catalyst strip.</summary>
        public RarityColors rarityTone;

        [Header("Aspects")]
        public Color gold;
        public Color anchor, warm, echo, attuned, seed, fallow, heavy, cold, volatileTile, kiln, pivot;

        [Header("Shared")]
        /// <summary>Glow of a material that has none.</summary>
        public Color defaultGlow;
        /// <summary>Ink, faded ink and teal of the parchment pages (Journal, Goals, choice cards).</summary>
        public Color ink, faded, teal;
        /// <summary>Resting border of the pause button and the title's cells.</summary>
        public Color edge;
        /// <summary>Reactivity pips and choice tiles: lit and unlit.</summary>
        public Color pipOn, pipOff;
        /// <summary>Label of an enabled button.</summary>
        public Color buttonText;
        /// <summary>The dark outline around the rarity stars.</summary>
        public Color starOutline;
        /// <summary>The shared UI parts' colours.</summary>
        public KitColors kit;
    }
}
