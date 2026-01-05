using EternalCore;
using GTANetworkAPI;
using GTANetworkMethods;
using NeptuneEvo.Chars;
using NeptuneEvo.Core;
using NeptuneEvo.EternalDev.VehicleLivery.Classes;
using NeptuneEvo.EternalDev.VehicleLivery.Configs;
using NeptuneEvo.EternalDev.VehicleLivery.Enums;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace NeptuneEvo.EternalDev.VehicleLivery
{
    public class Manager : Script
    {
        public static LiveryConfig Config = ELib.JsonReader.Read<LiveryConfig>(LiveryConfig.Path);

        public static List<ServicePoint> Services = new List<ServicePoint>();
        public static ConcurrentDictionary<int, VehicleLiveryData> VehicleLiveries = new ConcurrentDictionary<int, VehicleLiveryData>();

        [ServerEvent(Event.ResourceStart)]
        public static void OnStart()
        {
            for (int index = 0; index < Config.Positions.Length; index++)
            {
                var servicePoint = new ServicePoint(index, Config.Positions[index]);
                Services.Add(servicePoint);

                servicePoint.GTAElements();
            }

            var data = MySQL.QueryRead("SELECT * FROM `e-dev_liveries`");
            if (data != null && data.Rows.Count != 0)
            {
                foreach (DataRow row in data.Rows)
                {
                    var id = Convert.ToInt32(row["id"]);
                    var stickers = JsonConvert.DeserializeObject<List<StickerPosition>>(row["stickers"].ToString());

                    var vehicleLiveryData = new VehicleLiveryData()
                    {
                        Id = id,
                        Stickers = stickers,
                    };

                    VehicleLiveries.TryAdd(id, vehicleLiveryData);
                }
            }

            ELib.Logger.Done($"Loaded {VehicleLiveries.Count} vehicle liveries");
        }

        public static bool GetVehicleLiveryData(int vehicleId, out VehicleLiveryData vehicleLiveryData)
            => VehicleLiveries.TryGetValue(vehicleId, out vehicleLiveryData);

        public static void UpdateVehicleVariable(ExtVehicle vehicle)
        {
            var vehicleData = VehicleManager.GetVehicleToNumber(vehicle.NumberPlate);
            if (vehicleData is null || vehicle.VehicleLocalData.Access != VehicleData.LocalData.Models.VehicleAccess.Personal)
                return;

            if (!GetVehicleLiveryData(vehicleData.SqlId, out var vehicleLiveryData))
                return;

            vehicleLiveryData.UpdateVariables(vehicle);
        }

        [Interaction(ColShapeEnums.LiveryService)]
        public static void OnInteraction(ExtPlayer player, int id)
        {
            var servicePoint = Services.Find(x => x.Id == id);
            if (servicePoint is null) return;

            servicePoint.Interaction(player);
        }

        [CustomEvent("e-dev.vehicleLivery.buy")]
        public static void OnBuy(ExtPlayer player, int id, string stickerPositionJson)
        {


            void Reject()
            {
                Trigger.ClientEvent(player, "e-dev.vehicleLivery.reject.buy", false);
            }

            var vehicle = player.Vehicle as ExtVehicle;
            if (vehicle is null)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы должны находится в авто!", 3000);
                Reject();
                return;
            }

            var vehicleData = VehicleManager.GetVehicleToNumber(vehicle.NumberPlate);
            if (vehicleData is null || vehicle.VehicleLocalData.Access != VehicleData.LocalData.Models.VehicleAccess.Personal || vehicleData.Holder != player.GetName())
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Это не ваше личное авто!", 3000);
                Reject();
                return;
            }

            var stickerData = Config.Stickers.FirstOrDefault(x => x.Id == id);
            if (stickerData is null)
            {
                Reject();
                return;
            }

            if (!TryPay(player, stickerData.Cost, stickerData.PaymentType, pay: false))
            {
                Reject();
                return;
            }

            VehicleLiveryData liveryData = null;
            var isCreate = false;
            if (!GetVehicleLiveryData(vehicleData.SqlId, out liveryData))
            {
                isCreate = true;
                liveryData = new VehicleLiveryData() { Id = vehicleData.SqlId };
                VehicleLiveries.TryAdd(liveryData.Id, liveryData);
            }

            var stickerPosition = JsonConvert.DeserializeObject<StickerPosition>(stickerPositionJson);
            stickerPosition.Id = id;

            liveryData.Stickers.Add(stickerPosition);
            TryPay(player, stickerData.Cost, stickerData.PaymentType, pay: true);

            if (!isCreate)
            {
                MySQL.Query($"UPDATE `e-dev_liveries` SET `stickers`='{JsonConvert.SerializeObject(liveryData.Stickers)}' WHERE `id`={liveryData.Id}");
                VehicleLiveries.TryAdd(liveryData.Id, liveryData);
            }
            else
            {
                MySQL.Query($"INSERT INTO `e-dev_liveries` (`id`, `stickers`) VALUES({liveryData.Id}, '{JsonConvert.SerializeObject(liveryData.Stickers)}')");
            }

            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно нанесли стикер на авто!", 3000);
            Trigger.ClientEvent(player, "e-dev.vehicleLivery.reject.buy", true);
            UpdateVehicleVariable(vehicle);
        }

        [CustomEvent("e-dev.vehicleLivery.close")]
        public static void OnClose(ExtPlayer player)
        {
            var vehicle = player.Vehicle;

            var position = player.CharacterData.ExteriorPos;
            if (vehicle != null)
                vehicle.Position = position;

            player.CharacterData.ExteriorPos = new Vector3();
            Trigger.ClientEvent(player, "e-dev.vehicleLivery.close");

            if (vehicle != null)
                UpdateVehicleVariable(vehicle as ExtVehicle);
        }

        [CustomEvent("e-dev.vehicleLivery.remove_layer")]
        public static void RemoveLayer(ExtPlayer player, int index)
        {
            var vehicle = player.Vehicle as ExtVehicle;
            if (vehicle is null)
                return;

            var vehicleData = VehicleManager.GetVehicleToNumber(vehicle.NumberPlate);
            if (vehicleData is null || vehicle.VehicleLocalData.Access != VehicleData.LocalData.Models.VehicleAccess.Personal 
                || vehicleData.Holder != player.GetName() || !GetVehicleLiveryData(vehicleData.SqlId, out var vehicleLiveryData))
                return;

            var sticker = vehicleLiveryData.Stickers.ElementAt(index);
            if (sticker is null)
                return;

            vehicleLiveryData.Stickers.RemoveAt(index);
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно сняли стикер!", 3000);
            UpdateVehicleVariable(vehicle);

            Trigger.ClientEvent(player, "e-dev.vehicleLivery.reject.remove_layer", index);
        }

        public static bool TryPay(ExtPlayer player, int cost, PaymentType paymentType, bool notify = true, bool pay = false)
        {
            switch (paymentType)
            {
                case PaymentType.RedBucks:
                    if (player.AccountData.RedBucks < cost)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Недостаточно RedBucks", 3000);
                        return false;
                    }

                    if (pay)
                        UpdateData.RedBucks(player, -cost, "Оплата стикеров");
                    return true;
                  case PaymentType.Aquacoins:
                    if (player.AccountData.Aquacoins < cost)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Недостаточно Aquacoins", 3000);
                        return false;
                    }

                    if (pay)
                        UpdateData.Aquacoins(player, -cost, "Оплата стикеров");
                    return true;    
                case PaymentType.Cash:
                    if (player.CharacterData.Money < cost)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Недостаточно RedBucks", 3000);
                        return false;
                    }

                    if (pay)
                        MoneySystem.Wallet.Change(player, -cost);
                    return true;
            }

            return false;
        }
    }
}
