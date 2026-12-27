using UnityEngine;
using UnityEngine.Events;

namespace UltrakillLayerConfigurator.Scripts;

public class CustomChapterButton : MonoBehaviour {
    public CustomChapterTitle chapterTitle = null!;
    
    private void OnEnable() {
        transform.localScale = Vector3.one;
    }
}