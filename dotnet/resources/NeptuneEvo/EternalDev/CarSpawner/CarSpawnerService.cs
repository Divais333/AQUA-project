using GTANetworkAPI;
using NeptuneEvo.Character;
using NeptuneEvo.Core;
using NeptuneEvo.EternalDev.CarSpawner.Configs;
using NeptuneEvo.EternalDev.CarSpawner.Constants;
using NeptuneEvo.EternalDev.CarSpawner.DTOs;
using NeptuneEvo.EternalDev.CarSpawner.Extensions;
using NeptuneEvo.EternalDev.CarSpawner.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Handles;
using NeptuneEvo.Organizations.Player;
using NeptuneEvo.Players;
using NeptuneEvo.VehicleData.LocalData.Models;
using NeptuneEvo.VehicleModel;
using Newtonsoft.Json;
using Redage.SDK;
using System.Collections.Concurrent;

namespace NeptuneEvo.EternalDev.CarSpawner
{
    public class CarSpawnerService
    {
        public static CarSpawnerService Instance { get; private set; } = new CarSpawnerService();
        public static CarSpawnerConfig Config { get; private set; } = new CarSpawnerConfig();

        public ConcurrentDictionary<int, ParkingLocationEntity> Parkings { get; set; } = new ConcurrentDictionary<int, ParkingLocationEntity>();

        public void Init()
        {
            foreach (var parkingLocationOptions in Config.Locations)
            {
                var entity = new ParkingLocationEntity(
                    id: Config.Locations.IndexOf(parkingLocationOptions),
                    options: parkingLocationOptions
                );

                if (Parkings.TryAdd(entity.Id, entity))
                    entity.Create();
            }
        }

        public void OpenMenu(ExtPlayer player)
        {
            if (!player.IsCharacterData() || !player.IsSessionData()) return;

            var vehicles = VehicleInfoDTO.GetVehiclesDTO(player);
            Trigger.ClientEvent(player, "e-dev.car-spawner.open", JsonConvert.SerializeObject(vehicles));
        }

        public void DeliverVehicle(ExtPlayer player, string locationType, string vehicleNumber, bool isAdmin = false)
        {
            var colShape = player.ColShapesData.Find(x => x.ColShapeId == Functions.ColShapeEnums.CarSpawner);
            var position = new ExtPosition(player.Position.X, player.Position.Y, player.Position.Z, player.Heading);

            ParkingLocationEntity parkingEntity = null;
            if (colShape != null && Parkings.TryGetValue(colShape.Index, out parkingEntity)) position = parkingEntity.GetRandomSpawnPosition();

            if (parkingEntity is null && !isAdmin) return;

            if (player.CharacterData.Money < Config.ServiceCost)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Недостаточно средств!", 3000);
                return;
            }

            bool CheckBaseConditions(ExtVehicle vehicle, string model)
            {
                if (vehicle != null && NAPI.Vehicle.GetVehicleDriver(vehicle) != null)
                {
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"В транспорте кто-то сидит!", 3000);
                    return false;
                }

                if (vehicle != null && vehicle.Position.DistanceTo(player.Position) < Config.MinDistanceForService)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Машина находится недалеко от парковки. Метка установлена на вашем GPS", 3000);
                    Trigger.ClientEvent(player, "createWaypoint", vehicle.Position.X, vehicle.Position.Y);
                    return false;
                }

                if (AirAutoRoom.isAirCar(model))
                {
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы не можете заспавнить здесь вертолет!", 3000);
                    return false;
                }

                return true;
            }

            ExtVehicle vehicle = null;
            switch (locationType)
            {
                case VehicleLocationType.PERSONAL:
                    if (!VehicleManager.canAccessByNumber(player, vehicleNumber)) return;

                    var vehicleData = VehicleManager.GetVehicleToNumber(vehicleNumber);
                    vehicle = VehicleData.LocalData.Repository.GetVehicleToNumber(VehicleAccess.Personal, vehicleNumber);
                    if (!CheckBaseConditions(vehicle, vehicleData.Model)) return;

                    if (vehicle != null) VehicleStreaming.DeleteVehicle(vehicle);

                    vehicle = VehicleStreaming.CreateVehicle(NAPI.Util.GetHashKey(vehicleData.Model), position.GetVector3(), (float)position.Heading, 0, 0, vehicleNumber, petrol: vehicleData.Fuel, acc: VehicleAccess.Personal, locked: true, dirt: vehicleData.Dirt);
                    VehicleManager.ApplyCustomization(vehicle);

                    vehicleData.Health = 1000;
                    break;
                case VehicleLocationType.RENT:
                    var rentData = player.SessionData.RentData;
                    if (rentData is null) return;

                    vehicle = rentData.Vehicle;
                    if (!CheckBaseConditions(vehicle, rentData.Model)) return;
                    break;
                case VehicleLocationType.FAMILY:
                    var organizationData = player.GetOrganizationData();
                    if (organizationData is null || !Organizations.Table.Vehicle.Repository.TrySpawn(player, vehicleNumber, position.GetVector3(), (float)position.Heading, out vehicle)) return;
                    break;
                case VehicleLocationType.FRACTION:
                    var fractionData = player.GetFractionData();
                    if (fractionData is null || !Fractions.Table.Vehicle.Repository.TrySpawn(player, vehicleNumber, position.GetVector3(), (float)position.Heading, out vehicle)) return;
                    break;
                default: return;
            }

            if (vehicle is null)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Ошибка вызова авто {vehicleNumber}", 3000);
                return;
            }

            VehicleStreaming.SetLockStatus(vehicle, false);
            position.Set(vehicle);
            vehicle.Repair();

            player.SetIntoVehicle(vehicle, 0);
            MoneySystem.Wallet.Change(player, -Config.ServiceCost);

            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно вызвали авто!", 3000);
            Trigger.ClientEvent(player, "e-dev.car-spawner.close");
        }
    }
}
