using HarmonyLib;
using Nebulae.RimWorld.Diagnostics;
using RimWorld;
using System.Collections.Generic;
using System.Reflection.Emit;
using Verse;

namespace Nebulae.RimWorld.Patches
{
    [HarmonyPatch(typeof(Dialog_Options), "DoModOptions")]
    internal static class Dialog_Options_Patch
    {
        [HarmonyTranspiler]
        internal static IEnumerable<CodeInstruction> DoModOptionsTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            var method = AccessTools.Method(typeof(WindowStack), nameof(WindowStack.Add));

            bool patched = false;

            foreach (var code in instructions)
            {
                if (!patched && code.Calls(method))
                {
                    yield return new CodeInstruction(OpCodes.Ldloc_S, 4);
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(Dialog_Options_Patch), nameof(ReplaceModSettingWindow)));
                    yield return code;

                    patched = true;
                }
                else
                {
                    yield return code;
                }
            }

            Nebulae.Identity.Transpiler(patched, typeof(Dialog_Options), "DoModOptions");
        }

        private static Window ReplaceModSettingWindow(Window window, Mod mod)
        {
            if (mod is NebModBase nebMod)
            {
                return nebMod.GetSettingWindow();
            }
            else
            {
                return window;
            }
        }
    }
}
