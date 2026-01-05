using EternalCore.Json.Interfaces;
using NeptuneEvo.EternalDev.CarSpawner.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace NeptuneEvo.EternalDev.CarSpawner.Configs
{
    public class CarSpawnerConfig : IConfigJson
    {
        public static string Path => "car-spawner.json";

        /// <summary>
        /// Стоимость вызова авто
        /// </summary>
        [JsonProperty("service-cost")]
        public int ServiceCost { get; set; } = 1_000;

        /// <summary>
        /// Минимальная дистанция до авто, чтобы можно было вызвать к себе
        /// </summary>
        [JsonProperty("min-distance-for-service")]
        public int MinDistanceForService { get; set; } = 65;

        /// <summary>
        /// Список локаций
        /// </summary>
        [JsonProperty("locations")]
        public List<ParkingLocationOptions> Locations { get; set; } = new List<ParkingLocationOptions>()
        {
            new ParkingLocationOptions(npcPosition: new ExtPosition(-346.81076, -817.1189, 31.556623, heading: 147), npcModel: "s_m_y_airworker", positions: new List<ExtPosition>()
            {
                new ExtPosition(-357.22397, -759.96136, 34.032417, heading: -86),
                new ExtPosition(-357.1538, -756.8168, 34.03295, heading: -86),
            })
        };
    }
}
