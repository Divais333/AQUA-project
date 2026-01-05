using NeptuneEvo.Core;
using NeptuneEvo.EternalDev.VehicleLivery.Extensions;
using NeptuneEvo.Handles;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NeptuneEvo.EternalDev.VehicleLivery.Classes
{
    public class VehicleLiveryData
    {
        public int Id { get; set; }
        public List<StickerPosition> Stickers { get; set; } = new List<StickerPosition>();

        public void UpdateVariables(ExtVehicle vehicle)
        {
            var vehicleData = VehicleManager.GetVehicleToNumber(vehicle.NumberPlate);
            if (vehicleData is null)
                return;

            vehicle.SetSharedData("e-dev.livery_name", $"vehicle_{vehicleData.SqlId}");
            vehicle.SetSharedData("e-dev.stickers", 
                JsonConvert.SerializeObject(Stickers.ConvertToDTO()));
        }
    }
}
