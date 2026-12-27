using UnityEngine;
using UnityEngine.Events;

namespace UltrakillLayerConfigurator.Scripts;

public class CustomChapterTitle : MonoBehaviour {
    
    public UnityAction<bool> OnEnableEvent = null!;

    public void OnEnableStart() {
        OnEnableEvent.Invoke(true);
    }

    public void OnEnableEnd() {
        OnEnableEvent.Invoke(false);
        if (CustomMainMenuManager.Instance) {
            CustomMainMenuManager.Instance.ResetCurrentPath(); 
        }
    }
}