using Newtonsoft.Json;

namespace FC26Companion.Models
{
    public class GameStats
    {
        [JsonProperty("rank")]
        public string Rank { get; set; } = default!;

        [JsonProperty("points")]
        public int Points { get; set; } = 0;

        [JsonProperty("wins")]
        public int Wins { get; set; } = 0;

        [JsonProperty("losses")]
        public int Losses { get; set; } = 0;

        [JsonProperty("draws")]
        public int Draws { get; set; } = 0;

        [JsonProperty("total_matches")]
        public int TotalMatches { get; set; } = 0;

        [JsonProperty("win_rate")]
        public double WinRate { get; set; } = 0.0;

        [JsonProperty("best_rank")]
        public string BestRank { get; set; } = default!;

        [JsonProperty("current_streak")]
        public int CurrentStreak { get; set; } = 0;
    }
}
