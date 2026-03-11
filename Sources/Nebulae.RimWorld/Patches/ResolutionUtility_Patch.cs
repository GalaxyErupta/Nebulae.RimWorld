using HarmonyLib;
using RimWorld;

namespace Nebulae.RimWorld.Patches
{
    [HarmonyPatch(typeof(ResolutionUtility), nameof(ResolutionUtility.SafeSetUIScale))]
    internal static class ResolutionUtility_Patch
    {
        [HarmonyPostfix]
        internal static void SafeSetUIScalePostfix(float newScale)
        {
            Nebulae.UI.ScaleChangedEvent.Invoke(Nebulae.Harmony, new Nebulae.UI.ScaleChangedEventArgs(newScale));
        }
    }
}
