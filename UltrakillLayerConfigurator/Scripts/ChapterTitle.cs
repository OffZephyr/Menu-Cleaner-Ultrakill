using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UltrakillLayerConfigurator.Scripts;

public class ChapterTitle : MonoBehaviour {
    public List<Button> buttons = new();
    public ChapterTitle? previous;
    public string name;

    ChapterTitle() {
        name = transform.GetChild(0).GetComponent<TextMeshProUGUI>().text;
    }
    private void OnEnable() {
        transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = name;
        if (buttons.Count == 0) return;
        if (previous != null) {
            bool previousAllInactive = true;
            foreach (var button in previous.buttons) {
                if (button.gameObject.activeSelf) {
                    previousAllInactive = false;
                }
            }

            if (previousAllInactive) {
                if (previous.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text.ToLower().Contains("secondary")) {
                    transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = previous.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text;
                }

                previous.gameObject.SetActive(false);
            }
        }
    }
}