using System.Reflection;
using Newtonsoft.Json;
using TMPro;
using UltrakillLayerConfigurator.Data.Layers;
using UltrakillLayerConfigurator.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace UltrakillLayerConfigurator.Data;

public static class JsonReader {
    public const string DifficultyTag = "difficulties";
    public const string ChapterTag = "chapters";
    public const string LayerTag = "layers";
    
    private static Dictionary<string, List<string>> ChapterCategories = new Dictionary<string, List<string>>();
    private static Dictionary<string, List<string>> DifficultyCategories = new Dictionary<string, List<string>>();
    public static Dictionary<string, List<Button>> ChapterCategoriesWithButtons = new Dictionary<string, List<Button>>();
    public static Dictionary<string, List<DifficultySelectButton>> DifficultyCategoriesWithButtons = new Dictionary<string, List<DifficultySelectButton>>();
    public static Dictionary<string, ChapterEntry> ChapterDefinitions = new Dictionary<string, ChapterEntry>();

    public static int ChapterNumber = 999;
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

        DebugLog.LogDebug($"{ChapterCategories.Keys.Count} CATEGORIES and {ChapterCategories.Values.Count} CHAPTERS FOUND IN JSONS!");
        await SortAllChapters(buttons);
    }
    public static async Task SortAllChapters(List<Button> buttons) {
        List<Button> chapters = new List<Button>(buttons);
        
        DebugLog.LogDebug($"SORTING {chapters.Count} BUTTONS");
        if (ChapterNumber != chapters.Count && chapters.Count != 0) {
            ChapterNumber = chapters.Count;
            ChapterCategoriesWithButtons.Clear();
            DebugLog.LogDebug($"SORTING {buttons.Count} BUTTONS into {ChapterCategories.Keys.Count} CHAPTERS");

            foreach (string category in ChapterCategories.Keys) {
                foreach (string entry in ChapterCategories[category]) {
                    foreach (Button button in buttons) {
                        string name = button.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text.ToLower();
                        
                        //DebugLog.Log($"[{category}] Does {name} contain {entry.ToLower()}");
                        if (name.Contains(entry.ToLower())) {
                            chapters.Remove(button);
                            DebugLog.LogDebug($"Placing Button {name} into {category}");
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
            DebugLog.LogDebug("SORTED ALL CHAPTERS");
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
                    foreach (DifficultySelectButton button in allDifficulties) {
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
    public static async Task<Dictionary<string, List<string>>> Load(string path, Dictionary<string, List<string>> categories)
    {
        if (!File.Exists(path))
        {
            LayerPlugin.Log.LogError($"JSON file not found: {path}");
            return categories;
        }

        string json = File.ReadAllText(path);

        EntryDatabase? db = JsonConvert.DeserializeObject<EntryDatabase>(json);

        if (db != null) {
            foreach (EntryCategory category in db.categories)
            {
                if (categories.ContainsKey(category.name)) {
                    categories[category.name].AddRange(category.entries);
                }
                else {
                    categories.Add(category.name, category.entries);
                }
                DebugLog.LogDebug($"Writing {category.entries.Count} ENTRIES into {category.name} [{categories[category.name].Count}]");
            }
        }
        return categories;
    }
    public static async Task<Dictionary<string, ChapterEntry>> LoadLayers(string path, Dictionary<string, ChapterEntry> chapters)
    {
        if (!File.Exists(path))
        {
            LayerPlugin.Log.LogError($"JSON file not found: {path}");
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

    public static void RegisterDifficultyPath(string path) {
        RegisterPath(DifficultyTag, path);
    }
    public static void RegisterChapterPath(string path) {
        RegisterPath(ChapterTag, path);
    }
    public static void RegisterLayerPath(string path) {
        RegisterPath(LayerTag, path);
    }

    public static void RegisterPath(string key, string path) {
        
        string pluginDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        string filePath = Path.Combine(pluginDir, "data/" + path + "." + key + ".json");
        
        if (!File.Exists(filePath))
        {
            LayerPlugin.Log.LogWarning($"JSON file not found: {filePath}");
            return;
        }

        if (filePath.Contains("LayerConfigurator")) {
            if (FirstPaths == null) FirstPaths = new();
            FirstPaths.Add(key, path);
        }
        else {
            if (RegisteredPaths == null) RegisteredPaths = new();
            RegisteredPaths.Add(key, filePath);
        }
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
            DebugLog.Log($"Loaded [{file}]");
        }
        else {
            DebugLog.Log($"Loaded [{file}] ({mod})");
        }
    }
}