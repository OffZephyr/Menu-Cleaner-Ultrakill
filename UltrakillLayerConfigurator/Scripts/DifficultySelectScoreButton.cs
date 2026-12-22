using System.Collections;
using System.Diagnostics;
using System.Reflection;
using GameConsole.pcon;
using HarmonyLib;
using TMPro;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace UltrakillLayerConfigurator.Scripts;

[DefaultExecutionOrder(5000)]
public class DifficultySelectScoreButton : MonoBehaviour {

    public struct RankCache {
        public int totalScore;
        public bool notComplete;
        public int golds;
        public int allPerfects;
        public int length;
    }
    
    public Text rankText;
    private Image buttonBg;
    private Sprite originalSprite;
    [SerializeField]
    private static Sprite buttonOnP;
    private Image rankButton;
    private Sprite originalRankSprite;
    private DifficultySelectButton selectButton;
    private TextMeshProUGUI progress;
    [SerializeField]
    private static Sprite rankOnP;
    private ChapterSelectButton[] allChapters;
    private Dictionary<ChapterSelectButton, RankCache> allChaptersCache = new();
    private RankCache cache;
    private void Awake() {
        Setup();
    }

    private void Setup() {
        buttonBg = GetComponent<Image>();
        buttonBg.fillCenter = true;
        originalSprite = buttonBg.sprite;
        rankText = transform.Find("RankPanel").GetComponentInChildren<Text>();
        rankButton = rankText.transform.parent.GetComponent<Image>();
        originalRankSprite = rankButton.sprite;
        selectButton = GetComponent<DifficultySelectButton>();
        allChapters = FindObjectsByType<ChapterSelectButton>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID);
        progress = transform.Find("Progress").GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable() => _ = CheckScore();

    private void OnDisable() {
        if (!GetComponent<Button>().interactable) {
            return;
        }
        this.buttonBg.color = Color.white;
        this.buttonBg.sprite = this.originalSprite;
        this.rankText.text = "";
        this.rankButton.color = Color.white;
        this.rankButton.sprite = this.originalRankSprite;
    }


    static readonly AccessTools.FieldRef<ChapterSelectButton, Sprite> RankOnPRef = AccessTools.FieldRefAccess<ChapterSelectButton, Sprite>("rankOnP");
    static readonly AccessTools.FieldRef<ChapterSelectButton, Sprite> OriginalSpriteRef = AccessTools.FieldRefAccess<ChapterSelectButton, Sprite>("originalSprite");
    static readonly AccessTools.FieldRef<ChapterSelectButton, Sprite> OriginalRankSpriteRef = AccessTools.FieldRefAccess<ChapterSelectButton, Sprite>("originalRankSprite");
    static readonly AccessTools.FieldRef<ChapterSelectButton, Image> ButtonBgRef = AccessTools.FieldRefAccess<ChapterSelectButton, Image>("buttonBg");
    static readonly AccessTools.FieldRef<ChapterSelectButton, Image> RankButtonRef = AccessTools.FieldRefAccess<ChapterSelectButton, Image>("rankButton");
    static readonly AccessTools.FieldRef<ChapterSelectButton, Sprite> ButtonOnPRef = AccessTools.FieldRefAccess<ChapterSelectButton, Sprite>("buttonOnP");
    private Task<RankCache> CheckChaptersCache() {
        LayerPlugin.Log.LogDebug($"CREATE");
        RankCache finalCache = new RankCache();
        
        LayerPlugin.Log.LogDebug($"get icons");
        if(rankOnP == null) rankOnP = RankOnPRef(allChapters.First());
        if(buttonOnP == null) buttonOnP = ButtonOnPRef(allChapters.First());

        foreach (ChapterSelectButton chapter in allChapters) {
            LayerPlugin.Log.LogDebug($"chapter {chapter.name}");
            MonoSingleton<PrefsManager>.Instance.SetInt("difficulty", selectButton.difficulty);
            
            LayerPlugin.Log.LogDebug($"chapter dictionary exists for difficulty {selectButton.difficulty}? {allChaptersCache.ContainsKey(chapter)}");
            if (!allChaptersCache.ContainsKey(chapter)) {
                ButtonBgRef(chapter) = chapter.GetComponent<Image>();
                ButtonBgRef(chapter).sprite = originalSprite;
                OriginalSpriteRef(chapter) = ButtonBgRef(chapter).sprite;
                RankButtonRef(chapter) = chapter.rankText.transform.parent.GetComponent<Image>();
                RankButtonRef(chapter).sprite = originalRankSprite;
                OriginalRankSpriteRef(chapter) = RankButtonRef(chapter).sprite;
                
                try {
                    chapter.CheckScore();
                }
                catch (Exception e) {
                    LayerPlugin.Log.Warn(e.Message);
                }
                
                ButtonBgRef(chapter).sprite = OriginalSpriteRef(chapter);
                RankButtonRef(chapter).sprite = OriginalRankSpriteRef(chapter);

                LayerPlugin.Log.LogDebug($"create chapter cache");
                RankCache c = new RankCache {
                    totalScore = chapter.totalScore,
                    notComplete = chapter.notComplete,
                    allPerfects = chapter.allPerfects,
                    golds = chapter.golds,
                    length = chapter.layersInChapter.Length
                };
                
                LayerPlugin.Log.LogDebug($"adding to main dictionary");
                allChaptersCache[chapter] = c;
            }
            
            LayerPlugin.Log.LogDebug($"get");
            RankCache cache = allChaptersCache[chapter];
            LayerPlugin.Log.LogDebug($"set");
            finalCache.totalScore += cache.totalScore;
            if (cache.notComplete)
                finalCache.notComplete = true;
            if (cache.allPerfects == cache.length)
                finalCache.allPerfects++;
            if (cache.golds == cache.length)
                finalCache.golds++;

        }
        finalCache.length = allChapters.Length;
        return Task.FromResult(finalCache);
    }

