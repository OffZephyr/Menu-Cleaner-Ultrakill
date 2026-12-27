using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using Newtonsoft.Json;
using TMPro;
using UltrakillLayerConfigurator.Data.Layers;
using UltrakillLayerConfigurator.Scripts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UltrakillLayerConfigurator.Data;

public static class JsonReader {
    public const string DifficultyTag = "difficulties";
    public const string ChapterTag = "chapters";
    public const string LayerTag = "layers";
    public const string SavesTag = "saveslots";
    public const string ColorsTag = "colors";

    private static Dictionary<string, List<string>> SavesCategories = new Dictionary<string, List<string>>();
    private static Dictionary<string, List<string>> ChapterCategories = new Dictionary<string, List<string>>();
    private static Dictionary<string, List<string>> DifficultyCategories = new Dictionary<string, List<string>>();
    public static Dictionary<string, List<SlotRowPanel>> SavesCategoriesWithButtons = new Dictionary<string, List<SlotRowPanel>>();
    public static Dictionary<string, List<Button>> ChapterCategoriesWithButtons = new Dictionary<string, List<Button>>();
    public static Dictionary<string, List<GameObject>> CustomChapterCategories = new Dictionary<string, List<GameObject>>();
    public static Dictionary<string, List<DifficultySelectButton>> DifficultyCategoriesWithButtons = new Dictionary<string, List<DifficultySelectButton>>();
    public static Dictionary<string, UnityAction<bool>> CustomChapterCategoryEnables = new Dictionary<string, UnityAction<bool>>();
    public static Dictionary<string, ChapterEntry> ChapterDefinitions = new Dictionary<string, ChapterEntry>();
    
    private static Dictionary<string, Color> DifficultyColors = new Dictionary<string, Color>();
    private static Dictionary<string, Color> ChapterColors = new Dictionary<string, Color>();
    private static Dictionary<string, Color> LayerColors = new Dictionary<string, Color>();
    private static Dictionary<string, Color> LevelColors = new Dictionary<string, Color>();
    public static Color DefaultPRankColor = new(1.0f, 0.686f, 0.0f, 1.0f);
    public static Color DefaultNormalColor = Color.white;
    public static Color DefaultLayerBackColor = new(0.0f, 0.0f, 0.0f, 0.35f);

    public static bool HasCustomChapters => CustomChapterCategories.Count > 0;
    
    public static int ChapterNumber = 999;
    public static int SavesNumber = 999;
    public static Dictionary<string, List<string>> FirstPaths = new();
    public static Dictionary<string, List<string>> RegisteredPaths = new();

    public static async Task LoadAllChapters(List<Button> buttons) {

        await ClearChapterCheck();

        if (ChapterCategories.Count == 0) {

            if (FirstPaths.ContainsKey(ChapterTag)) {
                foreach (string path in FirstPaths[ChapterTag]) {
                    ChapterCategories = await Load(path, ChapterCategories);
                }
            }

            if (RegisteredPaths.ContainsKey(ChapterTag)) {
                foreach (string path in RegisteredPaths[ChapterTag]) {
                    ChapterCategories = await Load(path, ChapterCategories);
                }
            }
        }

        int totalChapters = 0;
        foreach (var category in ChapterCategories) {
            totalChapters += category.Value.Count;
        }
        LayerPlugin.Log.LogDebug($"{ChapterCategories.Keys.Count} CATEGORIES and {totalChapters} CHAPTERS FOUND IN JSONS!");
        await SortAllChapters(buttons);
    }
    
    public static async Task SortAllChapters(List<Button> buttons) {
        List<Button> chapters = new List<Button>(buttons);
        
        LayerPlugin.Log.LogDebug($"SORTING {chapters.Count} BUTTONS");
        if (ChapterNumber != chapters.Count && chapters.Count != 0) {
            ChapterNumber = chapters.Count;
            ChapterCategoriesWithButtons.Clear();
            LayerPlugin.Log.LogDebug($"SORTING {buttons.Count} BUTTONS into {ChapterCategories.Keys.Count} CHAPTERS");

            foreach (string category in ChapterCategories.Keys) {
                foreach (string entry in ChapterCategories[category]) {
                    List<Button> chaptersToSort = new List<Button>(buttons);
                    foreach (Button button in buttons) {
                        string name = button.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text.ToLower();
                        
                        if (name == entry.ToLower()) {
                            chapters.Remove(button);
                            chaptersToSort.Remove(button);
                            LayerPlugin.Log.LogDebug($"Placing Button {name} into {category}");
                            ChapterCategoriesWithButtons.Add(category, button);
                            break;
                        }
                    }
                    foreach (Button button in chaptersToSort) {
                        string name = button.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text.ToLower();
                        
                        if (name.Contains(entry.ToLower())) {
                            chapters.Remove(button);
                            LayerPlugin.Log.LogDebug($"Placing Button {name} into {category}");
                            ChapterCategoriesWithButtons.Add(category, button);
                            break;
                        }
                    }
                }
            }

            if (chapters.Count > 0) {
                foreach (Button button in chapters) {
                    ChapterCategoriesWithButtons.Add("OTHER", button);
                }
            }
            LayerPlugin.Log.LogDebug("SORTED ALL CHAPTERS");
        }
    }
    
