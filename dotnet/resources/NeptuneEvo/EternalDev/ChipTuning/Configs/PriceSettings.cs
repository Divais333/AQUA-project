using NeptuneEvo.Chars;
using NeptuneEvo.Core;
using NeptuneEvo.Handles;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.ChipTuning.Configs
{
    public class PriceSettings
    {
        [JsonProperty("cost")]
        public int Cost { get; set; }

        [JsonProperty("isDonate")]
        public bool IsDonate { get; set; }

        [JsonProperty("depends_vehicle")]
        public bool DependsVehicle { get; set; }

        [JsonProperty("required_vip_group")]
        public int RequiredVipGroup { get; set; }

        public PriceSettings(int cost, bool isDonate, bool dependsVehicle, int requiredVipGroup = 0)
        {
            Cost = cost;
            IsDonate = isDonate;
            DependsVehicle = dependsVehicle;
            RequiredVipGroup = requiredVipGroup;
        }

        public bool CanPay(ExtPlayer player, int vehiclePrice, bool isRemove, string message)
        {
            var accountData = player.AccountData;

            // Проверка VIP-статуса
            if (accountData.VipLvl < RequiredVipGroup) // Если текущий VIP-уровень ниже требуемого
            {
                var requiredVipName = Group.GroupNames[RequiredVipGroup];
                var currentVipName = accountData.VipLvl > 0 ? Group.GroupNames[accountData.VipLvl] : "Без VIP";
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter,
                    $"Для покупки требуется VIP-статус {requiredVipName}, ваш статус: {currentVipName}", 3000);
                return false;
            }

            // Расчёт стоимости
            var amount = Convert.ToInt32(Math.Truncate(Cost +
                (DependsVehicle ? vehiclePrice * Controller.Config.VehiclePriceMultiplayer : 1)) *
                (isRemove ? Controller.Config.RemoveHandlingPriceMultiplayer : 1));

            // Проверка средств
            if (IsDonate ? accountData.Aquacoins < amount : !MoneySystem.Wallet.Change(player, -amount))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У вас недостаточно средств", 3000);
                return false;
            }

            // Списание средств
            if (IsDonate)
                UpdateData.Aquacoins(player, -amount, message);

            return true;
        }
    }
}
