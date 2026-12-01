using System.Diagnostics;

namespace Athanor.Game
{
    /// <summary>
    /// Log lines that exist only as the hook of tools/web/webtest.mjs ([tut], [drive], [loc]). The calls, and the strings they build,
    /// are compiled out of a release build; a development build and the editor keep them.
    /// </summary>
    public static class Dev
    {
        /// <summary>The editor and development builds: the only places the dev-mode switch and its cheats exist.</summary>
        public static bool Available => UnityEngine.Application.isEditor || UnityEngine.Debug.isDebugBuild;

        public static void Hook(string line) => UnityEngine.Debug.Log(line);
    }
}
