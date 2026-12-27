using System.Collections;
using System.Diagnostics;
using System.Reflection;
using HarmonyLib;
using TMPro;
using UltrakillLayerConfigurator.Data;
using UltrakillLayerConfigurator.Data.Layers;
using UltrakillModLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Windows;
using Debug = System.Diagnostics.Debug;
using Object = UnityEngine.Object;

namespace UltrakillLayerConfigurator.Scripts;

[DefaultExecutionOrder(5000)]
public class CustomMainMenuManager : MonoBehaviour {
    public static CustomMainMenuManager Instance { get; private set; }

    private GameObject gameController;
    private GameObject mainMenu;
    private GameObject difficultySelection;
    public GameObject chapterSelection;
    private GameObject chapters;
    private GameObject chapterSelection2;
    private GameObject chapters2;
    private GameObject quickAccessGrid;
    
    public GameObject canvas;
    public GameObject optionsMenu;
    public GameObject saves;

    private bool _updatedDifficulties = false;
    private bool _updatedChapters = false;
    private bool _updatedSaves = false;
    private bool _updatedLayers = false;
    private bool _updatedUltraskins = false;
    private bool _updatedQuickAccess = false;
    private bool _updatedStrayMode = false;
    private bool _openedDifficulties = false;
    private bool _openedChapters = false;
    private bool _openedSaves = false;
    private bool _madeChaptersScrollView = false;
    private ScrollRect _difficultyRect;
    
    private static readonly Dictionary<int, Sprite> PanelIconCache = new Dictionary<int, Sprite>();
    public static readonly Dictionary<int, string> NameCache = new Dictionary<int, string>();
    
    public static readonly Dictionary<ChapterSelectButton, Color> ChapterPRankColorCache = new Dictionary<ChapterSelectButton, Color>();
    public static readonly Dictionary<LayerSelect, Color> LayerPRankColorCache = new Dictionary<LayerSelect, Color>();
    public static readonly Dictionary<LevelSelectPanel, Color> LevelPRankColorCache = new Dictionary<LevelSelectPanel, Color>();
    
    public static readonly Dictionary<ChapterSelectButton, Color> ChapterBaseColorCache = new Dictionary<ChapterSelectButton, Color>();
    public static readonly Dictionary<LayerSelect, Color> LayerBaseColorCache = new Dictionary<LayerSelect, Color>();
    public static readonly Dictionary<LevelSelectPanel, Color> LevelBaseColorCache = new Dictionary<LevelSelectPanel, Color>();

    public delegate string MakeSavePath(int lvl);
    public MakeSavePath CurrentSavePath = lvl => "" + lvl;
    public UnityAction SavePathPreAction = () => {};
    public bool isQuickAccessCollapsed = true;
    
    public static void Create() {
        if(!SceneHelper.IsSceneRankless) return;
        if (!Instance || FindObjectsOfType<CustomMainMenuManager>().Length == 0) {
            GameObject go = new GameObject("CustomMainMenuManager");
            CustomMainMenuManager manager = go.AddComponent<CustomMainMenuManager>();
            Instance = manager;
        }
    }

    private void OnEnable() {
        NemesisButtonsBehavior.SetEnabled(false);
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
        saves = canvas.transform.Find("OptionsMenu").Find("Save Slots").gameObject;
        gameController = GameObject.Find("GameController");
        JsonReader.ChapterNumber = 999;
        JsonReader.SavesNumber = 999;

        ResetCurrentPath();
        
        _ = StartRedoing();
    }

    private async Task StartRedoing() {
        await Task.Delay(Mathf.FloorToInt(Time.deltaTime * 1000f));
        
        if (canvas != null) {
            if (LayerPlugin.ModAngryLevelLoader.IsModActive) {
                GameObject search1 = await FindGameObject("Chapter Select");
                GameObject search2 = await FindGameObject("Chapters", true, search1.transform);
                GameObject search3 = await FindGameObject("CustomLevels(Clone)", true, search2.transform);
            }
            
            _ = TryRedoDifficulties();
            _ = TryRedoChapters();
            _ = TryRedoMainMenu();
            _ = RedoSaves();
            //RedoLayers();
        }
    }

    private void Update() {
    }

    private async Task TryRedoMainMenu() {
        if (!_updatedStrayMode && LayerPlugin.ModStrayMode.IsModActive && LayerPlugin.ModUltraStats.IsModActive) {
            StartCoroutine(RedoStrayMode());
            _updatedStrayMode = true;
        }

        if (!_updatedQuickAccess) {
            await RedoQuickAccess();
            _updatedQuickAccess = true;
        }
        return;
    }

    private IEnumerator RedoStrayMode() {
        Stopwatch sw = Stopwatch.StartNew();
        LayerPlugin.Log.Log($"Starting to move Straymode Button");
        
        Task<Transform> findTask = FindStraymodeButton();
        
        if(!findTask.IsCompleted) {
            yield return new WaitUntil(() => findTask.IsCompleted);
        }
        
        Transform result = findTask.Result;

        RectTransform rect = result.GetComponent<RectTransform>();
        float offset = 172.9219f;
        rect.offsetMin = new Vector2(rect.offsetMin.x, rect.offsetMin.y + offset);
        rect.offsetMax = new Vector2(rect.offsetMax.x, rect.offsetMax.y + offset);
        
        sw.Stop();
        LayerPlugin.Log.Log($"Moved Straymode Button after {sw.ElapsedMilliseconds} ms");
    }
    
