using Newtonsoft.Json;

namespace UltrakillLayerConfigurator.Data.Layers;

public class ChapterEntry {
    [JsonProperty("name")] public string Name { get; set; }

    [JsonProperty("name_when_disabled")] 
    public string DisabledName { get; set; }

    [JsonProperty("required_levels")] 
    public int RequiredLevels { get; set; }

    [JsonProperty("default_color")] 
    public float[] DefaultColor = { 1.0f, 1.0f, 1.0f, 1.0f };


    [JsonProperty("prank_color")]
    public float[] PrankColor = { 1.0f, 0.686f, 0.0f, 1.0f };

    [JsonProperty("hide_when_off")]
    public bool HideWhenOff = false;

    [JsonProperty("prime_levels")]
    public bool PrimeLevels = false;

    [JsonProperty("force_off")] public bool ForceOff = false;

    [JsonProperty("layers")]
    public List<LayerEntry> Layers { get; set; } = new();
}