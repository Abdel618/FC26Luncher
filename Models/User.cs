using Newtonsoft.Json;
using System;

namespace FC26Companion.Models
{
    public class User
    {
        [JsonProperty("user_id")]
        public Guid UserId { get; set; } = default!; // Guid is a struct, but JsonConvert might produce null if missing

        [JsonProperty("username")]
        public string Username { get; set; } = default!;

        [JsonProperty("password")] // Changed from "password_hash"
        public string Password { get; set; } = default!; // Changed from PasswordHash

        [JsonProperty("level")]
        public int Level { get; set; } = 0;

        [JsonProperty("xp")]
        public int Xp { get; set; } = 0;

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; } = default!; // DateTime is a struct, but JsonConvert might produce default if missing

        [JsonProperty("game_stats")]
        public GameStats GameStats { get; set; } = default!;
    }
}
