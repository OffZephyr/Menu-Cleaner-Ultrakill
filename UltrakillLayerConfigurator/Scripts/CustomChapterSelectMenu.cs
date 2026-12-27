using UnityEngine;

namespace UltrakillLayerConfigurator.Scripts;

public class CustomChapterSelectMenu : MonoBehaviour {
    private void OnEnable() {
        NemesisButtonsBehavior.SetEnabled(false);
    }
}