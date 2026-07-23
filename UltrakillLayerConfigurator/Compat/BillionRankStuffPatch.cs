using System.Reflection;
using HarmonyLib;

namespace UltrakillLayerConfigurator.Patches;

[HarmonyPatch]
public class BillionRankStuffPatch {
    
    static MethodBase TargetMethod()
    {
        Type type = AccessTools.TypeByName("BillionNemesis.RankStuff");
        if (type == null)
            return null;

        return AccessTools.Method(type, "UpdateRanksAndColors");
    }

    static bool Prefix() {
        return false;
    }
}