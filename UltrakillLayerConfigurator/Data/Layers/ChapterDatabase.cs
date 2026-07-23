using Newtonsoft.Json;
using UnityEngine;

namespace UltrakillLayerConfigurator.Data.Layers;

public class ChapterDatabase
{
    [JsonProperty("chapters")]
    public List<ChapterEntry> Chapters { get; set; } = new();

    public static Color ToColor(float[] colors) {
        return new Color(colors[0], colors[1], colors[2], colors[3]);
    }
}