    private async Task<Transform> FindStraymodeButton() {
        GameObject search;
        do {
            search = GameObject.Find("Straymode Site Links(Clone)");
            if (search == null) {
                await Task.Delay(5);
            }
        } while (search == null);

        Transform search2;
        do {
            search2 = search.transform.Find("STRAYMODE Collapsed");
            if (search2 == null) {
                await Task.Delay(5);
            }
        } while (search2 == null);

        return search2;
    }

    private async Task RedoQuickAccess() {
        if (LayerPlugin.ModTitleScreenQuickAccess.IsModActive) {
            LayerPlugin.Log.WriteLine($"Unable to load Quick Access buttons while the 'Title Screen Quick Access' mod is active.", ConsoleColor.DarkRed);
            return;
        }
        
        try {
            Stopwatch sw = Stopwatch.StartNew();

            mainMenu = await FindGameObject("Main Menu (1)");
            optionsMenu = await FindGameObject("OptionsMenu");

            Transform sidePanelParent = mainMenu.transform.Find("LeftSide");
            Transform copyButton = sidePanelParent.Find("Credits");

            quickAccessGrid = new GameObject("Quick Access", typeof(RectTransform), typeof(GridLayoutGroup), typeof(AudioSource));
            quickAccessGrid.SetActive(false);
            ObjectActivateInSequence sequence = quickAccessGrid.AddComponent<ObjectActivateInSequence>();
            sequence.objectsToActivate = Array.Empty<GameObject>();
            quickAccessGrid.SetActive(true);
            
            AudioSource s1 = quickAccessGrid.GetComponent<AudioSource>();
            AudioSource s2 = sidePanelParent.GetComponent<AudioSource>();
            
            s1.clip = s2.clip;
            s1.volume = s2.volume;
            s1.pitch = s2.pitch;
            
            sequence.delay = 0.05f;
            quickAccessGrid.transform.SetParent(sidePanelParent);

            RectTransform gridRect = quickAccessGrid.GetComponent<RectTransform>();

            gridRect.offsetMin = new Vector2(375, -400);
            gridRect.offsetMax = new Vector2(595, -170);

            GridLayoutGroup gridLayout = quickAccessGrid.GetComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(70, 70);
            gridLayout.spacing = new Vector2(5, 5);
            gridLayout.startAxis = GridLayoutGroup.Axis.Vertical;
            gridLayout.startCorner = GridLayoutGroup.Corner.UpperLeft;

            GameObject cybergrindButton = await AddQuickAccessButton(copyButton.gameObject, quickAccessGrid.transform, sequence, "The Cyber Grind", "menu_icon_cybergrind.png");
            cybergrindButton.GetComponent<Button>().onClick.AddListener(() => {
                SceneHelper.LoadScene("Endless");
            });
            
            GameObject pluginConfigButton = await AddQuickAccessButton(copyButton.gameObject, quickAccessGrid.transform, sequence, "Plugin Configurator", "menu_icon_pluginconfig.png");
            pluginConfigButton.GetComponent<Button>().onClick.AddListener(() => {
                mainMenu.SetActive(false);
                optionsMenu.SetActive(true);

                _ = QuickOpenPluginConfig();
            });
            
            GameObject sandboxButton = await AddQuickAccessButton(copyButton.gameObject, quickAccessGrid.transform, sequence, "Sandbox", "menu_icon_sandbox.png");
            sandboxButton.GetComponent<Button>().onClick.AddListener(() => {
                SceneHelper.LoadScene("uk_construct");
            });

            if (LayerPlugin.ModAngryLevelLoader.IsModActive) {
                GameObject customLevelsButton = await AddQuickAccessButton(copyButton.gameObject, quickAccessGrid.transform, sequence, "Angry Level Loader", "menu_icon_angrylevelloader.png");            
                customLevelsButton.GetComponent<Button>().onClick.AddListener(() => {
                    mainMenu.SetActive(false);
                    optionsMenu.SetActive(true);

                    _ = QuickOpenPluginConfig("angry");
                });
            }

            if (LayerPlugin.ModConfiggy.IsModActive) {
                GameObject customLevelsButton = await AddQuickAccessButton(copyButton.gameObject, quickAccessGrid.transform, sequence, "Configgy", "menu_icon_configgy.png");            
                customLevelsButton.GetComponent<Button>().onClick.AddListener(() => {
                    mainMenu.SetActive(false);
                    optionsMenu.SetActive(true);

                    _ = QuickOpenConfiggy();
                });
            }

            if (LayerPlugin.ModUltraRogue.IsModActive) {
                GameObject rogueButton = await AddQuickAccessButton(copyButton.gameObject, quickAccessGrid.transform, sequence, "ULTRAROGUE", "menu_icon_ultrarogue.png");
               
                rogueButton.GetComponent<Button>().onClick.AddListener(() => {
                    mainMenu.SetActive(false);
                    chapterSelection.SetActive(true);

                    _ = QuickOpenChapter("RogueMode(Clone)");
                });
            }

            if (LayerPlugin.ModUltraSkins.IsModActive) {
                GameObject skinsOldButton = await FindGameObject("ultraskinsmenubutton(Clone)", false);
                
                GameObject skinsButton = await AddQuickAccessButton(copyButton.gameObject, quickAccessGrid.transform, sequence, "ULTRASKINS-GC", "menu_icon_ultraskins.png");

                skinsButton.GetComponent<Button>().onClick = skinsOldButton.GetComponentInChildren<Button>().onClick;

                Destroy(skinsOldButton);
            }

            quickAccessGrid.transform.localScale = Vector3.one;
            
            quickAccessGrid.SetActive(false);
            
            await MakeCollapseButton(copyButton.gameObject, sidePanelParent);
            
            sw.Stop();
            LayerPlugin.Log.Log($"Made main menu Quick Access in {sw.ElapsedMilliseconds} ms");
        }
        catch (Exception e) {
            LayerPlugin.Log.Error($"Failed to make main menu Quick Access: {e.Message}");
        }
    }

