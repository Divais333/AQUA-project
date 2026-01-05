using EternalCore;
using GTANetworkAPI;
using NeptuneEvo.Character;
using NeptuneEvo.Chars;
using NeptuneEvo.Core;
using NeptuneEvo.Handles;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace NeptuneEvo.EternalDev.ChipTuning.Methods
{
    public class BuyHandling : Script
    {
        [CustomEvent("e-dev.chipTuning.buy_handling")]
        public void On(ExtPlayer player, string handlingName, decimal value, bool isRemove)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData is null) return;

                var vehicle = player.Vehicle as ExtVehicle;
                if (vehicle is null) return;

                var vehicleData = VehicleManager.GetVehicleToNumber(vehicle.NumberPlate);
                if (vehicleData is null) return;

                var vehiclePrice = VehiclePrice.Get(vehicleData.Model);

                var chipData = Controller.GetChipVehicleData(vehicleData.SqlId);
                if (chipData is null)
                    chipData = new Classes.ChipVehicleData()
                    {
                        VehicleId = vehicleData.SqlId,
                    };

                var product = Controller.Config.HandlingSettings.FirstOrDefault(x => x.HandlingParam == handlingName);
                if (product is null)
                    return;

                if (product.Name == "Высота подвески" || product.Name == "Ширина колесной базы")
                {
                    if (characterData.AdminLVL < 127) 
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Покупка данного тюнинга недоступна", 3000);
                        return;
                    }
                }

                if (isRemove && !chipData.Handlings.ContainsKey(handlingName))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У вас не установлена данная модификация", 3000);
                    return;
                }

                if (!product.Price.CanPay(player, vehiclePrice, isRemove, "Покупка чип-тюнинга"))
                    return;

                if (chipData.Handlings.ContainsKey(handlingName)) 
                    chipData.Handlings[handlingName] = value;
                else 
                    chipData.Handlings.TryAdd(handlingName, value);

                Controller.SaveOrCreate(chipData);
                Controller.ApplyVehicleData(vehicle, vehicleData.SqlId);

                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно установили {product.Name} на свое авто!", 3000);
            }
            catch (Exception ex) { ELib.Logger.Error(nameof(On), ex, nameof(BuyHandling)); }
        }
    }
}
