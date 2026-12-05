using HarmonyLib;
using RimWorld;
using Verse;

namespace BlueprintMaterialDebt;

[HarmonyPatch(typeof(PlaySettings), "DoMapControls")]
internal static class PlaySettings_DoMapControls
{
    public static void Postfix(WidgetRow row)
    {

        if (row == null || Graphics.ToggleIcon == null)
        {
            return;
        }

        row.ToggleableIcon(
            ref BlueprintMaterialDebt.SubtractResources,
            Graphics.ToggleIcon,
            "BlueprintMaterialDebt_toggleTip".Translate(),
            SoundDefOf.Mouseover_ButtonToggle
        );
    }
}