    public static async Task LoadAllSaves() {
        
        await ClearSavesCheck();
        
        if (SavesCategories.Count == 0) {

            if (FirstPaths.ContainsKey(SavesTag)) {
                foreach (string path in FirstPaths[SavesTag]) {
                    SavesCategories = await Load(path, SavesCategories);
                }
            }

            if (RegisteredPaths.ContainsKey(SavesTag)) {
                foreach (string path in RegisteredPaths[SavesTag]) {
                    SavesCategories = await Load(path, SavesCategories);
                }
            }
        }

        int totalSaves = 0;
        foreach (var category in SavesCategories) {
            totalSaves += category.Value.Count;
        }
        LayerPlugin.Log.Log($"{SavesCategories.Keys.Count} CATEGORIES and {totalSaves} SAVES FOUND IN JSONS!");
    }
    public static async Task LoadAllColors() {
        
        if (FirstPaths.ContainsKey(ColorsTag)) {
            foreach (string path in FirstPaths[ColorsTag]) {
                await LoadColors(path);
            }
        }

        if (RegisteredPaths.ContainsKey(ColorsTag)) {
            foreach (string path in RegisteredPaths[ColorsTag]) {
                await LoadColors(path);
            }
        }
        
        int totalColorCategories = 0;
        
        totalColorCategories += DifficultyColors.Count;
        totalColorCategories += ChapterColors.Count;
        totalColorCategories += LayerColors.Count;
        totalColorCategories += LevelColors.Count;
        
        LayerPlugin.Log.LogDebug($"{totalColorCategories} CUSTOM P-RANK COLOR ENTRIES FOUND IN JSONS!");
    }

    public static Color GetColorForDifficultyName(string name) {
        return GetColorForName(DifficultyColors, name);
    }
    public static Color GetColorForChapterName(string name) {
        return GetColorForName(ChapterColors, name);
    }
    public static Color GetColorForLayerName(string name) {
        return GetColorForName(LayerColors, name);
    }
    public static Color GetColorForLevelName(string name) {
        return GetColorForName(LevelColors, name);
    }

    private static Color GetColorForName(Dictionary<string, Color> dictionary, string name) {
        if (dictionary.TryGetValue(name, out var forName)) {
            return forName;
        }
        
        foreach (string entry in dictionary.Keys) {
            //LayerPlugin.Log.LogDebug($"does {name.ToLower()} contain {entry.ToLower()}");
            if (name.ToLower().Contains(entry.ToLower())) {
                return dictionary[entry];
            }
        }
        
        return DefaultPRankColor;
    }
    public static async Task SortAllSaves(List<SlotRowPanel> buttons) {
        LayerPlugin.Log.LogDebug($"SORTING SAVES");
        List<SlotRowPanel> saves = new List<SlotRowPanel>(buttons);
        
        LayerPlugin.Log.LogDebug($"SORTING {saves.Count} BUTTONS");
        if (SavesNumber != saves.Count && saves.Count != 0) {
            SavesNumber = saves.Count;
            SavesCategoriesWithButtons.Clear();
            LayerPlugin.Log.LogDebug($"SORTING {buttons.Count} BUTTONS into {SavesCategories.Keys.Count} SAVES");

            foreach (string category in SavesCategories.Keys) {
                foreach (string entry in SavesCategories[category]) {
                    LayerPlugin.Log.LogDebug($"Handling {entry} in {category}");
                    List<SlotRowPanel> savesToSort = new List<SlotRowPanel>(buttons);
                    foreach (SlotRowPanel button in buttons) {
                        string name = button.transform.Find("Slot Text").GetComponent<TextMeshProUGUI>().text.ToLower();
                        
                        if (name == entry.ToLower()) {
                            saves.Remove(button);
                            savesToSort.Remove(button);
                            LayerPlugin.Log.LogDebug($"Placing Button {name} into {category}");
                            SavesCategoriesWithButtons.Add(category, button);
                            break;
                        }
                    }
                    foreach (SlotRowPanel button in savesToSort) {
                        string name = button.transform.Find("Slot Text").GetComponent<TextMeshProUGUI>().text.ToLower();
                        
                        if (name.Contains(entry.ToLower())) {
                            saves.Remove(button);
                            LayerPlugin.Log.LogDebug($"Placing Button {name} into {category}");
                            SavesCategoriesWithButtons.Add(category, button);
                            break;
                        }
                    }
                }
            }

            if (saves.Count > 0) {
                foreach (SlotRowPanel button in saves) {
                    SavesCategoriesWithButtons.Add("EXTRA", button);
                }
            }
            LayerPlugin.Log.LogDebug("SORTED ALL SAVES");
        }
    }

