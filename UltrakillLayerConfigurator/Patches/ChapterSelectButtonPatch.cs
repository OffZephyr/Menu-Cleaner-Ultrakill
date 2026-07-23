using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UltrakillLayerConfigurator.Patches;

[HarmonyPatch(typeof(ChapterSelectButton))]
public class ChapterSelectButtonPatch {
    
    private static readonly Type PluginType = AccessTools.TypeByName("BillionNemesis.Plugin");

    private static bool switchedLast = false;
    [HarmonyPostfix]
    [HarmonyPatch("CheckScore")]
    public static void CheckScorePostfix(ChapterSelectButton __instance)
    {
        
    }
    [HarmonyPrefix]
    [HarmonyPatch("CheckScore")]
    public static void CheckScorePrefix(ChapterSelectButton __instance) {
        Sprite sprite = __instance.rankText.transform.parent.GetComponent<Image>().sprite;
        
        if (LayerPlugin.isBillionNemesisInstalled) {
            Type type = AccessTools.TypeByName("BillionNemesis.Plugin");
            if (type != null)
            AccessTools.Field(type, "IsEnabled");
            
            if (PluginType != null)
            {
                FieldInfo field = AccessTools.Field(PluginType, "IsEnabled");
                object configToggle = field?.GetValue(null);

                if (configToggle != null) {
                    bool condition = __instance.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text.ToLower().Contains("nemesis");
                    if (switchedLast != condition) {
                        switchedLast = condition;
                        MethodInfo setValue = AccessTools.Method(configToggle.GetType(), "SetValue");

                        setValue?.Invoke(configToggle, new object[] { condition });
                    }
                }
            }
        }
    }
}