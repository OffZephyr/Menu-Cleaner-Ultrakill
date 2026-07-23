using System.Collections;
using System.Diagnostics;
using System.Reflection;
using HarmonyLib;
using TMPro;
using UltrakillLayerConfigurator.Data;
using UltrakillLayerConfigurator.Data.Layers;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;
using Debug = System.Diagnostics.Debug;
using Object = UnityEngine.Object;

namespace UltrakillLayerConfigurator.Scripts;

[DefaultExecutionOrder(5000)]
public class CustomMainMenuManager : MonoBehaviour {
    public static CustomMainMenuManager Instance { get; private set; }

    private GameObject canvas;
    private GameObject gameController;
    private GameObject mainMenu;
    private GameObject difficultySelection;
    private GameObject chapterSelection;
    private GameObject chapters;

    private bool _updatedDifficulties = false;
    private bool _updatedChapters = false;
    private bool _updatedLayers = false;
    private bool _openedDifficulties = false;
    private bool _openedChapters = false;
    private ScrollRect _difficultyRect;
    
    private static readonly Type PluginType = AccessTools.TypeByName("BillionNemesis.Plugin");
    private static readonly Dictionary<int, Sprite> PanelIconCache = new Dictionary<int, Sprite>();
    public static readonly Dictionary<int, string> NameCache = new Dictionary<int, string>();
    
    public static readonly Dictionary<ChapterSelectButton, Color> ChapterPRankColorCache = new Dictionary<ChapterSelectButton, Color>();
    public static readonly Dictionary<LayerSelect, Color> LayerPRankColorCache = new Dictionary<LayerSelect, Color>();
    public static readonly Dictionary<LevelSelectPanel, Color> LevelPRankColorCache = new Dictionary<LevelSelectPanel, Color>();
    
    public static readonly Dictionary<ChapterSelectButton, Color> ChapterBaseColorCache = new Dictionary<ChapterSelectButton, Color>();
    public static readonly Dictionary<LayerSelect, Color> LayerBaseColorCache = new Dictionary<LayerSelect, Color>();
    public static readonly Dictionary<LevelSelectPanel, Color> LevelBaseColorCache = new Dictionary<LevelSelectPanel, Color>();

    public static void Create() {
        if (!Instance || FindObjectsOfType<CustomMainMenuManager>().Length == 0) {
            GameObject go = new GameObject("CustomMainMenuManager");
            CustomMainMenuManager manager = go.AddComponent<CustomMainMenuManager>();
            Instance = manager;
        }
    }

    private void Start() {
        foreach (LevelSelectPanel panel in FindObjectsByType<LevelSelectPanel>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID)) {
            int num = panel.levelNumber;

            if (num == 100 || num == 666) {
                num += panel.levelNumberInLayer - 1;
            }
            
            PanelIconCache.TryAdd(num, panel.transform.Find("Image").GetComponent<Image>().sprite);
        }
        