    public static async Task PopulateCategories() {
        if (ChapterDefinitions.Count == 0) {

            if (FirstPaths.ContainsKey(LayerTag)) {
                foreach (string path in FirstPaths[LayerTag]) {
                    ChapterDefinitions = await LoadLayers(path, ChapterDefinitions);
                }
            }

            if (RegisteredPaths.ContainsKey(LayerTag)) {
                foreach (string path in RegisteredPaths[LayerTag]) {
                    ChapterDefinitions = await LoadLayers(path, ChapterDefinitions);
                }
            }
        }
    }

    public static async Task ClearDifficultyCheck() {
        foreach (string category in DifficultyCategoriesWithButtons.Keys) {
            for (int i = 0; i < DifficultyCategoriesWithButtons[category].Count; i++) {
                if (DifficultyCategoriesWithButtons[category][i] == null) {
                    DifficultyCategoriesWithButtons.Clear();
                    return;
                }
            }
        }
    }

    public static async Task ClearChapterCheck() {
        foreach (string category in ChapterCategoriesWithButtons.Keys) {
            for (int i = 0; i < ChapterCategoriesWithButtons[category].Count; i++) {
                if (ChapterCategoriesWithButtons[category][i] == null) {
                    ChapterCategoriesWithButtons.Clear();
                    return;
                }
            }
        }
    }

    public static async Task ClearSavesCheck() {
        foreach (string category in SavesCategoriesWithButtons.Keys) {
            for (int i = 0; i < SavesCategoriesWithButtons[category].Count; i++) {
                if (SavesCategoriesWithButtons[category][i] == null) {
                    SavesCategoriesWithButtons.Clear();
                    return;
                }
            }
        }
    }

    public static async Task LoadAllDifficulties(DifficultySelectButton[] allDifficulties) {
        List<DifficultySelectButton> difficulties = new List<DifficultySelectButton>(allDifficulties);

        await ClearDifficultyCheck();
        
        if (DifficultyCategories.Count == 0) {
            if (FirstPaths.ContainsKey(DifficultyTag)) {
                foreach (string path in FirstPaths[DifficultyTag]) {
                    DifficultyCategories = await Load(path, DifficultyCategories);
                }
            }

            if (RegisteredPaths.ContainsKey(DifficultyTag)) {
                foreach (string path in RegisteredPaths[DifficultyTag]) {
                    DifficultyCategories = await Load(path, DifficultyCategories);
                }
            }
        }

        if (DifficultyCategoriesWithButtons.Count == 0) {
            foreach (string category in DifficultyCategories.Keys) {
                foreach (string entry in DifficultyCategories[category]) {
                    List<DifficultySelectButton> difficultiesToSort = new List<DifficultySelectButton>(allDifficulties);
                    foreach (DifficultySelectButton button in allDifficulties) {
                        string name = button.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text.ToLower();

                        if (name == entry.ToLower()) {
                            difficulties.Remove(button);
                            difficultiesToSort.Remove(button);
                            DifficultyCategoriesWithButtons.Add(category, button);
                        }
                    }
                    foreach (DifficultySelectButton button in difficultiesToSort) {
                        string name = button.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text.ToLower();

                        if (name.Contains(entry.ToLower())) {
                            difficulties.Remove(button);
                            DifficultyCategoriesWithButtons.Add(category, button);
                        }
                    }
                }
            }

            if (difficulties.Count > 0) {
                foreach (DifficultySelectButton button in difficulties) {
                    DifficultyCategoriesWithButtons.Add("EXTRA", button);
                }
            }
        }
    }

    public static void AddCustomChapterCategory(string category, GameObject button) {
        if (!CustomChapterCategories.ContainsKey(category)) {
            CustomChapterCategories[category] = new List<GameObject>();
        }
        CustomChapterCategories[category].Add(button);
    }
    
    public static async Task<Dictionary<string, List<string>>> Load(string path, Dictionary<string, List<string>> categories)
    {
        string newPath = Path.Combine(LayerPlugin.BaseConfigSavePath, Path.GetFileNameWithoutExtension(path) + ".json");
        if (!File.Exists(newPath))
        {
            LayerPlugin.Log.Warn($"JSON file not found, creating: {newPath}");
            CopyNewConfigOver(path, newPath);
        }

        string json = await File.ReadAllTextAsync(newPath);

        EntryDatabase? db = JsonConvert.DeserializeObject<EntryDatabase>(json);

        if (db != null) {
            if (db.version < LayerPlugin.JsonVersions) {
                LayerPlugin.Log.Warn($"JSON file outdated, please update: {newPath}");
            }
            
            foreach (EntryCategory category in db.categories)
            {
                if (categories.ContainsKey(category.name)) {
                    categories[category.name].AddRange(category.entries);
                }
                else {
                    categories.Add(category.name, category.entries);
                }
                LayerPlugin.Log.LogDebug($"Writing {category.entries.Count} ENTRIES into {category.name} [{categories[category.name].Count}]");
            }
        }
        return categories;
    }

