using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.Improvements.Configs
{
    public class SoundScnerioConfig
    {
        /// <summary>
        /// URL
        /// </summary>
        [JsonProperty("url")]
        public string URL { get; set; } = string.Empty;

        /// <summary>
        /// Время ожидания перед отправкой
        /// </summary>
        [JsonProperty("delay")]
        public int Delay { get; set; } = 0;
    }
}
