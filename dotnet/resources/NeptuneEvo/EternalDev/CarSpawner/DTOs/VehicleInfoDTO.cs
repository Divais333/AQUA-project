using GTANetworkAPI;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core;
using NeptuneEvo.EternalDev.CarSpawner.Constants;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Handles;
using NeptuneEvo.Organizations.Player;
using NeptuneEvo.Players;
using NeptuneEvo.VehicleData.Models;
using NeptuneEvo.VehicleModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace NeptuneEvo.EternalDev.CarSpawner.DTOs
{
    public class VehicleInfoDTO
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("model")]
        public string Model { get; set; }

        [JsonProperty("plate")]
        public string Plate { get; set; }

        public static List<VehicleInfoDTO> GetVehiclesDTO(ExtPlayer player)
        {
            var vehicles = new List<VehicleInfoDTO>();

            var sessionData = player.GetSessionData();
            if (sessionData is null) return vehicles;

            var personalVehicles = VehicleManager.GetVehiclesCarNumberToPlayer(sessionData.Name);
            foreach (var plateNumber in personalVehicles)
            {
                var vehicleData = VehicleManager.GetVehicleToNumber(plateNumber);
                if (vehicleData is null || AirAutoRoom.isAirCar(vehicleData.Model)) continue;

                vehicles.Add(new VehicleInfoDTO()
                {
                    Type = VehicleLocationType.PERSONAL, 
                    Name = vMain.GetName(NAPI.Util.GetHashKey(vehicleData.Model)) ?? vehicleData.Model, 
                    Model = vehicleData.Model, 
                    Plate = plateNumber
                });
            }

            var rentData = sessionData.RentData;
            if (rentData != null && !AirAutoRoom.isAirCar(rentData.Model))
            {
                vehicles.Add(new VehicleInfoDTO
                {
                    Type = VehicleLocationType.RENT,
                    Name = vMain.GetName(NAPI.Util.GetHashKey(rentData.Model)) ?? rentData.Model,
                    Model = rentData.Model,
                    Plate = rentData.Number
                });
            }

            void CheckCarkeys(string location, string locationName)
            {
                if (!Chars.Repository.ItemsData.TryGetValue(location, out var locationsItems) || !locationsItems.TryGetValue(locationName, out var items)) return;
                
                foreach (var item in items.Values)
                {
                    if (item.ItemId != ItemId.CarKey) continue;

                    var vehicleData = VehicleManager.GetVehicleToAutoId(Convert.ToInt32(item.Data.Split("_")[0]));
                    if (vehicleData is null || personalVehicles.Contains(vehicleData.Number) || AirAutoRoom.isAirCar(vehicleData.Model)) continue;

                    vehicles.Add(new VehicleInfoDTO
                    {
                        Type = VehicleLocationType.PERSONAL,
                        Name = vMain.GetName(NAPI.Util.GetHashKey(vehicleData.Model)) ?? vehicleData.Model,
                        Model = vehicleData.Model,
                        Plate = vehicleData.Number
                    });
                }
            }

            CheckCarkeys($"char_{player.GetUUID()}", "inventory");

            var keyRing = Chars.Repository.isItem(player, "inventory", ItemId.KeyRing);
            if (keyRing != null) CheckCarkeys($"CarKey_{keyRing.Item.SqlId}", "CarKey");

            var organizationData = player.GetOrganizationData();
            if (organizationData != null)
            {
                foreach (var vehicleData in organizationData.Vehicles)
                {
                    if (AirAutoRoom.isAirCar(vehicleData.Value.model)) continue;

                    vehicles.Add(new VehicleInfoDTO
                    {
                        Type = VehicleLocationType.FAMILY,
                        Name = vMain.GetName(NAPI.Util.GetHashKey(vehicleData.Value.model)) ?? vehicleData.Value.model,
                        Model = vehicleData.Value.model,
                        Plate = vehicleData.Key
                    });
                }
            }

            var fractionData = player.GetFractionData();
            if (fractionData != null)
            {
                foreach (var vehicleData in fractionData.Vehicles)
                {
                    if (AirAutoRoom.isAirCar(vehicleData.Value.model)) continue;

                    vehicles.Add(new VehicleInfoDTO
                    {
                        Type = VehicleLocationType.FRACTION,
                        Name = vMain.GetName(NAPI.Util.GetHashKey(vehicleData.Value.model)) ?? vehicleData.Value.model,
                        Model = vehicleData.Value.model,
                        Plate = vehicleData.Key
                    });
                }
            }

            return vehicles;
        }
    }
}
