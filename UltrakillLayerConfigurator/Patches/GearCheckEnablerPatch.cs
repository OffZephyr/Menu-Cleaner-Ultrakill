using HarmonyLib;
using UltrakillLayerConfigurator.Scripts;

namespace UltrakillLayerConfigurator.Patches;


[HarmonyPatch(typeof(GearCheckEnabler))]
public static class GearCheckEnablerPatch {
    
    [HarmonyPostfix]
    [HarmonyPatch("Start")]
    public static void StartPostfix() {
        CustomMainMenuManager.Create();
    }
}