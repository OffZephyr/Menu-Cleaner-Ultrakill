using Newtonsoft.Json;

namespace UltrakillLayerConfigurator.Data.Layers;

public class MissionEntry {

    [JsonProperty("name")]
    public string Name = "";

    [JsonProperty("name_when_disabled")]
    public string DisabledName = "";

    [JsonProperty("level_number")]
    public int LevelNumber { get; set; }
    
    [JsonProperty("leaderboard_level")]
    public string LeaderboardLevel { get; set; }

    [JsonProperty("unlocked_thumbnail_path")]
    public string UnlockedThumbnailPath = "";

    [JsonProperty("locked_thumbnail_path")]
    public string LockedThumbnailPath = "";

    [JsonProperty("default_color")] 
    public float[] DefaultColor = { 0.0f, 0.0f, 0.0f, 0.35f };


    [JsonProperty("prank_color")]
    public float[] PrankColor = { 1.0f, 0.686f, 0.0f, 1.0f };

    [JsonProperty("force_off")]
    public bool ForceOff = false;
}