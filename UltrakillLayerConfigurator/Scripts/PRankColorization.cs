using UltrakillLayerConfigurator.Data;
using UnityEngine;
using UnityEngine.UI;

namespace UltrakillLayerConfigurator.Scripts;

[DefaultExecutionOrder(5000)]
public class PRankColorization : MonoBehaviour {
    
    public Image Background;
    public Image Rank;
    
    public Color BackgroundColor = Color.clear;
    public Color RankColor = Color.clear;
    
    public Color NormalBackgroundColor = JsonReader.DefaultNormalColor;
    public Color UnrankColor = JsonReader.DefaultNormalColor;

    public bool CanRecolorBackground = false;
    public bool CanRecolorRank = false;
    
    private void OnEnable() {
        _ = Recolor();
    }

    private async Task Recolor() {
        await Task.Delay(10);
        if (Background) {
            Background.color = CanRecolorBackground ? BackgroundColor : NormalBackgroundColor;
        }
        if (Rank) {
            Rank.color = CanRecolorRank ? RankColor : UnrankColor;
        }
    }
}