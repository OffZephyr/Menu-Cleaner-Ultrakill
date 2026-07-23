using HarmonyLib;
using UltrakillLayerConfigurator.Scripts;

namespace UltrakillLayerConfigurator.Patches;

[HarmonyPatch(typeof(GetMissionName))]
public class GetMissionNamePatch {

    [HarmonyPrefix]
    [HarmonyPatch(nameof(GetMissionName.GetMission))]
    public static bool GetMissionPrefix(int missionNum, ref string __result) {
        DebugLog.LogDebug("HEELLLOOOOO");
        if (CustomMainMenuManager.NameCache.ContainsKey(missionNum)) {
            DebugLog.LogDebug(CustomMainMenuManager.NameCache[missionNum]);
            __result = CustomMainMenuManager.NameCache[missionNum];
            return false;
        }

        return true;
    }
}