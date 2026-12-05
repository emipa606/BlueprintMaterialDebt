using UnityEngine;
using Verse;

namespace BlueprintMaterialDebt;

[StaticConstructorOnStartup]
public static class Graphics
{
    public static readonly Texture2D ToggleIcon = ContentFinder<Texture2D>.Get("BlueprintMaterialDebtOverlayIcon");
}