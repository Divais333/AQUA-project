using GTANetworkAPI;
using Newtonsoft.Json;
using System;

namespace NeptuneEvo.SoundSystem
{
    public class SoundModel
    {
        public string Id { get; set; }
        public string Url { get; set; }
        public bool Looped { get; set; }
        public int StartOffset { get; set; }
        public int Volume { get; set; } 
        public int Distance { get; set; }
        public bool IsPausing { get; set; }
        public string SoundType { get; set; }

        [JsonIgnore]
        public DateTime Start { get; set; } = DateTime.Now;
        [JsonIgnore]
        public Entity Entity { get; set; }
        [JsonIgnore]
        public EntityType EntityType { get; set; }
    }
}
