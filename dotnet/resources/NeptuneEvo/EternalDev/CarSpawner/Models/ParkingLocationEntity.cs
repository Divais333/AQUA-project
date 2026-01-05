using GTANetworkAPI;
using NeptuneEvo.EternalDev.CarSpawner.Configs;
using NeptuneEvo.EternalDev.CarSpawner.Extensions;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using System.Collections.Generic;

namespace NeptuneEvo.EternalDev.CarSpawner.Models
{
    public class ParkingLocationEntity
    {
        public int Id { get; set; }

        private ParkingLocationOptions _locationOptions { get; set; }

        public ExtPosition Position { get => _locationOptions.NpcPosition; }
        public List<ExtPosition> SpawnPositions { get => _locationOptions.Positions; }

        public ParkingLocationEntity(int id, ParkingLocationOptions options) 
        { 
            Id = id;
            _locationOptions = options;
        }

        public void Create()
        {
            var shape = CustomColShape.CreateCylinderColShape(Position.GetVector3(), 2.5f, 2, 0, ColShapeEnums.CarSpawner, Id);
            shape.OnEntityExitColShape += (s, e) => Trigger.ClientEvent((ExtPlayer)e, "e-dev.car-spawner.close");

            NAPI.Ped.CreatePed(NAPI.Util.GetHashKey(_locationOptions.NpcModel), Position.GetVector3(), (float)Position.Heading, false, true, true, true, 0);
            NAPI.Blip.CreateBlip(402, Position.GetVector3(), .85f, 4, "Вызов авто", 255, 0, true, 0, 0);
        }

        public ExtPosition GetRandomSpawnPosition() => SpawnPositions[Main.rnd.Next(SpawnPositions.Count)];
    }
}