    private async Task QuickOpenPluginConfig(string subConfig = "") {
        GameObject rail = await FindGameObject("Navigation Rail", true, optionsMenu.transform);
        GameObject configButton = await FindGameObject("PluginConfiguratorButton(Clone)", true, rail.transform);
        
        await Task.Delay(5);
        
        configButton.GetComponent<Button>().onClick.Invoke();

        if (subConfig != "") {
            await Task.Delay(5);

            Transform pages = optionsMenu.transform.Find("Pages");

            Transform page = pages;
            for (int i = 0; i < pages.childCount; i++) {
                Transform p = pages.GetChild(i);
                if (p.gameObject.activeSelf) {
                    page = p;
                    break;
                }
            }

            Transform list = page.Find("Scroll Rect").Find("Contents");
            for (int i = 0; i < list.childCount; i++) {
                GameObject go = list.GetChild(i).gameObject;
                if (go.activeSelf) {
                    if (go.GetComponentInChildren<TextMeshProUGUI>().text.ToLower().Contains(subConfig.ToLower())) {
                        go.transform.Find("Select").GetComponent<Button>().onClick.Invoke();
                        break;
                    }
                }
            }
        }
    }

    private async Task QuickOpenConfiggy() {
        GameObject rail = await FindGameObject("Navigation Rail", true, optionsMenu.transform);
        GameObject configButton = await FindGameObject("General(Clone)", true, rail.transform);
        
        await Task.Delay(20);
        
        configButton.GetComponent<Button>().onClick.Invoke();
    }

    private async Task QuickOpenChapter(string subConfig) {
        GameObject chapterButton = await FindGameObject(subConfig, true, chapters.transform);
        
        await Task.Delay(5);
        
        chapterButton.GetComponent<Button>().onClick.Invoke();
    }

    private Task MakeCollapseButton(GameObject toClone, Transform parent) {
        GameObject collapseButton = Instantiate(toClone, parent);
        collapseButton.SetActive(true);
        
        collapseButton.name = "Collapse Quick Access";
        RectTransform collapseRect = collapseButton.GetOrAddComponent<RectTransform>();
        collapseRect.offsetMin = new Vector2(375, -205);
        collapseRect.offsetMax = new Vector2(410, -170);
        collapseRect.anchorMin = new Vector2(0.5f, 0.5f);
        collapseRect.anchorMax = new Vector2(0.5f, 0.5f);
        
        TextMeshProUGUI t = collapseButton.GetComponentInChildren<TextMeshProUGUI>();
        RectTransform textRect = t.GetOrAddComponent<RectTransform>();
        t.text = ">";
        t.enableWordWrapping = false;
        t.enableAutoSizing = true;
        
        textRect.anchorMin = new Vector2(0.2f, 0.25f);
        textRect.anchorMax = new Vector2(0.8f, 0.75f);
            
        collapseButton.GetComponent<Button>().onClick = new Button.ButtonClickedEvent();
        collapseButton.GetComponent<Button>().onClick.AddListener(() => {
            SetQuickAccessCollapsed(!isQuickAccessCollapsed, collapseButton);
        });


        if (isQuickAccessCollapsed && LayerPlugin.Instance.StartUncollapsed.value) {
            SetQuickAccessCollapsed(false, collapseButton);
        }
            
        ObjectActivateInSequence mainSequence = parent.GetComponent<ObjectActivateInSequence>();

        GameObject[] toActivate = mainSequence.objectsToActivate;
        Array.Resize(ref toActivate, toActivate.Length + 1);
        toActivate[^1] = collapseButton;
        mainSequence.objectsToActivate = toActivate;
        
        collapseButton.SetActive(false);
        
        return Task.CompletedTask;
    }

    private void SetQuickAccessCollapsed(bool isCollapsed, GameObject collapseButton) {
        isQuickAccessCollapsed = isCollapsed;
        
        quickAccessGrid.SetActive(!isCollapsed);
            
        GridLayoutGroup group = quickAccessGrid.GetComponent<GridLayoutGroup>();
        float farOffset = (group.cellSize.x + group.spacing.x);
        float offset = farOffset * (Mathf.FloorToInt((quickAccessGrid.transform.childCount - 1) / 3f) + 1);
            
        collapseButton.transform.localPosition += new Vector3(isCollapsed ? -offset : offset, 0, 0);
            
        collapseButton.GetComponentInChildren<TextMeshProUGUI>().text = isCollapsed ? ">" : "<";

        LayerPlugin.Instance.StartUncollapsed.value = !isCollapsed;
    }

