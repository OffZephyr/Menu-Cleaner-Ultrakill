using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace UltrakillLayerConfigurator.Scripts;

public static class NemesisButtonsBehavior {
    private static Type _configurableType = null!;
    private static Type _configurableType2 = null!;
    private static FieldInfo _isEnabledField = null!;
    private static MethodInfo _setValueField = null!;
    private static MethodInfo _getValueField = null!;

    private static Type _pluginType = null!;
    private static FieldInfo _forceNemesisLevelPathField = null!;

    public static bool IsNemesisEnabled {
        get {
            if (LayerPlugin.ModBillionNemesis.IsModActive) {
                if (_isEnabledField != null!) {
                    
                    object config = _isEnabledField.GetValue(null);
                    
                    if (_getValueField == null!) {
                        return (bool)_getValueField.Invoke(config, null);
                    }
                    
                }
            }

            return false;
        }
    }


    public static void SetEnabled(bool isEnabled) {
        if (LayerPlugin.ModBillionNemesis.IsModActive) {

            if (_configurableType == null!) {
                _configurableType = AccessTools.TypeByName("BillionNemesis.ModConfiggy");
            }
            if (_configurableType2 == null!) {
                _configurableType2 = AccessTools.TypeByName("Configgy.ConfigToggle");
            }
            if (_isEnabledField == null!) {
                _isEnabledField = AccessTools.Field(_configurableType, "IsEnabled");
            }
            if (_pluginType == null!) {
                _pluginType = AccessTools.TypeByName("BillionNemesis.Plugin");
            }
            if (_forceNemesisLevelPathField == null!) {
                _forceNemesisLevelPathField = AccessTools.Field(_pluginType, "ForceNemesisLevelPath");
            }
            
            object config = _isEnabledField.GetValue(null);
            
            if (_setValueField == null!) {
                _setValueField = AccessTools.Method(
                    _configurableType2,
                    "SetValue",
                    new[] { typeof(bool) }
                );
            }
            
            if (_getValueField == null!) {
                _getValueField = AccessTools.Method(
                    _configurableType2,
                    "GetValue",
                    Type.EmptyTypes
                );
            }
            
            _setValueField.Invoke(config, new object[] { isEnabled });
        }
    }
    public static void EnableChecks(bool isEnabled) {
        if (LayerPlugin.ModBillionNemesis.IsModActive) {
            if (isEnabled) {
                CustomMainMenuManager.Instance.SavePathPreAction = () => {
                    _forceNemesisLevelPathField.SetValue(null, true);
                };
            }
        }
    }
}