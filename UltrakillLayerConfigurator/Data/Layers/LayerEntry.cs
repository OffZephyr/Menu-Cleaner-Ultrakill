using Newtonsoft.Json;

namespace UltrakillLayerConfigurator.Data.Layers;

public class LayerEntry
{
    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("layer_number")]
    public int LayerNumber { get; set; }

    [JsonProperty("default_color")] 
    public float[] DefaultColor = { 0.0f, 0.0f, 0.0f, 0.35f };


    [JsonProperty("prank_color")]
    public float[] PrankColor = { 1.0f, 0.686f, 0.0f, 1.0f };

    [JsonProperty("missions")]
    public List<MissionEntry> Missions { get; set; } = new();

    [JsonProperty("secret_mission")]
    public MissionEntry SecretMission { get; set; }
}