        canvas = GameObject.Find("/Canvas");
        gameController = GameObject.Find("GameController");
        JsonReader.ChapterNumber = 999;
    }

    private void LateUpdate() {
        if (canvas != null) {
            RedoDifficulties();
            RedoChapters();
            //RedoLayers();
        }
    }


    private async void RedoLayers() {
        if (!_updatedLayers) {
            //GameObject chapterSelection = canvas.transform.Find("Chapter Select").gameObject;
            if (chapterSelection) {
                Transform parent = chapterSelection.transform.parent;
                Transform ChapterBaseTransform = parent.Find("Level Select (Act I)");
                if (ChapterBaseTransform) {
                    Stopwatch sw = Stopwatch.StartNew();
                    GameObject ChapterTemplate = Instantiate(ChapterBaseTransform.gameObject, parent);
                    ChapterTemplate.name = "Chapter";
                    ScrollRect scroll = ChapterTemplate.GetComponentInChildren<ScrollRect>();
                    GameObject layerTemplate = Instantiate(scroll.content.transform.Find("Layer 1 Limbo").gameObject, scroll.content.transform);
                    layerTemplate.name = "Layer";
                    foreach (Transform child in scroll.content.transform) {
                        if (child.gameObject != layerTemplate) {
                            Destroy(child.gameObject);
                        }
                    }
                    GameObject levelRow = layerTemplate.transform.Find("Level Row").gameObject;
                    GameObject levelTemplate = Instantiate(levelRow.transform.GetChild(0).gameObject, levelRow.transform);
                    levelTemplate.name = "Level";
                    foreach (Transform child in levelRow.transform) {
                        if (child.gameObject != levelTemplate) {
                            Destroy(child.gameObject);
                        }
                    }
                    
                    _updatedLayers = true;

                    await JsonReader.PopulateCategories();


                    foreach (string category in JsonReader.ChapterCategoriesWithButtons.Keys) {
                        for (int i = 0; i < JsonReader.ChapterCategoriesWithButtons[category].Count; i++) {
                            Button b = JsonReader.ChapterCategoriesWithButtons[category][i];
                            
                            ChapterSelectButton chapSelect = b.GetComponent<ChapterSelectButton>();
                            if(chapSelect == null) continue;

                            string buttonName = b.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text.ToLower();
                            if (JsonReader.ChapterDefinitions.ContainsKey(buttonName)) {
                                
                                ChapterEntry entry = JsonReader.ChapterDefinitions[buttonName];
                                ChapterBaseColorCache.Add(chapSelect, ChapterDatabase.ToColor(entry.DefaultColor));
                                ChapterPRankColorCache.Add(chapSelect, ChapterDatabase.ToColor(entry.PrankColor));
                                
                                GameObject chapterBase = Instantiate(ChapterBaseTransform.gameObject, parent);
                                chapterBase.name = entry.Name;
                                LevelSelectAct levelSelectAct = chapterBase.GetComponent<LevelSelectAct>();
                                Button button = chapSelect.GetComponent<Button>();
                                
                                button.onClick = new Button.ButtonClickedEvent();
                                button.onClick.AddListener(() => {
                                    chapterSelection.SetActive(false);
                                    chapterBase.SetActive(true);
                                });
                                
                                MenuActSelect menuActSelect = chapSelect.GetComponent<MenuActSelect>();
                                menuActSelect.nameWhenDisabled = entry.DisabledName;
                                menuActSelect.requiredLevels = entry.RequiredLevels;
                                menuActSelect.hideWhenOff = entry.HideWhenOff;
                                menuActSelect.primeLevels = entry.PrimeLevels;
                                menuActSelect.forceOff = entry.ForceOff;
                                
                                ScrollRect scrollRect = chapterBase.GetComponentInChildren<ScrollRect>();
                                foreach (Transform child in scrollRect.content.transform) {
                                    Destroy(child.gameObject);
                                }


                                List<LayerSelect> layers = new List<LayerSelect>();
                                foreach (LayerEntry layer in entry.Layers) {
                                    GameObject layerObject = Instantiate(layerTemplate, scrollRect.content.transform);
                                    layerObject.name = layer.Name;
                                    LayerSelect l = layerObject.GetComponent<LayerSelect>();
                                    LayerBaseColorCache.Add(l, ChapterDatabase.ToColor(layer.DefaultColor));
                                    LayerPRankColorCache.Add(l, ChapterDatabase.ToColor(layer.PrankColor));
                                    
                                    layers.Add(l);
                                    
                                    l.layerNumber = layer.LayerNumber;
                                    l.levelAmount = layer.Missions.Count;
                                    DebugLog.LogDebug(l.levelAmount + " levels in layer " + l.layerNumber);

                                    l.noSecretMission = layer.SecretMission.LevelNumber == -1;
                                    if (!l.noSecretMission) {
                                        l.secretMissionPanel.missionNumber = layer.SecretMission.LevelNumber;
                                    }
                                    
                                        
                                    Button secretLevelButton = l.secretMissionPanel.GetComponent<Button>();
                                    secretLevelButton.onClick = new Button.ButtonClickedEvent();
                                    secretLevelButton.onClick.AddListener(() => {
                                        gameController.GetComponent<OptionsManager>().ChangeLevelAbrupt("Level " + layer.SecretMission.LeaderboardLevel);
                                    });

                                    
                                    GameObject Header = layerObject.transform.GetChild(0).gameObject;

                                    Header.GetComponentInChildren<TextMeshProUGUI>().text = layer.Name;
                                    
                                    GameObject levels = layerObject.transform.GetChild(1).gameObject;
                                    
                                    foreach (Transform child in levels.transform) {
                                        Destroy(child.gameObject);
                                    }

                                    foreach (MissionEntry mission in layer.Missions) {
                                        GameObject levelObject = Instantiate(levelTemplate, levels.transform);
                                        Button levelButton = levelObject.GetComponent<Button>();
                                        
                                        levelButton.onClick = new Button.ButtonClickedEvent();
                                        levelButton.onClick.AddListener(() => {
                                            gameController.GetComponent<OptionsManager>().ChangeLevelAbrupt("Level " + mission.LeaderboardLevel);
                                        });
                                        
                                        levelObject.name = mission.Name;
                                        LevelSelectPanel level = levelObject.GetComponent<LevelSelectPanel>();
                                        LevelBaseColorCache.Add(level, ChapterDatabase.ToColor(mission.DefaultColor));
                                        LevelPRankColorCache.Add(level, ChapterDatabase.ToColor(mission.PrankColor));
                                        
                                        level.levelNumberInLayer = layer.Missions.IndexOf(mission) + 1;
                                        
                                        level.levelNumber = mission.LevelNumber;

                                        if (mission.Name != "") {
                                            level.transform.Find("Name").GetComponent<TextMeshProUGUI>().text = mission.Name;
                                            NameCache[level.levelNumber] = mission.Name;
                                        }

                                        if (!string.IsNullOrWhiteSpace(mission.UnlockedThumbnailPath)) {
                                            
                                        }
                                        else {
                                            int num = mission.LevelNumber;
                                            if (num == 100 || num == 666) {
                                                num += level.levelNumberInLayer - 1;
                                                level.challengeIcon.gameObject.SetActive(false);
                                                level.challengeIcon = null;
                                                RectTransform rank = level.transform.Find("Stats").Find("Rank").GetComponent<RectTransform>();
                                                rank.anchorMin = new Vector2(0.5f, 0);
                                                rank.anchorMax = new Vector2(0.5f, 0);
                                                rank.pivot = new Vector2(0.5f, 0.5f);
                                                rank.offsetMin = new Vector2(-30, 10);
                                                rank.offsetMax = new Vector2(30, 70);
                                                
                                            }
                                            level.transform.Find("Image").GetComponent<Image>().sprite = PanelIconCache[num];
                                        }

                                        level.leaderboardPanel.GetComponent<LevelSelectLeaderboard>().layerLevelNumber = mission.LeaderboardLevel;
                                    }
                                }
                                
                                chapSelect.layersInChapter = layers.ToArray();
                                chapSelect.CheckScore();

                                foreach (LayerSelect layer in layers) {
                                    
                                    LevelSelectPanel[] componentsInChildren = layer.GetComponentsInChildren<LevelSelectPanel>(true);
                                    foreach (LevelSelectPanel level in componentsInChildren) {
                                        //level.transform.Find("Name").GetComponent<TextMeshProUGUI>().text = NameCache[level];
                                    }
                                }
                            }
                        }
                    }
                    sw.Stop();
                    DebugLog.Log($"Loaded Layers in {sw.ElapsedMilliseconds} ms");
                }
            }
        }
    }

    private async void RedoChapters() {
        await Task.Delay(50);
        if (!_updatedChapters) {
            Transform search = canvas.transform.Find("Chapter Select");
            if (search == null) return;
            chapterSelection = search.gameObject;
            if (chapterSelection) {
                Stopwatch sw = Stopwatch.StartNew();
                chapters = chapterSelection.transform.Find("Chapters").gameObject;

                Button[] allChapters = chapters.GetComponentsInChildren<Button>(true);
                List<Button> allButtons = new List<Button>(allChapters);
                
                if (allButtons.Count == 0) return;
                _updatedChapters = true;
                
                GameObject primary = chapters.transform.Find("Primary").gameObject;
                GameObject secondary = chapters.transform.Find("Secondary").gameObject;
                
                Destroy(secondary);

                if (LayerPlugin.isBillionNemesisInstalled) {
                    GameObject DifficultyTitle = chapterSelection.transform.Find("Title (2)").gameObject;

                    String text = DifficultyTitle.GetComponent<TextMeshProUGUI>().text;
                    text = text.Replace("\n<color=#ff00af>(NEMESIS)</color>", "");
                    DifficultyTitle.GetComponent<TextMeshProUGUI>().text = text;

                    GameObject preludeButtonOriginal = chapters.transform.Find("Prelude").gameObject;
                    ChapterSelectButton chapter0 = preludeButtonOriginal.GetComponent<ChapterSelectButton>();
                    GameObject actIButtonOriginal = chapters.transform.Find("Act I").gameObject;
                    ChapterSelectButton chapter1 = actIButtonOriginal.GetComponent<ChapterSelectButton>();
                    GameObject actIiButtonOriginal = chapters.transform.Find("Act II").gameObject;
                    ChapterSelectButton chapter2 = actIiButtonOriginal.GetComponent<ChapterSelectButton>();
                    GameObject actIiiButtonOriginal = chapters.transform.Find("Act III").gameObject;
                    ChapterSelectButton chapter3 = actIiiButtonOriginal.GetComponent<ChapterSelectButton>();

                    Type changedInfoType = AccessTools.TypeByName("BillionNemesis.ChangedInfo");

                    if (changedInfoType != null) {
                        FieldInfo field = AccessTools.Field(changedInfoType, "ChangedChapters");
                        object value = field?.GetValue(null);

                        if (value is IEnumerable<string> changedChapters) {

                            if (changedChapters.Contains<string>(chapter0.name)) {
                                GameObject preludeButton =
                                    Instantiate(preludeButtonOriginal, chapterSelection.transform);
                                preludeButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text =
                                    "<color=#ff00af>[NEMESIS]</color> PRELUDE";
                                allButtons.Add(preludeButton.GetComponent<Button>());
                            }

                            if (changedChapters.Contains<string>(chapter1.name)) {
                                GameObject actIButton = Instantiate(actIButtonOriginal, chapterSelection.transform);
                                actIButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text =
                                    "<color=#ff00af>[NEMESIS]</color> ACT I";
                                allButtons.Add(actIButton.GetComponent<Button>());
                            }

                            if (changedChapters.Contains<string>(chapter2.name)) {
                                GameObject actIiButton = Instantiate(actIiButtonOriginal, chapterSelection.transform);
                                actIiButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text =
                                    "<color=#ff00af>[NEMESIS]</color> ACT II";
                                allButtons.Add(actIiButton.GetComponent<Button>());
                            }

                            if (changedChapters.Contains<string>(chapter3.name)) {
                                GameObject actIiiButton = Instantiate(actIiiButtonOriginal, chapterSelection.transform);
                                actIiiButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text =
                                    "<color=#ff00af>[NEMESIS]</color> ACT III";
                                allButtons.Add(actIiiButton.GetComponent<Button>());
                            }

                        }
                    }
                }

                //DebugLog.Log(allButtons.Count);
                DebugLog.LogDebug("LOAD ALL CHAPTERS");
                await JsonReader.LoadAllChapters(allButtons);
                
                DebugLog.LogDebug($"CREATE TITLES [{JsonReader.ChapterCategoriesWithButtons.Keys.Count}]");
                ChapterTitle previousChapterTitle = null;
                foreach (string s in JsonReader.ChapterCategoriesWithButtons.Keys) {
                    GameObject title = Instantiate(primary, chapters.transform);
                    title.transform.localScale = Vector3.one;
                    title.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = s;
                    ChapterTitle chapterTitle = title.AddComponent<ChapterTitle>();
                    chapterTitle.buttons = JsonReader.ChapterCategoriesWithButtons[s];
                    if (previousChapterTitle) {
                        chapterTitle.previous = previousChapterTitle;
                    }

                    previousChapterTitle = chapterTitle;
                }
                Destroy(primary);
                
                await SortChapters(chapters);

                ScrollRect rect = CreateChapterScrollView(chapters.GetComponent<RectTransform>(), chapterSelection.transform);
                
                rect.normalizedPosition = new Vector2(0, 1);
                
                sw.Stop();
                DebugLog.Log($"Loaded Chapters in {sw.ElapsedMilliseconds} ms");
            }
        }
        else {
            if (chapterSelection) {
                if (chapters) {
                    Button[] allChapters = chapters.GetComponentsInChildren<Button>(true);
                    List<Button> allButtons = new List<Button>(allChapters);
                    if (JsonReader.ChapterNumber != allButtons.Count && allButtons.Count != 0) {
                        DebugLog.LogDebug($"{JsonReader.ChapterNumber} != {allButtons.Count}");

                        await JsonReader.SortAllChapters(allButtons);
                        await SortChapters(chapters);
                    }
                }
            }
        }
    }
    private async Task SortChapters(GameObject parent) {
        
        Dictionary<string, Transform> titles = new();
        List<Transform> buttons = new();
        
        for (int i = 0; i < parent.transform.childCount; i++) {
            Transform t = parent.transform.GetChild(i);
            if (t.GetComponent<Button>() != null) {
                buttons.Add(t);
            }
            else {
                string s = t.GetChild(0).GetComponent<TextMeshProUGUI>().text;
                if (titles.ContainsKey(s)) {
                    titles[s] = (t);
                }
                else {
                    titles.Add(s, t);
                }
            }
        }

        if (buttons.Count == 0) return;
        DebugLog.LogDebug($"DETACH FROM [{parent.name} ({parent.transform.parent.name})]");
        parent.transform.DetachChildren();
        
        for (int i = 0; i < JsonReader.ChapterCategoriesWithButtons.Keys.Count; i++) {
            string category = JsonReader.ChapterCategoriesWithButtons.Keys.ToArray()[i];
            
            titles[category].SetParent(parent.transform);
            DebugLog.LogDebug($"[{category}]");
                    
            //DebugLog.Log(category);
            foreach (Button b in JsonReader.ChapterCategoriesWithButtons[category]) {
                b.transform.SetParent(parent.transform);
                DebugLog.LogDebug($"[{b.name}] attached to [{parent.name}]");
                if (LayerPlugin.isBillionNemesisInstalled) {
                    if (b.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text.ToLower().Contains("nemesis")) {
                        b.onClick.AddListener(() => {
                                
                            if (PluginType != null)
                            {
                                FieldInfo field = AccessTools.Field(PluginType, "IsEnabled");
                                object configToggle = field?.GetValue(null);

                                if (configToggle != null)
                                {
                                    MethodInfo setValue = AccessTools.Method(configToggle.GetType(), "SetValue");

                                    setValue?.Invoke(configToggle, new object[] { true });
                                }
                            }
                            b.GetComponent<ChapterSelectButton>().CheckScore();
                        });
                    }
                }
                //DebugLog.Log(category + ": " + b.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text);
            }
        }
                
        List<GameObject> toActivate = new List<GameObject>();
        for (int i = 0; i < parent.transform.childCount; i++) {
            toActivate.Add(parent.transform.GetChild(i).gameObject);
        }

        parent.GetComponent<ObjectActivateInSequence>().objectsToActivate = toActivate.ToArray();
        return;
    }

    private async void RedoDifficulties() {
        if (!_updatedDifficulties) {
            Transform search = canvas.transform.Find("Difficulty Select (1)");
            //DebugLog.Log("AttemptingDifficultyRedo + " + (search == null) + " + " + canvas.transform.childCount);
            if (search == null) return;
            difficultySelection = search.gameObject;
            if (difficultySelection) {
                Stopwatch sw = Stopwatch.StartNew();
                GameObject interactables = difficultySelection.transform.Find("Interactables").gameObject;
                _updatedDifficulties = true;
                
                ObjectActivateInSequence seq = interactables.GetComponent<ObjectActivateInSequence>();

                DifficultySelectButton[] allDifficulties = (DifficultySelectButton[])FindObjectsOfType(typeof(DifficultySelectButton), true);

                await JsonReader.LoadAllDifficulties(allDifficulties);
                
                List<GameObject> objectsToActivate = new();
                GameObject title = interactables.transform.Find("Title").gameObject;
                GameObject tip = interactables.transform.Find("Assist Tip").gameObject;
                objectsToActivate.Add(title);

                _difficultyRect = CreateDifficultyScrollView(interactables.transform);

                DifficultyMenuCategoryObject difObj = new DifficultyMenuCategoryObject(interactables);
                
                for(int i = 0; i < JsonReader.DifficultyCategoriesWithButtons.Keys.Count; i++) {
                    string category = JsonReader.DifficultyCategoriesWithButtons.Keys.ToArray()[i];
                    
                    GameObject t = difObj.CreateNew(ref objectsToActivate, category, JsonReader.DifficultyCategoriesWithButtons[category]);
                    t.transform.SetParent(_difficultyRect.content);
                    t.transform.localScale = new Vector3(1, 1, 1);
                    t.GetComponent<LayoutElement>().preferredHeight = 90 + (JsonReader.DifficultyCategoriesWithButtons[category].Count * 55);
                    
                    t.GetComponent<RectTransform>().offsetMax += new Vector2(0, 100);
                    //t.transform.localPosition = new Vector3(-615.15f, 200 - 200 * i, 0);
                }
                difObj.Destroy();
                
                DebugLog.Log(allDifficulties.Length + " DIFFICULTIES FOUND!");
                if (allDifficulties.Length <= 6) {
                    _difficultyRect.verticalScrollbar.gameObject.SetActive(false);
                    _difficultyRect.scrollSensitivity = 0;
                    _difficultyRect.vertical = false;
                    _difficultyRect.verticalScrollbar = null;
                }
                
                objectsToActivate.Add(tip);
                //objectsToActivate.AddRange(seq.objectsToActivate);

                foreach (GameObject go in seq.objectsToActivate) {
                    if (!objectsToActivate.Contains(go)) {
                        Destroy(go);
                    }
                }
                seq.objectsToActivate = objectsToActivate.ToArray();
                
                LayoutRebuilder.ForceRebuildLayoutImmediate(_difficultyRect.content);
                _difficultyRect.normalizedPosition = new Vector2(0, 1);

                
                sw.Stop();
                DebugLog.Log($"Loaded Difficulties in {sw.ElapsedMilliseconds} ms");
                
                //GameObject text = interactables.transform.Find("Title").gameObject;
                //
                //GameObject pageText = Instantiate(text, interactables.transform);
                //pageText.name = "PageText";
                //pageText.transform.SetParent(interactables.transform);
                //pageText.transform.localPosition = new Vector3(-620, -277.5f, 0);
                //TMP_Text pageTextComponent = pageText.GetComponent<TMP_Text>();
                //pageTextComponent.fontSize = 24;
            }
        }
        else {
            if (difficultySelection && _difficultyRect) {
                if (_openedDifficulties != difficultySelection.activeSelf) {
                    _openedDifficulties = difficultySelection.activeSelf;
                    _difficultyRect.normalizedPosition = new Vector2(0, 1);
                }
            }
        }
    }


    public static ScrollRect CreateChapterScrollView(RectTransform content, Transform parent) {
        ScrollRect scrollRect = CreateScrollView("Chapter", parent);
        scrollRect.content = content;
        scrollRect.content.transform.SetParent(scrollRect.viewport.transform, false);

        ContentSizeFitter fitter = scrollRect.content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        for (int i = 0; i < scrollRect.content.childCount; i++) {
            GameObject go = scrollRect.content.transform.GetChild(i).gameObject;
            LayoutElement e = go.AddComponent<LayoutElement>();
            e.preferredHeight = 54;
        }
        
        scrollRect.scrollSensitivity = 5;
        scrollRect.elasticity = 0.1f;
        
        scrollRect.viewport.anchorMax = new Vector2(1, 1);
        scrollRect.viewport.anchorMin = new Vector2(0, 0);
        scrollRect.viewport.offsetMin = new Vector2(0, 0);
        scrollRect.viewport.offsetMax = new Vector2(0, 0);
        
        scrollRect.content.anchorMax = new Vector2(1, 1);
        scrollRect.content.anchorMin = new Vector2(0, 0);
        scrollRect.content.offsetMin = new Vector2(0, 0);
        scrollRect.content.offsetMax = new Vector2(0, 0);
        scrollRect.content.pivot = new Vector2(0.5f, 1);
        
        RectTransform scrollRectTransform = scrollRect.GetComponent<RectTransform>();
        scrollRectTransform.anchorMax = new Vector2(1, 1);
        scrollRectTransform.anchorMin = new Vector2(0, 0);
        scrollRectTransform.pivot = new Vector2(0.5f, 0.5f);
        scrollRectTransform.offsetMin = new Vector2(0, 50);
        scrollRectTransform.offsetMax = new Vector2(0, -150);
        scrollRectTransform.sizeDelta = new Vector2(0, -200);

        RectTransform scrollbarRect = scrollRect.verticalScrollbar.GetComponent<RectTransform>();
        
        scrollbarRect.pivot = new Vector2(0, 0.5f);
        scrollbarRect.anchorMin = new Vector2(0.5f, 0);
        scrollbarRect.anchorMax = new Vector2(0.5f, 1);
        scrollbarRect.offsetMax = new Vector2(240, 0);
        scrollbarRect.offsetMin = new Vector2(220, 0);

        return scrollRect;
    }
    public static ScrollRect CreateDifficultyScrollView(Transform parent) {
        ScrollRect scrollRect = CreateScrollView("Difficulty", parent);
        
        scrollRect.scrollSensitivity = 5;
        scrollRect.elasticity = 0.1f;
        
        scrollRect.viewport.anchorMax = new Vector2(1, 1);
        scrollRect.viewport.anchorMin = new Vector2(0, 0);
        scrollRect.viewport.offsetMin = new Vector2(0, 0);
        scrollRect.viewport.offsetMax = new Vector2(0, 0);
        
        scrollRect.content.anchorMax = new Vector2(1, 1);
        scrollRect.content.anchorMin = new Vector2(0, 0);
        scrollRect.content.offsetMin = new Vector2(24.85f, 0);
        scrollRect.content.offsetMax = new Vector2(0, 0);
        
        RectTransform scrollRectTransform = scrollRect.GetComponent<RectTransform>();
        scrollRectTransform.anchorMax = new Vector2(0, 1);
        scrollRectTransform.anchorMin = new Vector2(0, 0);
        scrollRectTransform.pivot = new Vector2(0, 0.5f);
        scrollRectTransform.offsetMin = new Vector2(0, 50);
        scrollRectTransform.offsetMax = new Vector2(842, -100);
        scrollRectTransform.sizeDelta = new Vector2(842, -150);

        RectTransform scrollbarRect = scrollRect.verticalScrollbar.GetComponent<RectTransform>();
        
        scrollbarRect.offsetMin = new Vector2(-420, 0);
        scrollbarRect.offsetMax = new Vector2(-400, 0);
        
        return scrollRect;
    }
    public static ScrollRect CreateScrollView(string name, Transform parent)
    {
        GameObject root = new(name + " Scroll View", typeof(RectTransform), typeof(Image), typeof(Mask), typeof(ScrollRect));
        root.transform.SetParent(parent, false);
        root.GetComponent<Image>().color = new Color(0, 0, 0, 0.05f);
        
        ScrollRect scrollRect = root.GetComponent<ScrollRect>();

        GameObject viewport = new("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
        viewport.transform.SetParent(root.transform, false);
        viewport.GetComponent<Image>().color = new Color(0, 0, 0, 0.05f);

        Mask mask = viewport.GetComponent<Mask>();
        mask.showMaskGraphic = false;

        GameObject content = new("Content", typeof(RectTransform));
        content.transform.SetParent(viewport.transform, false);

        VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
        layout.childForceExpandHeight = false;
        layout.childControlHeight = true;
        layout.spacing = 0;
        layout.padding.top = 0;
        layout.padding.bottom = 0;
        layout.padding.left = 2;
        layout.padding.right = 2;

        ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Scrollbar? instance = FindObjectsOfType(typeof(Scrollbar), true).Where(e => e.name == "Scrollbar (1)").FirstOrDefault() as Scrollbar;
        if (!instance.gameObject) {
            LayerPlugin.Log.LogError("NO SCROLLBAR FOUND");
        }
        GameObject scrollbarGO = Instantiate(instance.gameObject);
        scrollbarGO.transform.SetParent(root.transform, false);

        Scrollbar scrollbar = scrollbarGO.GetComponent<Scrollbar>();
        scrollbar.direction = Scrollbar.Direction.BottomToTop;

        scrollRect.viewport = viewport.GetComponent<RectTransform>();
        scrollRect.content = content.GetComponent<RectTransform>();
        scrollRect.verticalScrollbar = scrollbar;
        scrollRect.vertical = true;
        scrollRect.horizontal = false;

        return scrollRect;
    }
}