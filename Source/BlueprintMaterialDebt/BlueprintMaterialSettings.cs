using Verse;

namespace BlueprintMaterialDebt;

public class BlueprintMaterialSettings : ModSettings
{
    public bool IncludeForbidden = true;

    public override void ExposeData() 
    {
        base.ExposeData();
        Scribe_Values.Look(ref IncludeForbidden, "IncludeForbidden", true);
    }
}