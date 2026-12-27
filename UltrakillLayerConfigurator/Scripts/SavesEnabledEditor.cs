using System.Diagnostics;
using TMPro;
using UltrakillLayerConfigurator.Data;
using UnityEngine;
using UnityEngine.UI;

namespace UltrakillLayerConfigurator.Scripts;

public class SavesEnabledEditor : MonoBehaviour {
    private bool _updatedSaves = false;

    public void OnEnable() {
        _ = UpdateSaves();
    }

    private async Task UpdateSaves() {
        try {
            CustomMainMenuManager manager = CustomMainMenuManager.Instance;
                
            if (!_updatedSaves) {
                if (manager.canvas.transform.Find("OptionsMenu")) {
                    _updatedSaves = true;
                    Stopwatch sw = Stopwatch.StartNew();
                    sw.Start();
                    
                    await Task.Delay(50);
                    GameObject slots = manager.saves.gameObject;
                    GameObject grid = slots.transform.Find("Grid").gameObject;

                    SlotRowPanel[] allSaveSlots = grid.GetComponentsInChildren<SlotRowPanel>(true);
                    List<SlotRowPanel> allButtons = new List<SlotRowPanel>(allSaveSlots);

                    LayerPlugin.Log.LogDebug("LOAD ALL SAVE SLOTS");
                    await JsonReader.SortAllSaves(allButtons);
                    
                    LayerPlugin.Log.LogDebug($"CREATE TITLES [{JsonReader.SavesCategoriesWithButtons.Keys.Count}]");

                    GameObject titleTemplate = new GameObject("Title", typeof(RectTransform));
                    GameObject titleText = new GameObject("Title Text", typeof(TextMeshProUGUI), typeof(RectTransform));
                    titleTemplate.transform.SetParent(grid.transform);
                    titleText.transform.SetParent(titleTemplate.transform);
                    TextMeshProUGUI t = titleText.GetComponent<TextMeshProUGUI>();
                    t.autoSizeTextContainer = false;
                    t.font = grid.transform.GetChild(0).Find("Slot Text").GetComponent<TextMeshProUGUI>().font;
                    t.fontSize = 28;
                    t.alignment = TextAlignmentOptions.Center;
                    t.color = new Color(1, 1, 1, 1);
                    RectTransform titleRect = titleTemplate.GetComponent<RectTransform>();
                    titleRect.anchorMin = new Vector2(0, 0);
                    titleRect.anchorMax = new Vector2(1, 1);
                    titleRect.offsetMin = new Vector2(0, -37.5f);
                    titleRect.offsetMax = new Vector2(0, 37.5f);

                    //LayoutElement element = titleTemplate.GetComponent<LayoutElement>();
                    //element.minHeight = 50f;
                    //element.flexibleHeight = 50f;

                    RectTransform textRect = titleText.GetComponent<RectTransform>();
                    textRect.anchorMin = new Vector2(0, 0);
                    textRect.anchorMax = new Vector2(1, 1);
                    textRect.offsetMin = new Vector2(0, 0);
                    textRect.offsetMax = new Vector2(0, 0);

                    foreach (string s in JsonReader.SavesCategoriesWithButtons.Keys) {
                        GameObject title = Instantiate(titleTemplate, grid.transform);
                        title.transform.localScale = Vector3.one;
                        title.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = s;
                        LayerPlugin.Log.LogDebug($"CREATE TITLES [{s}]");
                    }

                    Destroy(titleTemplate);

                    await SortSaves(grid);

                    ScrollRect rect = CustomMainMenuManager.DefineScrollingArea("Saves",
                        grid.GetComponent<RectTransform>(),
                        slots.transform,
                        new ScrollViewParameters() {

                            scrollSensitivity = 5,
                            elasticity = 0.1f,
                            preferredElementHeight = 61.2604f,

                            viewportAnchorMax = new Vector2(1, 1),
                            viewportAnchorMin = new Vector2(0, 0),
                            viewportOffsetMin = new Vector2(0, 0),
                            viewportOffsetMax = new Vector2(0, 0),

                            contentAnchorMax = new Vector2(1, 1),
                            contentAnchorMin = new Vector2(0, 0),
                            contentOffsetMin = new Vector2(30, 0),
                            contentOffsetMax = new Vector2(-30, 0),
                            contentPivot = new Vector2(0.5f, 0.5f),

                            anchorMax = new Vector2(1, 0.5f),
                            anchorMin = new Vector2(0, 0.5f),
                            pivot = new Vector2(0.5f, 0.5f),
                            offsetMin = new Vector2(130, -250),
                            offsetMax = new Vector2(-130, 250),

                            scrollbarOffsetMin = new Vector2(-30, 0),
                            scrollbarOffsetMax = new Vector2(-0, 0),

                            //spacing = 50
                        });

                    rect.normalizedPosition = new Vector2(0, 1);

                    slots.transform.GetChild(slots.transform.childCount - 1).SetAsFirstSibling();

                    sw.Stop();
                    LayerPlugin.Log.Log($"Loaded Saves in {sw.ElapsedMilliseconds} ms");
                }
            }
        }
        catch (Exception e) {
            LayerPlugin.Log.Error(e.Message);
            LayerPlugin.Log.Error(e.StackTrace);
            throw;
        }
    }

    public Task SortSaves(GameObject parent) {
        try {
            Dictionary<string, Transform> titles = new();
            List<Transform> buttons = new();

            for (int i = 0; i < parent.transform.childCount; i++) {
                Transform t = parent.transform.GetChild(i);
                if (t.GetComponent<Image>() != null) {
                    buttons.Add(t);
                }
                else {
                    string s = t.GetChild(0).GetComponent<TextMeshProUGUI>().text;
                    LayerPlugin.Log.LogDebug($"SORTING TITLE {s}");
                    if (String.IsNullOrEmpty(s)) continue;
                    titles[s] = t;
                }
            }

            if (buttons.Count == 0) return Task.CompletedTask;
            LayerPlugin.Log.LogDebug($"DETACH FROM [{parent.name} ({parent.transform.parent.name})]");
            parent.transform.DetachChildren();
            LayerPlugin.Log.LogDebug($"{JsonReader.SavesCategoriesWithButtons.Keys.Count} ");

            for (int i = 0; i < JsonReader.SavesCategoriesWithButtons.Keys.Count; i++) {
                string category = JsonReader.SavesCategoriesWithButtons.Keys.ToArray()[i];


                if (!titles.ContainsKey(category)) continue;
                titles[category].SetParent(parent.transform);
                string s = titles[category].GetChild(0).GetComponent<TextMeshProUGUI>().text;
                titles[category].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"-- {s} --";
                LayerPlugin.Log.LogDebug($"[{category}]");

                foreach (SlotRowPanel b in JsonReader.SavesCategoriesWithButtons[category]) {
                    LayerPlugin.Log.LogDebug($"{parent.name} for {b.name}");
                    b.transform.SetParent(parent.transform);
                }
            }

            return Task.CompletedTask;

        }
        catch (Exception e) {
            LayerPlugin.Log.Error(e.Message);
            LayerPlugin.Log.Error(e.StackTrace);
            throw;
        }
    }
}