    private Task<GameObject> AddQuickAccessButton(GameObject toClone, Transform grid, ObjectActivateInSequence sequence, string text = "Custom", string image = "") {
        try {
            GameObject button = Instantiate(toClone, grid);
            button.SetActive(true);

            button.name = text;

            TextMeshProUGUI t = button.GetComponentInChildren<TextMeshProUGUI>();

            if (image != "") {
                string pluginDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string iconPath = Path.Combine(pluginDir, image);

                if (!File.Exists(iconPath)) {
                    LayerPlugin.Log.Error($"{image} does not exist");
                }

                Destroy(t.gameObject);
                GameObject icon = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                icon.transform.SetParent(button.transform);
                icon.transform.localScale = new Vector3(0.5f, 0.5f, 1);

                Image imageComp = icon.GetComponent<Image>();
                imageComp.raycastTarget = false;

                if (!string.IsNullOrEmpty(iconPath)) {
//
                    byte[] bytes = File.ReadAllBytes(iconPath);
//
                    if (bytes.Length != 0) {
//
                        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                        texture.LoadImage(bytes);
//
                        Sprite sprite = Sprite.Create(
                            texture,
                            new Rect(0, 0, texture.width, texture.height),
                            new Vector2(0.5f, 0.5f)
                        );

                        imageComp.sprite = sprite;
                    }
                }

                RectTransform iconRect = icon.GetOrAddComponent<RectTransform>();
                iconRect.anchorMin = new Vector2(0.2f, 0.2f);
                iconRect.anchorMax = new Vector2(0.8f, 0.8f);
                iconRect.offsetMin = new Vector2(-35f, -35f);
                iconRect.offsetMax = new Vector2(35f, 35f);
            }
            else {
                RectTransform textRect = t.GetOrAddComponent<RectTransform>();
                t.text = text;
                t.enableWordWrapping = false;
                t.enableAutoSizing = true;

                textRect.anchorMin = new Vector2(0.2f, 0.25f);
                textRect.anchorMax = new Vector2(0.8f, 0.75f);
            }


            LayoutElement layout = button.GetOrAddComponent<LayoutElement>();
            RectTransform rectTransform = button.GetOrAddComponent<RectTransform>();

            rectTransform.anchorMin = new Vector2(0f, 0f);
            rectTransform.anchorMax = new Vector2(1f, 1f);

            layout.preferredWidth = 70f;
            layout.preferredHeight = 70f;

            GameObject[] toActivate = sequence.objectsToActivate;
            Array.Resize(ref toActivate, toActivate.Length + 1);
            toActivate[^1] = button;
            sequence.objectsToActivate = toActivate;

            TooltipHandler.Instance.SetTooltip(ref button, text);
            button.GetComponent<Button>().onClick = new Button.ButtonClickedEvent();
            button.SetActive(false);

            return Task.FromResult(button);

        }
        catch (Exception e) {
            LayerPlugin.Log.Error(e.Message);
            return Task.FromCanceled<GameObject>(default);
        }
    }
    
