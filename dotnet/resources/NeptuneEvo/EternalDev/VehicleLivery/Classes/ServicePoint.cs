using GTANetworkAPI;
using NeptuneEvo.Core;
using NeptuneEvo.EternalDev.VehicleLivery.Configs;
using NeptuneEvo.EternalDev.VehicleLivery.Extensions;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.VehicleLivery.Classes
{
    public class ServicePoint
    {
        public int Id { get; set; }
        public ServicePosition Position { get; set; }

        public ServicePoint(int id, ServicePosition position)
        {
            Id = id;
            Position = position;
        }

        public void GTAElements()
        {
            CustomColShape.CreateCylinderColShape(Position.Position, 5, 3, 0, ColShapeEnums.LiveryService, Id);
            NAPI.Blip.CreateBlip(77, Position.Position, 1f, 4, "Ливреи", 255, 0, true, 0, 0);
        }

        public void Interaction(ExtPlayer player)
        {
            var vehicle = player.Vehicle as ExtVehicle;
            if (vehicle is null)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы должны находится в авто!", 3000);
                return;
            }

            var vehicleData = VehicleManager.GetVehicleToNumber(vehicle.NumberPlate);
            if (vehicleData is null || vehicle.VehicleLocalData.Access != VehicleData.LocalData.Models.VehicleAccess.Personal || vehicleData.Holder != player.GetName())
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Это не ваше личное авто!", 3000);
                return;
            }

            VehicleLiveryData liveryData = null;
            if (!Manager.GetVehicleLiveryData(vehicleData.SqlId, out liveryData))
                liveryData = new VehicleLiveryData() { Id = vehicleData.SqlId };

            player.CharacterData.ExteriorPos = Position.Position;

            NAPI.Entity.SetEntityPosition(vehicle, Position.Position);
            NAPI.Entity.SetEntityRotation(vehicle, new Vector3(0, 0, Position.Heading));

            Trigger.ClientEvent(player, "e-dev.vehicleLivery.open", JsonConvert.SerializeObject(liveryData.Stickers.ConvertToDTO()));
        }
    }
}
