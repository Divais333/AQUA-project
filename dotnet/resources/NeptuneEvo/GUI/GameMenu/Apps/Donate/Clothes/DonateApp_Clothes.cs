using Database;
using LinqToDB;
using NeptuneEvo.Accounts;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Database.Models;
using NeptuneEvo.GUI.GameMenu.Apps.Donate.Clothes.Classes;
using NeptuneEvo.GUI.GameMenu.Apps.Donate.Clothes.Data;
using NeptuneEvo.GUI.GameMenu.Classes;
using NeptuneEvo.Handles;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NeptuneEvo.GUI.GameMenu.Apps.Donate.Clothes
{
    public class DonateApp_Clothes : IGameMenuApp
    {
        private static readonly nLog Log = new nLog(nameof(DonateApp_Clothes));
        public static ConcurrentDictionary<int, ClothesDonateData> Clothes = new ConcurrentDictionary<int, ClothesDonateData>();

        public void Initialize()
        {
            using var db = new ConfigBD("ConfigDB");
            var clothesDonate = db.ClothesDonate.ToList();

            clothesDonate.ForEach(x => {
                if (Clothes.ContainsKey(x.Id))
                {
                    Log.Write($"Config ClothesDonate already has id - {x.Id}");
                    return;
                }

                Clothes.TryAdd(x.Id, new ClothesDonateData()
                {
                    Rarity = (ClothesDonateRarity)x.Rarity,
                    ItemId = (ItemId)x.ItemId,
                    Name = x.Name,
                    Description = x.Description,
                    Variation = x.Variation,
                    Textures = JsonConvert.DeserializeObject<List<int>>(x.Textures),
                    Price = x.Price,
                    Gender = x.Gender
                });
            });

            Settings.Save("clothes_donate", Clothes);
        }

        public static void OnEvent(ExtPlayer player, int id, int textureId)
        {
            try
            {
                var accountData = player.GetAccountData();
                if (accountData is null) return;

                if (!Clothes.TryGetValue(id, out ClothesDonateData clothesData))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Не найдена одежда с номером #{id}", 3000);
                    return;
                }

                if (!clothesData.Textures.Contains(textureId))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Не найден стиль одежді ", 3000);
                    return;
                }

                if (accountData.Aquacoins < clothesData.Price)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Недостаточно AquaCoins!", 3000);
                    return;
                }

                accountData.Aquacoins -= (int)clothesData.Price;
                Trigger.ClientEvent(player, "client::playermenu:update", "AquaCoins", accountData.Aquacoins);

                int slotId = Chars.Repository.AddNewItem(player, $"char_{player.GetUUID()}", "inventory", clothesData.ItemId, 1, $"{clothesData.Variation}_{textureId}_{clothesData.Gender.ToString()}");
                if (slotId == -1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У вас недостаточно места в инвентаре", 3000);
                    return;
                }

                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы купили одежду!", 3000);
            }
            catch(Exception ex) { Log.Write("OnEvent: " + ex.ToString()); }
        }
    }
}
