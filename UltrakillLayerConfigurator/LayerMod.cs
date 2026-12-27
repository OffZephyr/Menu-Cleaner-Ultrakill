using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;
using Steamworks;
using UnityEngine;
using PluginConfig.API;
using PluginConfig.API.Fields;
using UltrakillLayerConfigurator.Data;
using UltrakillLayerConfigurator.Patches;
using UltrakillLayerConfigurator.Scripts;
using UltrakillModLib;
using UnityEngine.UI;
using Utility = BepInEx.Utility;


namespace UltrakillLayerConfigurator {

    [BepInPlugin("net.zephyr.ultrakill.LayerConfigurator", "Menu Cleaner", "1.3.5")]
    [BepInDependency("billy.billionnemesis", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.eternalUnion.angryLevelLoader", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("net.zephyr.ultrakill.GOOPYlib", BepInDependency.DependencyFlags.HardDependency)]
    public class LayerPlugin : BaseUnityPlugin {
        internal static DebugLog Log = null!;

        private PluginConfigurator config;

        public const string ModName = "Zephyr's Menu Cleaner";
        public const string ModPath = "net.zephyr.ultrakill.LayerConfigurator";
        
        public static string BaseConfigSavePath {
            get {
                string earlyPath = SystemInfo.deviceType == DeviceType.Desktop ? Directory.GetParent(Application.dataPath).FullName : Application.persistentDataPath;
                return earlyPath + @"\BepInEx\config\MenuCleanerConfig";
            }
        }

        public static readonly int JsonVersions = 1;

        public BoolField IgnoreUnreleasedLevels;
        public BoolField StartUncollapsed;
        
        private const string IgnoreUnreleasedLevelsName = "Ignore RANKS from Unreleased Levels";
        private const string StartUncollapsedName = "Quick Access starts uncollapsed";
        private const string ConfigLocationButtonName = "Open CONFIG Folder";
        private const string FeedbackButtonName = "Send FEEDBACK / REPORT BUG (discord)";
        
        public class CompatMod {
            private readonly string ID;
            private readonly string DISPLAY_NAME;
            private readonly bool IS_SUPPORTED;
            public bool IsModActive { get; private set; }

            public static List<CompatMod> ModsToCheck = new();
            
            public CompatMod(string id, string displayName, bool isSupported = true) {
                ID = id;
                DISPLAY_NAME = displayName;
                IS_SUPPORTED = isSupported;
                
                ModsToCheck.Add(this);
            }

            public void ActiveCheck() {
                IsModActive = Chainloader.PluginInfos.ContainsKey(ID);
                if (IsModActive) {
                    if (IS_SUPPORTED) {
                        Log.WriteLine($"Supported mod active: '{DISPLAY_NAME}'", ConsoleColor.Green);
                    }
                    else {
                        Log.WriteLine($"Unsupported mod active: '{DISPLAY_NAME}'. Please disable it and restart your game.", ConsoleColor.DarkRed);
                    }
                }
            }
        }
        
        public static CompatMod ModBillionNemesis = new("billy.billionnemesis", "Billion Nemesis");
        public static CompatMod ModUltraStats = new("atom.ultrastats", "ULTRASTATS");
        public static CompatMod ModStrayMode = new("plonk.straymode", "STRAYMODE");
        public static CompatMod ModUltraSkins = new("ultrakill.UltraSkins.bobthecorn", "ULTRASKINS");
        public static CompatMod ModUltraRogue = new("com.bananastudio.ultrarogue", "ULTRAROGUE");
        public static CompatMod ModAngryLevelLoader = new("com.eternalUnion.angryLevelLoader", "Angry Level Loader");
        public static CompatMod ModConfiggy = new("Hydraxous.ULTRAKILL.Configgy", "Configgy");
        
        public static CompatMod ModTitleScreenQuickAccess = new("com.github.end-4.titleScreenQuickAccess", "Title Screen Quick Access", false);
        
        public static LayerPlugin Instance { get; private set; } = null!;

        public LayerPlugin() {
            Instance = this;
            CreateConfig();

            //JsonReader.RegisterDifficultyPath("difficulty_order");
            //JsonReader.RegisterChapterPath("chapter_order");
            //JsonReader.RegisterLayerPath("chapter_config");
        }
        private void Awake() {
            
            var harmony = new Harmony(ModPath);
            
            harmony.CreateClassProcessor(typeof(ChapterSelectButtonPatch)).Patch();
            harmony.CreateClassProcessor(typeof(LayerSelectPatch)).Patch();
            harmony.CreateClassProcessor(typeof(DifficultySelectButtonPatch)).Patch();
            harmony.CreateClassProcessor(typeof(GearCheckEnablerPatch)).Patch();
            harmony.CreateClassProcessor(typeof(GetMissionName)).Patch();
            harmony.CreateClassProcessor(typeof(GameProgressSaverPatch)).Patch();
            harmony.CreateClassProcessor(typeof(LevelSelectPanelPatch)).Patch();
            
            Log = new DebugLog(ModName, ConsoleColor.DarkCyan, false);
            Log.Log("The goop is in the bag.");
        }

        private void Start() {
            if (false) {
                foreach(String s in Chainloader.PluginInfos.Keys) {
                    Log.Log($"PLUGIN: {s}");
                }
            }

            foreach (CompatMod mod in CompatMod.ModsToCheck) {
                mod.ActiveCheck();
            }
            
            //IsBillionNemesisInstalled = Chainloader.PluginInfos.ContainsKey("billy.billionnemesis");
            //if (IsBillionNemesisInstalled) {
            //    Log.Log("Supported mod active: BILLION NEMESIS");
            //}
            //IsUltraStatsInstalled = Chainloader.PluginInfos.ContainsKey("atom.ultrastats");
            //if (IsUltraStatsInstalled) {
            //    Log.Log("Supported mod active: ULTRASTATS");
            //}
            //IsStrayModeInstalled = Chainloader.PluginInfos.ContainsKey("plonk.straymode");
            //if (IsStrayModeInstalled) {
            //    Log.Log("Supported mod active: STRAYMODE");
            //}
            //IsUltraskinsInstalled = Chainloader.PluginInfos.ContainsKey("ultrakill.UltraSkins.bobthecorn");
            //if (IsUltraskinsInstalled) {
            //    Log.Log("Supported mod active: ULTRASKINS_GC");
            //}
            //IsUltrarogueInstalled = Chainloader.PluginInfos.ContainsKey("com.bananastudio.ultrarogue");
            //if (IsUltrarogueInstalled) {
            //    Log.Log("Supported mod active: ULTRAROGUE");
            //}
            //IsAngryLevelLoaderInstalled = Chainloader.PluginInfos.ContainsKey("com.eternalUnion.angryLevelLoader");
            //if (IsAngryLevelLoaderInstalled) {
            //    Log.Log("Supported mod active: ANGRY LEVEL LOADER");
            //}
            //IsConfiggyInstalled = Chainloader.PluginInfos.ContainsKey("Hydraxous.ULTRAKILL.Configgy");
            //if (IsConfiggyInstalled) {
            //    Log.Log("Supported mod active: CONFIGGY");
            //}
            //
            //IsTitleScreenQuickAccessInstalled = Chainloader.PluginInfos.ContainsKey("com.github.end-4.titleScreenQuickAccess");
            //if (IsTitleScreenQuickAccessInstalled) {
            //    Log.Error("Unsupported mod active: TITLE SCREEN QUICK ACCESS");
            //}

            JsonReader.RegisterPaths();
            
            _ = JsonReader.LoadAllColors();
        }

        public void CheckForMod(string id, string displayName, ref bool activeBool, bool isUnsupported = false) {
            activeBool = Chainloader.PluginInfos.ContainsKey(id);

            if (activeBool) {
                if (isUnsupported) {
                    Log.Error($"Unsupported mod active: {displayName}. Please disable this mod and restart your game!");
                }
                else {
                    Log.Log($"Supported mod active: {displayName}");
                }
            }
        }

        private void Update() {
        }

        private void SetIcon() {
            string pluginDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            string iconPath = Path.Combine(pluginDir, "icon.png");
            if (string.IsNullOrEmpty(iconPath)) return;

            byte[] bytes = File.ReadAllBytes(iconPath);

            if (bytes.Length == 0) return;

            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.LoadImage(bytes);

            Sprite icon = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );
            
            config.image = icon;
        }

        private void CreateConfig() {
            config = PluginConfigurator.Create(ModName, ModPath);
            SetIcon();

            IgnoreUnreleasedLevels = new BoolField(config.rootPanel, IgnoreUnreleasedLevelsName, "ignore_unreleased", false);
            IgnoreUnreleasedLevels.postValueChangeEvent += value => {
                Log.LogDebug($"IgnoreUnreleasedLevels: {value}");
                if (value) {
                    foreach (DifficultySelectButton e in FindObjectsByType<DifficultySelectButton>(
                                 FindObjectsInactive.Include,
                                 FindObjectsSortMode.InstanceID)) {
                        _ = e.GetOrAddComponent<DifficultySelectScoreButton>().GetCache();
                    }
                }
            };
            
            StartUncollapsed = new BoolField(config.rootPanel, StartUncollapsedName, "start_uncollapsed", false);
            
            ConfigPanel configLocationButton = new ConfigPanel(config.rootPanel, ConfigLocationButtonName, "feedback_button", ConfigPanel.PanelFieldType.BigButton);
            
            configLocationButton.onPannelOpenEvent += e => {
                Directory.CreateDirectory(Path.GetDirectoryName(BaseConfigSavePath));
                Application.OpenURL(BaseConfigSavePath);
                configLocationButton.ClosePanel();
            };
            
            ConfigPanel feedbackButton = new ConfigPanel(config.rootPanel, FeedbackButtonName, "feedback_button", ConfigPanel.PanelFieldType.BigButton);

            feedbackButton.onPannelOpenEvent += e => {
                System.Diagnostics.Process.Start("https://discord.gg/KcsjvKa6jw");
                feedbackButton.ClosePanel();
            };
        }

        private static Sprite SetUserIcon(Friend friend) {
            GameObject go = new GameObject();
            RawImage image = go.AddComponent<RawImage>();

            SteamController.FetchAvatar(image, friend);
            
            Texture2D tex = FlipTexture((Texture2D)image.texture);

            Sprite sprite = Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                Vector2.one * 0.5f);
            
            Destroy(go);

            return sprite;
        }
        
        static Texture2D FlipTexture(Texture2D original)
        {
            Texture2D flipped = new Texture2D(original.width, original.height);

            for (int x = 0; x < original.width; x++) {
                for (int y = 0; y < original.height; y++)
                {
                    flipped.SetPixel(
                        x,
                        original.height - y - 1,
                        original.GetPixel(x, y));
                }
            }

            flipped.Apply();
            return flipped;
        }
    }
}

