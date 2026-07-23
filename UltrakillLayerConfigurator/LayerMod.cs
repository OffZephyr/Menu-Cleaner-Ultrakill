using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;
using Steamworks;
using UnityEngine;
using PluginConfig.API;
using UltrakillLayerConfigurator.Data;
using UltrakillLayerConfigurator.Patches;
using UltrakillLayerConfigurator.Scripts;
using UnityEngine.UI;


namespace UltrakillLayerConfigurator {

    [BepInPlugin("net.zephyr.ultrakill.LayerConfigurator", "Layer Configurator", "0.1.0")]
    [BepInDependency("billy.billionnemesis", BepInDependency.DependencyFlags.SoftDependency)]
    public class LayerPlugin : BaseUnityPlugin {
        internal static ManualLogSource Log = null!;

        private PluginConfigurator config;

        public const string ModName = "Zephyr's Menu Cleaner";
        public const string ModPath = "net.zephyr.ultrakill.LayerConfigurator";
        
        
        private const string ConfigLocationButtonName = "Open CONFIG Folder";
        private const string FeedbackButtonName = "Send FEEDBACK / REPORT BUG (discord)";
        
        public static bool isBillionNemesisInstalled;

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
            harmony.CreateClassProcessor(typeof(DifficultySelectButtonPatch)).Patch();
            harmony.CreateClassProcessor(typeof(GearCheckEnablerPatch)).Patch();
            harmony.CreateClassProcessor(typeof(GetMissionName)).Patch();

            if (Chainloader.PluginInfos.ContainsKey("billy.billionnemesis"))
            {
                harmony.CreateClassProcessor(typeof(BillionRankStuffPatch)).Patch();
            }
            
            Log = Logger;
            
            DebugLog.WriteLine("The goop is in the bag.", ConsoleColor.DarkCyan);
        }

        private void Start() {
            isBillionNemesisInstalled = Chainloader.PluginInfos.ContainsKey("billy.billionnemesis");
            if (isBillionNemesisInstalled) {
                Log.LogMessage("BILLION NEMESIS is ACTIVE");
            }
            
            
            foreach (string s in Chainloader.PluginInfos.Keys) {
                PluginInfo info = Chainloader.PluginInfos[s];
                string loc = info.Location;
                string file = Path.GetFileName(loc);
                loc = loc.Replace(file, "");
                loc += "data\\";
                
                if(!Directory.Exists(loc)) continue;
                DebugLog.LogDebug($"FILE PATH: {loc} \n EXISTS");
                
                string[] paths = Directory.GetFiles(loc, "*.json", SearchOption.AllDirectories);
                
                foreach (string p in paths) {
                    JsonReader.RegisterFullPath(s, p);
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
            
            ConfigPanel configLocationButton = new ConfigPanel(config.rootPanel, ConfigLocationButtonName, "feedback_button", ConfigPanel.PanelFieldType.BigButton);
            
            configLocationButton.onPannelOpenEvent += e => {
                string pluginDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string filePath = Path.Combine(pluginDir, "data/");
                Application.OpenURL(filePath);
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

