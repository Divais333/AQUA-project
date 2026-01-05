using Newtonsoft.Json;

namespace NeptuneEvo.EternalDev.Improvements.Configs
{
    public class ItemScenarioConfig
    {
        /// <summary>
        /// Проп
        /// </summary>
        [JsonProperty("prop")]
        public uint Prop { get; set; }

        /// <summary>
        /// Анимация
        /// </summary>
        [JsonProperty("animation_dictionary")]
        public string AnimationDictionary { get; set; }

        /// <summary>
        /// Анимация
        /// </summary>
        [JsonProperty("animation_name")]
        public string AnimationName { get; set; }

        /// <summary>
        /// Анимация
        /// </summary>
        [JsonProperty("animation_flag")]
        public int AnimationFlag { get; set; }

        /// <summary>
        /// Длительность сценария
        /// </summary>
        [JsonProperty("duration")]
        public int Duration { get; set; }

        /// <summary>
        /// Звук при эффекте
        /// </summary>
        [JsonProperty("sound")]
        public SoundScnerioConfig Sound { get; set; }
    }
}
