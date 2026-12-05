using System.IO;
using System.Reflection;
using System.Xml.Linq;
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
        importOldHugsLibSettings();
    }

    public override void DoSettingsWindowContents(Rect inRect)
    {
        base.DoSettingsWindowContents(inRect);
        var listingStandard = new Listing_Standard();
        listingStandard.Begin(inRect);
        listingStandard.CheckboxLabeled("BlueprintMaterialDebt_includeForbidden_title".Translate(),
            ref Settings.IncludeForbidden,
            "BlueprintMaterialDebt_includeForbidden_desc".Translate());
        listingStandard.End();
    }

    public override string SettingsCategory()
    {
        return "Blueprint Material Debt";
    }

    private static void importOldHugsLibSettings()
    {
        var hugsLibConfig = Path.Combine(GenFilePaths.SaveDataFolderPath, "HugsLib", "ModSettings.xml");
        if (!new FileInfo(hugsLibConfig).Exists)
        {
            return;
        }

        var xml = XDocument.Load(hugsLibConfig);
        var modNodeName = "me.lubar.BlueprintMaterialDebt";

        var modSettings = xml.Root?.Element(modNodeName);
        if (modSettings == null)
        {
            return;
        }

        foreach (var modSetting in modSettings.Elements())
        {
            if (modSetting.Name == "includeForbidden")
            {
                Settings.IncludeForbidden = bool.Parse(modSetting.Value);
            }
        }

        Settings.Write();
        xml.Root?.Element(modNodeName)?.Remove();
        xml.Save(hugsLibConfig);

        Log.Message("[BlueprintMaterialDebt]: Imported old HugLib-settings");
    }
}