using HarmonyLib;
using TMPro;
using UltrakillLayerConfigurator.Data;
using UltrakillLayerConfigurator.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace UltrakillLayerConfigurator.Patches;

[HarmonyPatch(typeof(LayerSelect))]
[HarmonyPriority(1)]
public class LayerSelectPatch {

    static readonly AccessTools.FieldRef<LayerSelect, float> TotalScoreRef = AccessTools.FieldRefAccess<LayerSelect, float>("totalScore");
    static readonly AccessTools.FieldRef<LayerSelect, int> PerfectsRef = AccessTools.FieldRefAccess<LayerSelect, int>("perfects");
    static readonly AccessTools.FieldRef<LayerSelect, bool> SecretMissionRef = AccessTools.FieldRefAccess<LayerSelect, bool>("secretMission");
    
    [HarmonyPostfix]
    [HarmonyPatch(nameof(LayerSelect.CheckScore))]
    public static void CheckScorePostfix(LayerSelect __instance) {

        PRankColorization colorization = __instance.GetOrAddComponent<PRankColorization>();

        string layerName = __instance.transform.Find("Header").Find("Text").GetComponent<TextMeshProUGUI>().text;

        if (NemesisButtonsBehavior.IsNemesisEnabled) {
            layerName += " NEMESIS";
        }
        
        Color color = JsonReader.GetColorForLayerName(layerName);
        colorization.BackgroundColor = new Color(color.r, color.g, color.b, color.a * 0.75f);
        colorization.RankColor = color;
        
        colorization.NormalBackgroundColor = JsonReader.DefaultLayerBackColor;
        
        colorization.Background = __instance.GetComponent<Image>();
        colorization.Rank = __instance.transform.Find("Header").Find("RankPanel").GetComponent<Image>();

        if (LayerPlugin.Instance.IgnoreUnreleasedLevels.value) {
            __instance.complete = true;
            int allInactive = 0;
            LevelSelectPanel[] componentsInChildren = __instance.GetComponentsInChildren<LevelSelectPanel>(true);
            bool disabledLayer = false;
            foreach (LevelSelectPanel levelSelectPanel in componentsInChildren) {
                
                TextMeshProUGUI name = levelSelectPanel.transform.Find("Name").GetComponent<TextMeshProUGUI>();
                if (levelSelectPanel.forceOff || name.text.Contains("P-3") || name.text.Contains("???")) disabledLayer = true;
                
                RankData rank = GameProgressSaver.GetRank(levelSelectPanel.levelNumber);
                int difficulty = MonoSingleton<PrefsManager>.Instance.GetInt("difficulty");
                if (disabledLayer) {
                    allInactive++;
                    LayerPlugin.Log.LogDebug($"({__instance.layerNumber}) DISABLED [{PerfectsRef(__instance)}] {__instance.levelAmount} - {allInactive}");
                }
                else if (rank?.stats[difficulty] == null) {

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
            
            LayerPlugin.Log.LogDebug($"({__instance.layerNumber}) [{PerfectsRef(__instance)}] = {__instance.levelAmount} - {allInactive} ({trueLevelAmount}) ?");
            if (PerfectsRef(__instance) == trueLevelAmount) {
                //LayerPlugin.Log.Log($"({__instance.layerNumber}) IS PERFECT");
                __instance.allPerfects = true;

                LayerPlugin.Log.LogDebug($"({__instance.layerNumber}) [{__instance.golds}] {trueLevelAmount} - {allInactive}");
                if (__instance.golds == trueLevelAmount) {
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
        
        colorization.CanRecolorRank = __instance.allPerfects;
        colorization.CanRecolorBackground = __instance.gold;
    }
}