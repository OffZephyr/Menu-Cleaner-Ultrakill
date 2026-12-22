using UnityEngine;

namespace UltrakillLayerConfigurator.Scripts;

public class ChapterSelectSorter : MonoBehaviour {
    private void OnEnable() {
        _ = CustomMainMenuManager.Instance.SortChaptersOnOpen();
        
        NemesisButtonsBehavior.SetEnabled(false);
    }
}