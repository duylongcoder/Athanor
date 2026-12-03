using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Athanor.Gameplay
{
    /// <summary>
    /// A run named for anyone to play: its seed and what it may use (the lockable starters and catalysts that were open), written
    /// as groups of four characters (Crockford base 32, e.g. "7KQ2-M9XA-0C4T"). The same code is the same run for every player
    /// (hard rule H7: no draw depends on the player's journal). The last character is a CRC-5 over the code and the content's
    /// lockable ids, so any one mistyped character is refused, and a code of other content almost always is.
    /// </summary>
    public static class SeedCode
    {
        /// <summary>The 32 symbols, in value order: no I, L, O or U (I and L read as 1, O as 0).</summary>
        public const string Alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
        const int SeedBits = 32, SymbolBits = 5, Group = 4, CrcPoly = 0x05, CrcStart = 0x1F;

        /// <summary>The ids a code carries one bit each for: every locked starter and catalyst of the content, sorted.</summary>
        public static IReadOnlyList<string> Lockable(ContentDb db) =>
            db.Starters.Where(m => m.locked).Select(m => m.id)
              .Concat(db.Catalysts.Where(c => c.locked).Select(c => c.id))
              .Distinct().OrderBy(id => id, StringComparer.Ordinal).ToList();

        /// <summary>How many characters a code of this content has, dashes left out.</summary>
        public static int Length(ContentDb db) => DataSymbols(Lockable(db).Count) + 1;

        static int DataSymbols(int lockable) => (SeedBits + lockable + SymbolBits - 1) / SymbolBits;

        /// <summary>The code of a run: its seed and the unlocks it started with.</summary>
        public static string Of(ContentDb db, RunState run) => Encode(db, run.Seed, Unlocks.Of(run.OpenIds));

        /// <summary>The code of a run started with this seed and these unlocks.</summary>
        public static string Encode(ContentDb db, int seed, Unlocks unlocks)
        {
            var lockable = Lockable(db);
            var bits = new List<bool>();
            uint s = (uint)seed;
            for (int i = SeedBits - 1; i >= 0; i--) bits.Add(((s >> i) & 1u) != 0);
            foreach (var id in lockable) bits.Add(unlocks != null && unlocks.IsOpen(id));
            while (bits.Count % SymbolBits != 0) bits.Add(false);
            var text = new StringBuilder();
            int n = 0;
            for (int i = 0; i < bits.Count; i += SymbolBits) Put(text, ref n, SymbolAt(bits, i));
            Put(text, ref n, Check(lockable, bits));
            return text.ToString();
        }

        /// <summary>
        /// Reads a code typed or pasted by a player: case, dashes and spaces do not matter, O reads as 0 and I or L as 1.
        /// False when it is not a code of this content.
        /// </summary>
        public static bool TryDecode(ContentDb db, string code, out int seed, out Unlocks unlocks)
        {
            seed = 0; unlocks = null;
            if (string.IsNullOrEmpty(code)) return false;
            var symbols = new List<int>();
            foreach (char c in code)
            {
                if (c == '-' || c == ' ') continue;
                int v = ValueOf(c);
                if (v < 0) return false;
                symbols.Add(v);
            }
            var lockable = Lockable(db);
            int data = DataSymbols(lockable.Count);
            if (symbols.Count != data + 1) return false;
            var bits = new List<bool>();
            for (int i = 0; i < data; i++)
                for (int b = SymbolBits - 1; b >= 0; b--) bits.Add(((symbols[i] >> b) & 1) != 0);
            if (Check(lockable, bits) != symbols[data]) return false;
            for (int i = SeedBits + lockable.Count; i < bits.Count; i++) if (bits[i]) return false;     // padding is always 0
            uint s = 0;
            for (int i = 0; i < SeedBits; i++) s = (s << 1) | (bits[i] ? 1u : 0u);
            var ids = Unlocks.Fresh(db).Ids.ToList();
            for (int i = 0; i < lockable.Count; i++) if (bits[SeedBits + i]) ids.Add(lockable[i]);
            seed = unchecked((int)s);
            unlocks = Unlocks.Of(ids);
            return true;
        }

        /// <summary>The value of "seed=" in a page address's query (decoded), or null when there is none.</summary>
        public static string FromUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return null;
            int q = url.IndexOf('?');
            if (q < 0) return null;
            int hash = url.IndexOf('#', q);
            string query = hash < 0 ? url.Substring(q + 1) : url.Substring(q + 1, hash - q - 1);
            foreach (var part in query.Split('&'))
            {
                if (!part.StartsWith("seed=", StringComparison.Ordinal)) continue;
                string v = Uri.UnescapeDataString(part.Substring(5).Replace('+', ' '));
                return string.IsNullOrWhiteSpace(v) ? null : v;
            }
            return null;
        }

        static void Put(StringBuilder text, ref int n, int symbol)
        {
            if (n > 0 && n % Group == 0) text.Append('-');
            text.Append(Alphabet[symbol]);
            n++;
        }

        static int SymbolAt(List<bool> bits, int at)
        {
            int v = 0;
            for (int i = 0; i < SymbolBits; i++) v = (v << 1) | (bits[at + i] ? 1 : 0);
            return v;
        }

        static int ValueOf(char c)
        {
            c = char.ToUpperInvariant(c);
            if (c == 'O') c = '0';
            else if (c == 'I' || c == 'L') c = '1';
            return Alphabet.IndexOf(c);
        }

        /// <summary>
        /// CRC-5 (x^5 + x^2 + 1) over a 16-bit tag of the lockable ids, then the code's bits. A generator of degree 5 with a
        /// constant term catches every error burst of 5 bits or fewer, so every single wrong symbol.
        /// </summary>
        static int Check(IReadOnlyList<string> lockable, List<bool> bits)
        {
            uint tag = 2166136261u;                     // FNV-1a over the ids, folded to 16 bits
            foreach (var id in lockable)
            {
                foreach (char c in id) { tag ^= c; tag *= 16777619u; }
                tag ^= '|'; tag *= 16777619u;
            }
            tag = (tag >> 16) ^ (tag & 0xFFFF);
            int crc = CrcStart;
            for (int i = 15; i >= 0; i--) crc = Step(crc, ((tag >> i) & 1u) != 0);
            foreach (bool b in bits) crc = Step(crc, b);
            return crc;
        }

        static int Step(int crc, bool bit)
        {
            bool top = ((crc >> 4) & 1) != 0;
            crc = (crc << 1) & 0x1F;
            return top ^ bit ? crc ^ CrcPoly : crc;
        }
    }
}
