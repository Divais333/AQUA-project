using NeptuneEvo.EternalDev.CarSpawner.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace NeptuneEvo.EternalDev.CarSpawner.Configs
{
    public class ParkingLocationOptions
    {
        [JsonProperty("positions")]
        public List<ExtPosition> Positions { get; set; } = new List<ExtPosition>();

        [JsonProperty("npc-position")]
        public ExtPosition NpcPosition { get; set; }

        [JsonProperty("npc-model")]
        public string NpcModel { get; set; }

        public ParkingLocationOptions(ExtPosition npcPosition, string npcModel, List<ExtPosition> positions)
        {
            NpcPosition = npcPosition;
            NpcModel = npcModel;
            Positions = positions;
        }   
    }
}
