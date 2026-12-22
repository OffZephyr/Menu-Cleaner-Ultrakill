using UnityEngine;
using UnityEngine.Events;

namespace UltrakillLayerConfigurator.Scripts;

public class CustomChapterTitle : MonoBehaviour {
    
    public UnityAction<bool> OnEnableEvent = null!;

    private void OnEnable() {
        OnEnableEvent.Invoke(true);
    }

    public void OnEnableEnd() {
        OnEnableEvent.Invoke(false);
    }
}