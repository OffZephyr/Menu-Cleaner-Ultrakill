using HarmonyLib;
using UltrakillLayerConfigurator.Scripts;

namespace UltrakillLayerConfigurator.Patches;

[HarmonyPatch(typeof(GameProgressSaver))]
public static class GameProgressSaverPatch {

    [HarmonyPostfix]
    [HarmonyPatch("LevelProgressPath")]
    public static void LevelProgressPathPostfix(int lvl, ref string __result) {
        if (CustomMainMenuManager.Instance != null) {
            if (CustomMainMenuManager.Instance.CurrentSavePath != CustomMainMenuManager.Instance.VanillaPath) {
                __result = CustomMainMenuManager.Instance.CurrentSavePath.Invoke(lvl);
            }
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch("LevelProgressPath")]
    public static void LevelProgressPathEarlyPostfix(int lvl) {
        if (CustomMainMenuManager.Instance != null) {
            CustomMainMenuManager.Instance.SavePathPreAction.Invoke();
        }
    }
}