    public async Task GetCache() {
        if (!LayerPlugin.Instance.IgnoreUnreleasedLevels.value) {
            return;
        }
        Stopwatch sw = Stopwatch.StartNew();
        LayerPlugin.Log.WriteLine($"Creating cache for {name.ToUpper()}...", ConsoleColor.DarkYellow);
        
        Setup();
        if ((Object) this.buttonBg == (Object) null) this.buttonBg = this.GetComponent<Image>();
        this.buttonBg.color = Color.white;
        this.buttonBg.sprite = this.originalSprite;

        cache = await CheckChaptersCache();

        sw.Stop();
        LayerPlugin.Log.Log($"Created cache for {name.ToUpper()} [difficulty: {selectButton.difficulty}] in {sw.ElapsedMilliseconds}ms");
    }

    public async Task CheckScore() {
        if (!LayerPlugin.Instance.IgnoreUnreleasedLevels.value) {
            return;
        }
        
        Stopwatch sw = Stopwatch.StartNew();
        LayerPlugin.Log.WriteLine($"Fetching cache for {name.ToUpper()}...", ConsoleColor.DarkYellow);

        if (!GetComponent<Button>().interactable) {
            sw.Stop();
            LogEnd(sw.ElapsedMilliseconds, $"Unreleased");
            return;
        }

        if (cache.length == 0) {
            await GetCache();
        }

        if (cache.notComplete) {
            sw.Stop();
            LogEnd(sw.ElapsedMilliseconds, $"Incomplete");
            return;
        }
        
        if (cache.allPerfects == cache.length)
        {
            rankText.text = "<color=#FFFFFF>P</color>";
            rankButton.color = new Color(1f, 0.686f, 0.0f, 1f);
            rankButton.sprite = rankOnP;
            if (cache.golds == cache.length) {
                buttonBg.color = new Color(1f, 0.686f, 0.0f, 1f);
                buttonBg.sprite = buttonOnP;
                progress.text = $"<color=#FFFFFF>{progress.text}</color>";
                sw.Stop();
                LogEnd(sw.ElapsedMilliseconds, $"GOLD");
                return;
            }
            else {
                sw.Stop();
                LogEnd(sw.ElapsedMilliseconds, $"PERFECT");
                return;
            }
        }
        else
        {
            int totalScore = cache.totalScore / cache.length;
            switch (totalScore)
            {
                case 1:
                    this.rankText.text = "<color=#4CFF00>C</color>";
                    break;
                case 2:
                    this.rankText.text = "<color=#FFD800>B</color>";
                    break;
                case 3:
                    this.rankText.text = "<color=#FF6A00>A</color>";
                    break;
                case 4:
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                    this.rankText.text = "<color=#FF0000>S</color>";
                    break;
                default:
                    this.rankText.text = "<color=#0094FF>D</color>";
                    break;
            }
            this.rankButton.color = Color.white;
            this.rankButton.sprite = this.originalRankSprite;
            sw.Stop();
            LogEnd(sw.ElapsedMilliseconds, $"{totalScore} score out of {cache.length} chapters");
        }
    }

    private void LogEnd(long time, string result) {
        LayerPlugin.Log.Log($"Loaded {name.ToUpper()} [difficulty: {selectButton.difficulty}] in {time}ms ({result})");
    }
}