using System.Reflection;
using Configgy;
using HarmonyLib;

namespace UltrakillLayerConfigurator.Scripts;

public static class NemesisButtonsBehavior {
    public static void SetEnabled(bool isEnabled) {
        if (LayerPlugin.IsBillionNemesisInstalled) {

            Type configurableType = AccessTools.TypeByName("BillionNemesis.ModConfiggy");
            if (configurableType != null) { 
                FieldInfo field = AccessTools.Field(configurableType, "IsEnabled");
                object? value = field?.GetValue(null);

                if (value is ConfigToggle t) {
                    t.SetValue(isEnabled);
                }
            }
        }
    }
}