using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace BlueprintMaterialDebt;

public class BlueprintMaterialDebt : Mod
{
    public static bool SubtractResources = true;

    public static BlueprintMaterialSettings Settings;

    public BlueprintMaterialDebt(ModContentPack content) : base(content) 
    {
        Settings = GetSettings<BlueprintMaterialSettings>();
        new Harmony("me.lubar.BlueprintMaterialDebt").PatchAll(Assembly.GetExecutingAssembly());
    }
    
    public override void DoSettingsWindowContents(Rect inRect) 
    {
        base.DoSettingsWindowContents(inRect);
        Listing_Standard listingStandard = new Listing_Standard();
        listingStandard.Begin(inRect);
        listingStandard.CheckboxLabeled("BlueprintMaterialDebt_includeForbidden_title".Translate(), ref Settings.IncludeForbidden,
            "BlueprintMaterialDebt_includeForbidden_desc".Translate());
        listingStandard.End();
    }

    public override string SettingsCategory() 
    {
        return "Blueprint Material Debt";
    }

}