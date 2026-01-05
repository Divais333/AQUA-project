using Localization;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Handles;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using System.Linq;

namespace NeptuneEvo.Events.Christmas.Shop.Classes
{
    public class ExChangeItem
{
    private static readonly nLog Log = new nLog(nameof(ExChangeItem));

    public string Name { get; set; }
    public ItemId ItemId { get; set; }
    public int Count { get; set; }
    public string Type { get; set; } // Поле для хранения вариации

    public string Date { get; set; } // Добавьте это поле

    [JsonIgnore]
    public Dictionary<ItemId, int> NeedItems = new Dictionary<ItemId, int>();

    public Dictionary<string, int> NeedItemsUI = new Dictionary<string, int>();

        public ExChangeItem(ItemId itemId, int count, Dictionary<ItemId, int> needItems, string type, string date)
        {
            ItemId = itemId;
            Count = count;
            NeedItems = needItems;
            Type = type; // Инициализируйте поле type
            Date = date; // Инициализация поля `Date`
            Name = Chars.Repository.ItemsInfo[ItemId].Name;
            NeedItemsUI = NeedItems.ToDictionary(x => Chars.Repository.ItemsInfo[x.Key].Name, x => x.Value);
        }


        private static readonly List<string> AllowedBags = new List<string>
        {
            "184_0_True",
            "184_1_True",
            "184_2_True",
            "184_3_True",
            "184_4_True",
            "184_5_True",
            "195_0_True",
            "185_22_True",
            "185_16_True",
            "185_8_True",
            "186_21_True",
            "200_0_True",
            "200_1_True",
            "200_2_True",
            "200_3_True",
            "200_4_True",
            "200_5_True",
            "195_1_True",
            "195_2_True",
            "195_3_True",
            "195_4_True",
            "195_5_True",
            "202_0_True",
            "202_1_True",
            "202_2_True",
            "202_3_True",
            "202_4_True",
            "203_0_True",
            "203_1_True",
            "203_2_True",
            "204_0_True",
            "204_1_True",
            "204_2_True",
            "204_3_True",
            "204_4_True",
            "204_5_True",
            "204_6_True",
        };


        public void Buy(ExtPlayer player, ExChangeItem item)
        {
            try
            {
                if (!IsHaveNeedItems(player))
                {
                  //  Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас недостаточно предметов для крафта!", 3000);
                    return;
                }

                // Добавление предмета с датой
                if (Chars.Repository.AddNewItem(player, $"char_{player.CharacterData.UUID}", "inventory", item.ItemId, item.Count, $"{item.Date}_True") == -1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);
                    return;
                }

                RemoveItems(player);
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы получили {Chars.Repository.ItemsInfo[item.ItemId].Name} x{item.Count} с датой {item.Date}!", 3000);
            }
            catch (Exception ex)
            {
                Log.Write("Buy: " + ex.ToString());
            }
        }



        public bool IsHaveNeedItems(ExtPlayer player)
        {
            foreach (var needItem in NeedItems)
            {
                var items = Chars.Repository.GetItemsByLocation($"char_{player.CharacterData.UUID}", "inventory", needItem.Key);

                int totalCount = 0;
                foreach (var item in items)
                {
                    Log.Write($"Item Data: ItemId={item.ItemId}, Data={item.Data}, Count={item.Count}");

                    // Проверка на тип предмета Bag
                    if (item.ItemId == ItemId.Bag)
                    {
                        if (!AllowedBags.Contains(item.Data))
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Данный рюкзак не подходит для обмена!", 3000);
                            return false;
                        }
                    }

                    totalCount += item.Count < 1 ? 1 : item.Count;

                    // Если уже набрано достаточно предметов, можно прервать цикл
                    if (totalCount >= needItem.Value)
                    {
                        break;
                    }
                }

                if (totalCount < needItem.Value)
                {
                    return false;
                }
            }
            return true;
        }



        public void RemoveItems(ExtPlayer player)
        {
            foreach (var needItem in NeedItems)
            {
                Chars.Repository.Remove(player, $"char_{player.CharacterData.UUID}", "inventory", needItem.Key, needItem.Value);
            }
        }
    }
}