    private static async Task LoadColors(string path)
    {
        string newPath = Path.Combine(LayerPlugin.BaseConfigSavePath, Path.GetFileNameWithoutExtension(path) + ".json");
        if (!File.Exists(newPath))
        {
            LayerPlugin.Log.Warn($"JSON file not found, creating: {newPath}");
            CopyNewConfigOver(path, newPath);
        }

        string json = await File.ReadAllTextAsync(newPath);

        ColorEntryBase? db = JsonConvert.DeserializeObject<ColorEntryBase>(json);

        if (db != null) {
            if (db.version < LayerPlugin.JsonVersions) {
                LayerPlugin.Log.Warn($"JSON file outdated, please update: {newPath}");
            }
            
            foreach (ChapterColorsEntry category in db.list) {
                switch (db.tag) {
                    case "difficulties": DifficultyColors[category.name.ToLower()] = category.GetPRankColor(); break;
                    case "chapters": ChapterColors[category.name.ToLower()] = category.GetPRankColor(); break;
                    case "layers": LayerColors[category.name.ToLower()] = category.GetPRankColor(); break;
                    case "levels": LevelColors[category.name.ToLower()] = category.GetPRankColor(); break;
                }
                
                LayerPlugin.Log.LogDebug($"{category.name} ({db.tag}) HAS A CUSTOM P-RANK COLOR");
            }
        }
    }

    private static void CopyNewConfigOver(string path, string newPath) {
        File.Copy(path, newPath);
    }
    
    public static async Task<Dictionary<string, ChapterEntry>> LoadLayers(string path, Dictionary<string, ChapterEntry> chapters)
    {
        if (!File.Exists(path))
        {
            LayerPlugin.Log.Error($"JSON file not found: {path}");
            return chapters;
        }

        string json = File.ReadAllText(path);

        ChapterDatabase? db = JsonConvert.DeserializeObject<ChapterDatabase>(json);

        if (db != null) {
            foreach (ChapterEntry chapter in db.Chapters)
            {
                chapters.Add(chapter.Name.ToLower(), chapter);
            }
        }

        return chapters;
    }
    
    public static void RegisterFullPath(string mod, string path) {

        string key;

        if (path.Contains(DifficultyTag + ".json")) {
            key = DifficultyTag;
        }
        else if (path.Contains(ChapterTag + ".json")) {
            key = ChapterTag;
        }
        else if (path.Contains(LayerTag + ".json")) {
            key = LayerTag;
        }
        else if (path.Contains(SavesTag + ".json")) {
            key = SavesTag;
        }
        else if (path.Contains(ColorsTag + ".json")) {
            key = ColorsTag;
        }
        else {
            return;
        }

        bool isDefault = false;
        if (mod == LayerPlugin.ModPath) {
            if (FirstPaths == null) FirstPaths = new();
            FirstPaths.Add(key, path);
            isDefault = true;
        }
        else {
            if (RegisteredPaths == null) RegisteredPaths = new();
            RegisteredPaths.Add(key, path);
        }
        
        string file = Path.GetFileName(path);
        if (isDefault) {
            LayerPlugin.Log.Log($"Loaded [{file}]");
        }
        else {
            LayerPlugin.Log.Log($"Loaded [{file}] ({mod})");
        }
    }

    public static void RegisterPaths() {
        
        foreach (string s in Chainloader.PluginInfos.Keys) {
            PluginInfo info = Chainloader.PluginInfos[s];
            string loc = info.Location;
            string file = Path.GetFileName(loc);
            loc = loc.Replace(file, "");
            //loc += "data\\";
                
            if(!Directory.Exists(loc)) continue;
            LayerPlugin.Log.LogDebug($"FILE PATH: {loc} \n EXISTS");
                
            string[] paths = Directory.GetFiles(loc, "*.json", SearchOption.AllDirectories);
                
            foreach (string p in paths) {
                RegisterFullPath(s, p);
            }
        }

        if (!Directory.Exists(LayerPlugin.BaseConfigSavePath)) {
            LayerPlugin.Log.Warn($"FILE PATH: {LayerPlugin.BaseConfigSavePath} \n DOESN'T EXISTS, CREATING");
            Directory.CreateDirectory(LayerPlugin.BaseConfigSavePath);
        }
    }
}