    private async Task<GameObject> FindGameObject(string objectName, bool isUI = true, Transform parent = null) {
        try {

            Transform search;
            do {
                if (!parent) parent = canvas.transform;
                LayerPlugin.Log.LogDebug($"Looking for {objectName} under {parent.name}");
                search = isUI ? parent.Find(objectName) : GameObject.Find(objectName).transform;
                if (search == null) {
                    await Task.Delay(5);
                }
            } while (search == null);

            LayerPlugin.Log.LogDebug($"FOUND {objectName}");
            return search.gameObject;
        }
        catch (Exception e) {
            LayerPlugin.Log.Error(e.Message);
            throw;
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
                                    EventSystem.current.SetSelectedGameObject(null);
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
                                    LayerPlugin.Log.LogDebug(l.levelAmount + " levels in layer " + l.layerNumber);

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
                    LayerPlugin.Log.Log($"Loaded Layers in {sw.ElapsedMilliseconds} ms");
                }
            }
        }
    }

    private async Task TryRedoChapters() {
        await Task.Delay(100);
        if (!_updatedChapters) {
            Transform search = canvas.transform.Find("Chapter Select");
            if (search == null) return;
            chapterSelection = search.gameObject;
            if (chapterSelection) {
                _updatedChapters = true;
                await RedoChapters();
                chapterSelection.AddComponent<ChapterSelectSorter>();
            }
        }
        
        await Task.Delay(100);
        _ = SortChaptersOnOpen();
    }

    public async Task SortChaptersOnOpen() {
        if (chapterSelection) {
            if (chapters) {
                Button[] allChapters = chapters.GetComponentsInChildren<Button>(true);
                List<Button> allButtons = new List<Button>(allChapters);
                if (JsonReader.ChapterNumber != allButtons.Count && allButtons.Count != 0) {
                    StartCoroutine(SortChaptersCoroutine(allButtons));
                }
            }
        }
    }

    private IEnumerator SortChaptersCoroutine(List<Button> allButtons) {
        LayerPlugin.Log.LogDebug($"{JsonReader.ChapterNumber} != {allButtons.Count}");

        Task t1 = JsonReader.SortAllChapters(allButtons);
        if(!t1.IsCompleted) {
            yield return new WaitUntil(() => t1.IsCompleted);
        }
        
        Task t2 = SortChapters(chapters);
        if(!t2.IsCompleted) {
            yield return new WaitUntil(() => t2.IsCompleted);
        }
    }

    private async Task RedoChapters() {
        Stopwatch sw = Stopwatch.StartNew();
        try {
            chapters = chapterSelection.transform.Find("Chapters").gameObject;

            Button[] allChapters = chapters.GetComponentsInChildren<Button>(true);
            List<Button> allButtons = new List<Button>(allChapters);

            if (allButtons.Count == 0) return;

            GameObject primary = chapters.transform.Find("Primary").gameObject;
            GameObject secondary = chapters.transform.Find("Secondary").gameObject;
            GameObject chapterButtonOriginal = await FindGameObject("Sandbox", true, chapters.transform);

            Destroy(secondary);
            
            JsonReader.CustomChapterCategories.Clear();
            JsonReader.CustomChapterCategoryEnables.Clear();

            if (LayerPlugin.ModBillionNemesis.IsModActive) {
                LayerPlugin.Log.LogDebug("BILLION NEMESIS");
                GameObject DifficultyTitle = chapterSelection.transform.Find("Title (2)").gameObject;

                String text = DifficultyTitle.GetComponent<TextMeshProUGUI>().text;
                text = text.Replace("\n<color=#ff00af>(NEMESIS)</color>", "");
                DifficultyTitle.GetComponent<TextMeshProUGUI>().text = text;

                Type changedInfoType = AccessTools.TypeByName("BillionNemesis.ChangedInfo");

                if (changedInfoType != null) {
                    FieldInfo field = AccessTools.Field(changedInfoType, "ChangedLayers");
                    object value = field?.GetValue(null);

                    const string categoryName = "<color=#ff00af>BILLION NEMESIS</color>";

                    JsonReader.CustomChapterCategoryEnables[categoryName] = NemesisButtonsBehavior.EnableChecks;
                    
                    if (value is IEnumerable<string> changedLayers) {

                        List<Button> subChapterList = new List<Button>();

                        if (changedLayers.ToArray().Length > 0) {
                            Transform originalButton = chapters.transform.Find("Prelude");
                            
                            GameObject nemesisButton = CreateCustomChapterButton("PRELUDE <color=#ff00af>(NEMESIS)</color>",
                                () => {
                                    NemesisButtonsBehavior.SetEnabled(true);
                                    originalButton.GetComponent<Button>().onClick.Invoke();
                                },
                                originalButton.GetComponent<ChapterSelectButton>().layersInChapter, "Nemesis Prelude");
                            JsonReader.AddCustomChapterCategory(categoryName, nemesisButton);
                        }

                        if (changedLayers.ToArray().Length > 1) {
                            Transform originalButton = chapters.transform.Find("Act I");

                            GameObject nemesisButton = CreateCustomChapterButton("ACT I <color=#ff00af>(NEMESIS)</color>",
                                () => {
                                    NemesisButtonsBehavior.SetEnabled(true);
                                    originalButton.GetComponent<Button>().onClick.Invoke();
                                },
                                originalButton.GetComponent<ChapterSelectButton>().layersInChapter, "Nemesis Act I");
                            JsonReader.AddCustomChapterCategory(categoryName, nemesisButton);
                        }

                        if (changedLayers.ToArray().Length > 4) {
                            Transform originalButton = chapters.transform.Find("Act II");

                            GameObject nemesisButton = CreateCustomChapterButton("ACT II <color=#ff00af>(NEMESIS)</color>",
                                () => {
                                    NemesisButtonsBehavior.SetEnabled(true);
                                    originalButton.GetComponent<Button>().onClick.Invoke();
                                },
                                originalButton.GetComponent<ChapterSelectButton>().layersInChapter, "Nemesis Act II");
                            JsonReader.AddCustomChapterCategory(categoryName, nemesisButton);
                        }

                        if (changedLayers.ToArray().Length > 7) {
                            Transform originalButton = chapters.transform.Find("Act III");

                            GameObject nemesisButton = CreateCustomChapterButton("ACT III <color=#ff00af>(NEMESIS)</color>",
                                () => {
                                    NemesisButtonsBehavior.SetEnabled(true);
                                    originalButton.GetComponent<Button>().onClick.Invoke();
                                },
                                originalButton.GetComponent<ChapterSelectButton>().layersInChapter, "Nemesis Act III");
                            JsonReader.AddCustomChapterCategory(categoryName, nemesisButton);
                        }

                    }
                }
            }
            

            if (JsonReader.HasCustomChapters) {
                LayerPlugin.Log.LogDebug("LOAD CUSTOM CHAPTERS");
                chapterSelection2 = Instantiate(chapterSelection, chapterSelection.transform.parent);
                chapterSelection2.GetComponent<MenuEsc>().previousPage = chapterSelection;
                chapterSelection2.AddComponent<CustomChapterSelectMenu>();

                chapters2 = chapterSelection2.transform.Find("Chapters").gameObject;

                for (int i = 0; i < chapters2.transform.childCount; i++) {
                    Destroy(chapters2.transform.GetChild(i).gameObject);
                }
                
                GameObject customChapterButton = Instantiate(chapterButtonOriginal, chapterSelection.transform);
                customChapterButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "CUSTOM CHAPTERS";

                Button buttonComp = customChapterButton.GetComponent<Button>();
                buttonComp.onClick = new Button.ButtonClickedEvent();

                buttonComp.onClick.AddListener(() => {
                    chapterSelection.SetActive(false);
                    chapterSelection2.SetActive(true);
                });
                allButtons.Add(buttonComp);
                
                GameObject customChapterBackButton = Instantiate(chapterButtonOriginal, chapters2.transform);
                customChapterBackButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "BACK";

                Button backButtonComp = customChapterBackButton.GetComponent<Button>();
                backButtonComp.onClick = new Button.ButtonClickedEvent();

                backButtonComp.onClick.AddListener(() => {
                    chapterSelection.SetActive(true);
                    chapterSelection2.SetActive(false);
                });
            }

            //LayerPlugin.Log.Log(allButtons.Count);
            LayerPlugin.Log.LogDebug("LOAD ALL CHAPTERS");
            await JsonReader.LoadAllChapters(allButtons);

            LayerPlugin.Log.LogDebug($"CREATE TITLES [{JsonReader.ChapterCategoriesWithButtons.Keys.Count}]");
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

            if (JsonReader.HasCustomChapters) {
                _ = SortCustomChapters(chapters2, primary);
            }

            _ = SortChapters(chapters);

            //ScrollRect rect = CreateChapterScrollView(chapters.GetComponent<RectTransform>(), chapterSelection.transform);
        }
        catch (Exception e) {
            LayerPlugin.Log.Error(e.Message);
            LayerPlugin.Log.Error(e.StackTrace);
        }

        sw.Stop();
        LayerPlugin.Log.Log($"Loaded Chapters in {sw.ElapsedMilliseconds} ms");
    }
    
    private GameObject CreateCustomChapterButton(string text, UnityAction onClick, LayerSelect[] layers = null!, string buttonName = "") {
        
        string trueButtonName = buttonName == "" ? text.ToLower() : buttonName;
        LayerPlugin.Log.LogDebug($"MAKING BUTTON {trueButtonName} ({buttonName})");
        GameObject originalButton = chapters.transform.Find("Prelude").gameObject;
        
        GameObject newButton = Instantiate(originalButton);
        newButton.name = trueButtonName;
        Button buttonComp = newButton.GetComponent<Button>();

        newButton.GetComponent<MenuActSelect>().enabled = false;
        
        LayerPlugin.Log.LogDebug($"MAKING ON CLICK");
        buttonComp.onClick = new Button.ButtonClickedEvent();
        buttonComp.onClick.AddListener(onClick);
        buttonComp.onClick.AddListener(() => {
            if (chapterSelection2) {
                chapterSelection2.SetActive(false);
            }

            FieldInfo esc = AccessTools.Field(typeof(MenuEsc), "current");
            object value = esc.GetValue(null);
            ((MenuEsc)value).previousPage = chapterSelection2;

            ChapterSelectButton comp = buttonComp.GetComponent<ChapterSelectButton>();
            if (comp) comp.CheckScore();
        });

        LayerPlugin.Log.LogDebug($"SETTING LAYERS");
        if (layers != null && layers.Length > 0) {
            ChapterSelectButton chapterSelectButton = newButton.GetComponent<ChapterSelectButton>();
            chapterSelectButton.layersInChapter = layers;
        }
        
        LayerPlugin.Log.LogDebug($"SETTING TEXT");
        newButton.SetActive(true);
        newButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = text;
        newButton.SetActive(false);
        
        return newButton;
    }
    
    private void CreateChaptersScrollView(GameObject scrollView, GameObject parent) {
        ScrollRect rect = DefineScrollingArea("Chapters", scrollView.GetComponent<RectTransform>(),
            parent.transform, new ScrollViewParameters() {

                scrollSensitivity = 5,
                elasticity = 0.1f,
                preferredElementHeight = 54,

                viewportAnchorMax = new Vector2(1, 1),
                viewportAnchorMin = new Vector2(0, 0),
                viewportOffsetMin = new Vector2(0, 0),
                viewportOffsetMax = new Vector2(0, 0),

                contentAnchorMax = new Vector2(1, 1),
                contentAnchorMin = new Vector2(0, 0),
                contentOffsetMin = new Vector2(0, 0),
                contentOffsetMax = new Vector2(0, 0),
                contentPivot = new Vector2(0.5f, 1),

                anchorMax = new Vector2(1, 1),
                anchorMin = new Vector2(0, 0),
                pivot = new Vector2(0.5f, 0.5f),
                offsetMin = new Vector2(0, 50),
                offsetMax = new Vector2(0, -140),

                scrollbarPivot = new Vector2(0, 0.5f),
                scrollbarAnchorMax = new Vector2(0.5f, 1),
                scrollbarAnchorMin = new Vector2(0.5f, 0),
                scrollbarOffsetMax = new Vector2(240, 0),
                scrollbarOffsetMin = new Vector2(220, 0),
            });

        rect.normalizedPosition = new Vector2(0, 1);
    }

    private async Task SortChapters(GameObject parent) {
        Dictionary<string, Transform> titles = new();
        List<Transform> buttons = new();
        
        for (int i = 0; i < parent.transform.childCount; i++) {
            Transform t = parent.transform.GetChild(i);
            if (t.GetComponent<Button>()) {
                buttons.Add(t);
                
                t.GetComponent<Button>().onClick.AddListener(() => {
                    FieldInfo esc = AccessTools.Field(typeof(MenuEsc), "current");
                    object value = esc.GetValue(null);
                    if (value != null) {
                        ((MenuEsc)value).previousPage = chapterSelection;
                    }
                });
            }
            else {
                string s = t.GetChild(0).GetComponent<TextMeshProUGUI>().text;
                titles[s] = t;
            }
        }

        if (buttons.Count == 0) return;
        LayerPlugin.Log.LogDebug($"DETACH FROM [{parent.name} ({parent.transform.parent.name})]");
        parent.transform.DetachChildren();
        
        for (int i = 0; i < JsonReader.ChapterCategoriesWithButtons.Keys.Count; i++) {
            string category = JsonReader.ChapterCategoriesWithButtons.Keys.ToArray()[i];
            
            if(!titles.ContainsKey(category)) continue;
            titles[category].SetParent(parent.transform);
            LayerPlugin.Log.LogDebug($"[{category}]");
                    
            //LayerPlugin.Log.Log(category);
            foreach (Button b in JsonReader.ChapterCategoriesWithButtons[category]) {
                b.transform.SetParent(parent.transform);
                LayerPlugin.Log.LogDebug($"[{b.name}] attached to [{parent.name}]");

                b.onClick.AddListener(() => {
                    EventSystem.current.SetSelectedGameObject(null);
                });
                //LayerPlugin.Log.Log(category + ": " + b.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text);
            }
        }
                
        List<GameObject> toActivate = new List<GameObject>();
        for (int i = 0; i < parent.transform.childCount; i++) {
            toActivate.Add(parent.transform.GetChild(i).gameObject);
        }

        parent.GetComponent<ObjectActivateInSequence>().objectsToActivate = toActivate.ToArray();

        if (!_madeChaptersScrollView && chapters && chapterSelection) {
            CreateChaptersScrollView(chapters, chapterSelection);
            _madeChaptersScrollView = true;
        }
    }

    private Task SortCustomChapters(GameObject parent, GameObject titleBase) {
        try {
            if (JsonReader.HasCustomChapters) {
                
                LayerPlugin.Log.LogDebug($"SORTING CUSTOM CHAPTERS");
                foreach (string s in JsonReader.CustomChapterCategories.Keys) {
                    GameObject title = Instantiate(titleBase, parent.transform);
                    title.transform.localScale = Vector3.one;
                    title.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = s;

                    CustomChapterTitle chapterTitle = title.AddComponent<CustomChapterTitle>();

                    if (JsonReader.CustomChapterCategoryEnables.Keys.Contains(s)) {
                        chapterTitle.OnEnableEvent = JsonReader.CustomChapterCategoryEnables[s];
                    }
                    
                    foreach (GameObject b in JsonReader.CustomChapterCategories[s]) {
                        LayerPlugin.Log.LogDebug($"SORTED {b.name} into {s}");
                        b.transform.SetParent(parent.transform);
                        CustomChapterButton button = b.AddComponent<CustomChapterButton>();
                        button.chapterTitle = chapterTitle;
                    }
                }
            
                List<GameObject> toActivate = new List<GameObject>();
                for (int i = 0; i < parent.transform.childCount; i++) {
                    toActivate.Add(parent.transform.GetChild(i).gameObject);
                }
                parent.GetComponent<ObjectActivateInSequence>().objectsToActivate = toActivate.ToArray();
            }
            
            Destroy(titleBase);

            if (chapters2 && chapterSelection2) {
                CreateChaptersScrollView(chapters2, chapterSelection2);
            }
            
            return Task.CompletedTask;
        }
        catch (Exception e) {
            LayerPlugin.Log.Error(e.Message);
            LayerPlugin.Log.Error(e.StackTrace);
            throw;
        }
    }

    private async Task RedoSaves() {
        await JsonReader.LoadAllSaves();
        saves.AddComponent<SavesEnabledEditor>();
    }

    private async Task TryRedoDifficulties() {
        Transform search = canvas.transform.Find("Difficulty Select (1)");
        if (search == null) return;
        difficultySelection = search.gameObject;
        if (difficultySelection) {
            _updatedDifficulties = true;
            await RedoDifficulties();
        }
        
        if (difficultySelection && _difficultyRect) {
            if (_openedDifficulties != difficultySelection.activeSelf) {
                _openedDifficulties = difficultySelection.activeSelf;
                _difficultyRect.normalizedPosition = new Vector2(0, 1);
            }
        }
    }

    private async Task RedoDifficulties() {
        Stopwatch sw = Stopwatch.StartNew();
        GameObject interactables = difficultySelection.transform.Find("Interactables").gameObject;

        ObjectActivateInSequence seq = interactables.GetComponent<ObjectActivateInSequence>();

        DifficultySelectButton[] allDifficulties =
            (DifficultySelectButton[])FindObjectsOfType(typeof(DifficultySelectButton), true);

        await JsonReader.LoadAllDifficulties(allDifficulties);

        HashSet<GameObject> objectsToActivate = new();
        GameObject title = interactables.transform.Find("Title").gameObject;
        GameObject tip = interactables.transform.Find("Assist Tip").gameObject;
        objectsToActivate.Add(title);

        //_difficultyRect = CreateDifficultyScrollView(interactables.transform);
        _difficultyRect = DefineScrollingArea("Difficulty", interactables.transform, new ScrollViewParameters() {
            scrollSensitivity = 5,
            elasticity = 0.1f,

            viewportAnchorMax = new Vector2(1, 1),
            viewportAnchorMin = new Vector2(0, 0),
            viewportOffsetMin = new Vector2(0, 0),
            viewportOffsetMax = new Vector2(0, 0),

            contentAnchorMax = new Vector2(1, 1),
            contentAnchorMin = new Vector2(0, 0),
            contentOffsetMin = new Vector2(24.85f, 0),
            contentOffsetMax = new Vector2(0, 0),
            contentPivot = new Vector2(0.5f, 1),

            anchorMax = new Vector2(0, 1),
            anchorMin = new Vector2(0, 0),
            pivot = new Vector2(0, 0.5f),
            offsetMin = new Vector2(0, 50),
            offsetMax = new Vector2(842, -100),

            scrollbarOffsetMin = new Vector2(-420, 0),
            scrollbarOffsetMax = new Vector2(-400, 0),

            spacing = 50
        });

        DifficultyMenuCategoryObject difObj = new DifficultyMenuCategoryObject(interactables);

        
        for (int i = 0; i < JsonReader.DifficultyCategoriesWithButtons.Keys.Count; i++) {
            string category = JsonReader.DifficultyCategoriesWithButtons.Keys.ToArray()[i];

            GameObject t = difObj.CreateNew(ref objectsToActivate, category,
                JsonReader.DifficultyCategoriesWithButtons[category]);
            t.transform.SetParent(_difficultyRect.content);
            t.transform.localScale = new Vector3(1, 1, 1);
            //t.GetComponent<LayoutElement>().preferredHeight = 90 + (JsonReader.DifficultyCategoriesWithButtons[category].Count * 55);

            t.GetComponent<RectTransform>().offsetMax += new Vector2(0, 100);
            //t.transform.localPosition = new Vector3(-615.15f, 200 - 200 * i, 0);
        }

        difObj.Destroy();

        
        LayerPlugin.Log.Log(allDifficulties.Length + " DIFFICULTIES FOUND!");
        //if (allDifficulties.Length <= 6) {
        //    _difficultyRect.verticalScrollbar.gameObject.SetActive(false);
        //    _difficultyRect.scrollSensitivity = 0;
        //    _difficultyRect.vertical = false;
        //    _difficultyRect.verticalScrollbar = null;
        //}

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

        if (LayerPlugin.Instance.IgnoreUnreleasedLevels.value) {
            foreach (DifficultySelectButton e in FindObjectsByType<DifficultySelectButton>(FindObjectsInactive.Include,
                         FindObjectsSortMode.InstanceID)) {
                _ = e.GetOrAddComponent<DifficultySelectScoreButton>().GetCache();
            }
        }

        sw.Stop();
        LayerPlugin.Log.Log($"Loaded Difficulties in {sw.ElapsedMilliseconds} ms");

        //GameObject text = interactables.transform.Find("Title").gameObject;
        //
        //GameObject pageText = Instantiate(text, interactables.transform);
        //pageText.name = "PageText";
        //pageText.transform.SetParent(interactables.transform);
        //pageText.transform.localPosition = new Vector3(-620, -277.5f, 0);
        //TMP_Text pageTextComponent = pageText.GetComponent<TMP_Text>();
        //pageTextComponent.fontSize = 24;
    }

    public void ResetCurrentPath() {
        CurrentSavePath = VanillaPath;
        SavePathPreAction = () => { };
    }
    public string VanillaPath(int lvl) {
        return Path.Combine(GameProgressSaver.SavePath, $"lvl{lvl}progress.bepis");
    }

    public static ScrollRect DefineScrollingArea(string name, Transform parent, ScrollViewParameters parameters) {
        ScrollRect scrollRect = CreateScrollView(name, parent);
        return CreateScrollingArea(scrollRect, parameters);
    }
    public static ScrollRect DefineScrollingArea(string name, RectTransform content, Transform parent, ScrollViewParameters parameters) {
        ScrollRect scrollRect = CreateScrollView(name, parent);
        scrollRect.content = content;
        
        scrollRect.content.transform.SetParent(scrollRect.viewport.transform, false);
        ContentSizeFitter fitter = scrollRect.content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        
        return CreateScrollingArea(scrollRect, parameters);
    }

    private static ScrollRect CreateScrollingArea(ScrollRect scrollRect, ScrollViewParameters parameters) {

        if (parameters.preferredElementHeight != 0) {
            for (int i = 0; i < scrollRect.content.childCount; i++) {
                GameObject go = scrollRect.content.transform.GetChild(i).gameObject;
                LayoutElement e = go.AddComponent<LayoutElement>();
                e.preferredHeight = parameters.preferredElementHeight;
            }
        }
        
        scrollRect.scrollSensitivity = parameters.scrollSensitivity;
        scrollRect.elasticity = parameters.elasticity;
        
        scrollRect.viewport.anchorMin = parameters.viewportAnchorMin;
        scrollRect.viewport.anchorMax = parameters.viewportAnchorMax;
        scrollRect.viewport.offsetMin = parameters.viewportOffsetMin;
        scrollRect.viewport.offsetMax = parameters.viewportOffsetMax;
        
        scrollRect.content.anchorMin = parameters.contentAnchorMin;
        scrollRect.content.anchorMax = parameters.contentAnchorMax;
        scrollRect.content.offsetMin = parameters.contentOffsetMin;
        scrollRect.content.offsetMax = parameters.contentOffsetMax;
        scrollRect.content.pivot = parameters.contentPivot;
        
        RectTransform scrollRectTransform = scrollRect.GetComponent<RectTransform>();
        scrollRectTransform.anchorMax = parameters.anchorMax;
        scrollRectTransform.anchorMin = parameters.anchorMin;
        scrollRectTransform.pivot = parameters.pivot;
        scrollRectTransform.offsetMin = parameters.offsetMin;
        scrollRectTransform.offsetMax = parameters.offsetMax;
        //scrollRectTransform.sizeDelta = new Vector2(842, -150);

        RectTransform scrollbarRect = scrollRect.verticalScrollbar.GetComponent<RectTransform>();
        
        if(parameters.scrollbarAnchorMin != Vector2.zero || parameters.scrollbarAnchorMax != Vector2.zero) {
            scrollbarRect.anchorMin = parameters.scrollbarAnchorMin;
            scrollbarRect.anchorMax = parameters.scrollbarAnchorMax;
        }

        if (parameters.scrollbarPivot != Vector2.zero) {
            scrollbarRect.pivot = parameters.scrollbarPivot;
        }
        
        scrollbarRect.offsetMin = parameters.scrollbarOffsetMin;
        scrollbarRect.offsetMax = parameters.scrollbarOffsetMax;

        VerticalLayoutGroup layout = scrollRect.content.GetComponent<VerticalLayoutGroup>();
        if (parameters.spacing >= 0) {
            layout.spacing = parameters.spacing;
        }
        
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
        layout.childAlignment = TextAnchor.UpperLeft;

        ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Scrollbar? instance = FindObjectsOfType(typeof(Scrollbar), true).Where(e => e.name == "Scrollbar (1)").FirstOrDefault() as Scrollbar;
        if (!instance.gameObject) {
            LayerPlugin.Log.Error("NO SCROLLBAR FOUND");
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
        scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.elasticity = 0;

        return scrollRect;
    }
}