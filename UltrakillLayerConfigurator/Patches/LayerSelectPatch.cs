using HarmonyLib;
using TMPro;
using UnityEngine;

namespace UltrakillLayerConfigurator.Patches;

[HarmonyPatch(typeof(LayerSelect))]
public class LayerSelectPatch {

    static readonly AccessTools.FieldRef<LayerSelect, float> TotalScoreRef = AccessTools.FieldRefAccess<LayerSelect, float>("totalScore");
    static readonly AccessTools.FieldRef<LayerSelect, int> PerfectsRef = AccessTools.FieldRefAccess<LayerSelect, int>("perfects");
    static readonly AccessTools.FieldRef<LayerSelect, bool> SecretMissionRef = AccessTools.FieldRefAccess<LayerSelect, bool>("secretMission");
    
    [HarmonyPostfix]
    [HarmonyPatch(nameof(LayerSelect.CheckScore))]
    public static void CheckScorePostfix(LayerSelect __instance) {

        if (LayerPlugin.Instance.IgnoreUnreleasedLevels.value) {
            __instance.complete = true;
            int allInactive = 0;
            LevelSelectPanel[] componentsInChildren = __instance.GetComponentsInChildren<LevelSelectPanel>(true);
            bool disabledLayer = false;
            foreach (LevelSelectPanel levelSelectPanel in componentsInChildren) {
                
                TextMeshProUGUI name = levelSelectPanel.transform.Find("Name").GetComponent<TextMeshProUGUI>();
                if (levelSelectPanel.forceOff || name.text.Contains("P-3")) disabledLayer = true;
                
                RankData rank = GameProgressSaver.GetRank(levelSelectPanel.levelNumber);
                int difficulty = MonoSingleton<PrefsManager>.Instance.GetInt("difficulty");
                if (disabledLayer && (levelSelectPanel.forceOff || (name && name.text.Contains("???")))) {
                    allInactive++;
                    __instance.golds++;
                }
                else if (rank == null || rank.ranks[difficulty] < 0) {

                    __instance.complete = false;
                    __instance.allPerfects = false;
                    __instance.golds = 0;
                    __instance.trueScore = 0;
                    return;
                }
            }

            int trueLevelAmount = __instance.levelAmount - allInactive;

            if (trueLevelAmount == 0) {
                __instance.trueScore = 4;
            }
            else {
                __instance.trueScore = Mathf.RoundToInt(TotalScoreRef(__instance) / (float)trueLevelAmount);
            }
            //LayerPlugin.Log.Log($"({__instance.layerNumber}) [{PerfectsRef(__instance)}] {__instance.levelAmount} - {allInactive} ?");

            if (PerfectsRef(__instance) == trueLevelAmount) {
                //LayerPlugin.Log.Log($"({__instance.layerNumber}) IS PERFECT");
                __instance.allPerfects = true;

                if (__instance.golds == __instance.levelAmount && __instance.levelAmount != 0) {
                    if (__instance.secretMissionPanel && __instance.secretMissionPanel.missionNumber == 8) {
                        SecretMissionRef(__instance) = true;
                    }

                    if (!__instance.secretMissionPanel || __instance.noSecretMission || SecretMissionRef(__instance)) {
                        //LayerPlugin.Log.Log($"({__instance.layerNumber}) IS GOLD");
                        __instance.gold = true;
                    }
                }
            }
        }
    }
}