using System.Reflection;
using HarmonyLib;
using TMPro;
using UltrakillLayerConfigurator.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace UltrakillLayerConfigurator.Patches;

[HarmonyPatch(typeof(ChapterSelectButton))]
public class ChapterSelectButtonPatch {
    
    static readonly AccessTools.FieldRef<ChapterSelectButton, Sprite> OriginalSpriteRef = AccessTools.FieldRefAccess<ChapterSelectButton, Sprite>("originalSprite");
    static readonly AccessTools.FieldRef<ChapterSelectButton, Sprite> OriginalRankSpriteRef = AccessTools.FieldRefAccess<ChapterSelectButton, Sprite>("originalRankSprite");
    static readonly AccessTools.FieldRef<ChapterSelectButton, Sprite> PRankButtonBgRef = AccessTools.FieldRefAccess<ChapterSelectButton, Sprite>("buttonOnP");
    static readonly AccessTools.FieldRef<ChapterSelectButton, Sprite> PRankRankButtonRef = AccessTools.FieldRefAccess<ChapterSelectButton, Sprite>("rankOnP");
    static readonly AccessTools.FieldRef<ChapterSelectButton, Image> ButtonBgRef = AccessTools.FieldRefAccess<ChapterSelectButton, Image>("buttonBg");
    static readonly AccessTools.FieldRef<ChapterSelectButton, Image> RankButtonRef = AccessTools.FieldRefAccess<ChapterSelectButton, Image>("rankButton");

    private static bool switchedLast = false;
    [HarmonyPostfix]
    [HarmonyPatch(nameof(ChapterSelectButton.CheckScore))]
    public static void CheckScorePostfix(ChapterSelectButton __instance) {
        
        CustomChapterButton button = __instance.GetComponent<CustomChapterButton>();
        if (button) {
            button.chapterTitle.OnEnableEnd();
        }
        
        if (__instance.golds != __instance.layersInChapter.Length) {
            ButtonBgRef(__instance).sprite = OriginalSpriteRef(__instance);
        }

        if (__instance.allPerfects != __instance.layersInChapter.Length) {
            RankButtonRef(__instance).sprite = OriginalRankSpriteRef(__instance);
        }
    }
    [HarmonyPrefix]
    [HarmonyPatch(nameof(ChapterSelectButton.CheckScore))]
    public static void CheckScorePrefix(ChapterSelectButton __instance) {
        
        ButtonBgRef(__instance).sprite = OriginalSpriteRef(__instance);
        RankButtonRef(__instance).sprite = OriginalRankSpriteRef(__instance);
    }
}