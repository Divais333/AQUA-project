using NeptuneEvo.EternalDev.Improvements.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.Improvements.Configs
{
    public class BoosterItemConfig
    {
        /// <summary>
        /// Тип бустера
        /// </summary>
        [JsonProperty("type")]
        public ImprovementType Type { get; set; }
        
        /// <summary>
        /// Добавляет ли наркотической зависимости или нет
        /// </summary>
        [JsonProperty("is_drug_addiction")]
        public bool IsDrugAddiction { get; set; }

        /// <summary>
        /// Время ожидания после попдания
        /// </summary>
        [JsonProperty("cooldown_after_hit")]
        public int CooldownAfterHit { get; set; }

        /// <summary>
        /// Значение резиста
        /// </summary>
        [JsonProperty("resist")]
        public int Resist { get; set; }

        /// <summary>
        /// Длительность эффекта
        /// </summary>
        [JsonProperty("duration")]
        public int Duration { get; set; }

        /// <summary>
        /// Моментальное ХП
        /// </summary>
        [JsonProperty("instant_heal")]
        public int InstantHeal { get; set; }

        /// <summary>
        /// Сценарий при использовании предмета
        /// </summary>
        [JsonProperty("scenario")]
        public ItemScenarioConfig Scenario { get; set; }
    }
}
