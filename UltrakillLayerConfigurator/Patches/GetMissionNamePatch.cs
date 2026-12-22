using HarmonyLib;
using UltrakillLayerConfigurator.Scripts;

namespace UltrakillLayerConfigurator.Patches;

[HarmonyPatch(typeof(GetMissionName))]
public class GetMissionNamePatch {

    [HarmonyPrefix]
    [HarmonyPatch(nameof(GetMissionName.GetMission))]
    public static bool GetMissionPrefix(int missionNum, ref string __result) {
        LayerPlugin.Log.LogDebug("HEELLLOOOOO");
        if (CustomMainMenuManager.NameCache.ContainsKey(missionNum)) {
            LayerPlugin.Log.LogDebug(CustomMainMenuManager.NameCache[missionNum]);
            __result = CustomMainMenuManager.NameCache[missionNum];
            return false;
        }

        return true;
    }
}