using HarmonyLib;
using UltrakillLayerConfigurator.Scripts;

namespace UltrakillLayerConfigurator.Patches;

[HarmonyPatch(typeof(DifficultySelectButton))]
public class DifficultySelectButtonPatch {

    
    [HarmonyPostfix]
    [HarmonyPatch("Start")]
    public static void StartPostfix(DifficultySelectButton __instance) {
        //__instance.gameObject.AddComponent<DifficultySelectScoreButton>();
    }
}