using HarmonyLib;
using TMPro;
using UltrakillLayerConfigurator.Data;
using UltrakillLayerConfigurator.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace UltrakillLayerConfigurator.Patches;

[HarmonyPatch(typeof(LevelSelectPanel))]
[HarmonyPriority(1)]
public class LevelSelectPanelPatch {

    static readonly AccessTools.FieldRef<LevelSelectPanel, bool> AllSecretsRef = AccessTools.FieldRefAccess<LevelSelectPanel, bool>("allSecrets");
    
    [HarmonyPostfix]
    [HarmonyPatch(nameof(LevelSelectPanel.CheckScore))]
    public static void CheckScorePostfix(LevelSelectPanel __instance) {
        if(__instance.forceOff) return;
        
        PRankColorization colorization = __instance.GetOrAddComponent<PRankColorization>();
        
        string levelName = __instance.transform.Find("Name").GetComponent<TextMeshProUGUI>().text;
        Color color = JsonReader.GetColorForLevelName(levelName);
        colorization.BackgroundColor = new Color(color.r, color.g, color.b, color.a * 0.75f);
        colorization.RankColor = color;
        
        colorization.NormalBackgroundColor = JsonReader.DefaultLayerBackColor;
        
        colorization.Background = __instance.GetComponent<Image>();
        colorization.Rank = __instance.transform.Find("Stats").Find("Rank").GetComponent<Image>();
        
        RankData rank = GameProgressSaver.GetRank(__instance.levelNumber);

        int difficulty = MonoSingleton<PrefsManager>.Instance.GetInt("difficulty");
        
        bool isPRank = rank.ranks[difficulty] == 12 && (rank.majorAssists == null || !rank.majorAssists[difficulty]);
        bool hasAllSecrets = AllSecretsRef(__instance) || rank.secretsAmount == 0;
        bool didChallenge = rank.challenge || !__instance.challengeIcon;
        bool isGold = didChallenge && isPRank && hasAllSecrets;
        
        colorization.CanRecolorRank = isPRank;
        colorization.CanRecolorBackground = isGold;
    }
}