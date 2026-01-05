using EternalCore.Json.Interfaces;
using NeptuneEvo.EternalDev.Improvements.Enums;
using NeptuneEvo.Chars.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.Improvements.Configs
{
    public class ImprovementsConfig : IConfigJson
    {
        public static string Path => "improvements.json";

        /// <summary>
        /// Максимальное количество бустеров за раз
        /// </summary>
        [JsonProperty("max_boosters_per_time")]
        public int MaxBoostersPerTime { get; set; } = 2;

        /// <summary>
        /// Список всех настроек каждого предмета
        /// </summary>
        [JsonProperty("items")]
        public Dictionary<ItemId, BoosterItemConfig> Items { get; set; } = new Dictionary<ItemId, BoosterItemConfig>()
        {
            { ItemId.Spank, new BoosterItemConfig() {
                Type = ImprovementType.Neutral,
                Duration = 60,

                IsDrugAddiction = true,
                InstantHeal = 0,
                CooldownAfterHit = 5,
                Resist = 10,

                Scenario = new ItemScenarioConfig()
                {
                    Prop = 0,
                    AnimationDictionary = "amb@code_human_wander_smoking@male@idle_a",
                    AnimationName = "idle_a",
                    AnimationFlag = 49,
                    Duration = 3,
                }
            }},
            { ItemId.Medovuha, new BoosterItemConfig() {
                Type = ImprovementType.Illegal,
                Duration = 120,

                IsDrugAddiction = false,
                InstantHeal = 15,
                CooldownAfterHit = 0,
                Resist = 40,

                Scenario = new ItemScenarioConfig()
                {
                    Prop = 0,
                    AnimationDictionary = "amb@code_human_wander_smoking@male@idle_a",
                    AnimationName = "idle_a",
                    AnimationFlag = 49,
                    Duration = 3,
                }
            }},
            { ItemId.Analgetic, new BoosterItemConfig() {
                Type = ImprovementType.Legal,
                Duration = 120,

                IsDrugAddiction = false,
                InstantHeal = 25,
                CooldownAfterHit = 0,
                Resist = 25,

                Scenario = new ItemScenarioConfig()
                {
                    Prop = 0,
                    AnimationDictionary = "amb@code_human_wander_smoking@male@idle_a",
                    AnimationName = "idle_a",
                    AnimationFlag = 49,
                    Duration = 3,

                    Sound = new SoundScnerioConfig()
                    {
                        URL = "",
                        Delay = 0,
                    }
                }
            }},
        };
    }
}
