using UnityEngine;

namespace UltrakillLayerConfigurator.Data;

public class ChapterColorsEntry {
    public string name = "";
    public float[] prank_color = Array.Empty<float>();
    
    public Color GetPRankColor() {
        return new Color(prank_color[0], prank_color[1], prank_color[2], prank_color[3]);
    }
}