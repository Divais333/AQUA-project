using GTANetworkAPI;
using NeptuneEvo.Handles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Linq;
using System.Data;
using Redage.SDK;
using MySqlConnector;
using System.Text.RegularExpressions;
using System.Threading;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Chars;
using NeptuneEvo.Fractions;
using NeptuneEvo.Functions;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using Database;
using LinqToDB;
using System.Threading.Tasks;
using Localization;
using NeptuneEvo.Fractions.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Players.Phone.Messages.Models;
using NeptuneEvo.VehicleData.Data;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.VehicleData.LocalData.Models;
using Newtonsoft.Json;
using GTANetworkMethods;
using NeptuneEvo.Database.Models;
using NeptuneEvo.MoneySystem;
using static LinqToDB.Reflection.Methods.LinqToDB;
using static LinqToDB.Sql;
using System.Numerics;
using System.Xml.Linq;
using System.Reflection;
using NeptuneEvo.Core;
using static NeptuneEvo.Na.Na;
using NeptuneEvo.Fractions.Table.Tasks.Models;
using System.Diagnostics;
using Google.Protobuf.WellKnownTypes;
using Newtonsoft.Json.Linq;


namespace NeptuneEvo.Na
{
    public class CraftingRecipe
    {
        public Dictionary<ItemId, int> ResultItems { get; set; }
        public Dictionary<ItemId, int> Ingredients { get; set; }
        public double CraftShance { get; set; }
        public int CraftTime { get; set; }

        

        public CraftingRecipe(Dictionary<ItemId, int> resultItems, Dictionary<ItemId, int> ingredients, double craftshance, int craftTime)
        {
            ResultItems = resultItems;
            Ingredients = ingredients;
            CraftShance = craftshance;
            CraftTime = craftTime;
        }
    }
    

    public class Na : Script
    {

        public static Dictionary<ItemId, CraftingRecipe> craftingRecipes = new Dictionary<ItemId, CraftingRecipe>();

        [ServerEvent(Event.ResourceStart)]
        public static void onResourceStart()
        {

            // Создаем рецепты крафта
            // Добавьте здесь другие рецепты
            
            //Console.WriteLine("loadddddddddddddddddddddddddddddddddddddddd1");
            //getCraftList();
        }

        public static void getCraftList(ExtPlayer player)
        {

            var fractionData = player.GetFractionData();

            craftingRecipes.Clear();

           
            // var CuponRB = Chars.Repository.isItem(player, "inventory", ItemId.Bag);
            // int countRB = (CuponRB == null) ? 0 : CuponRB.Item.Count;
            // if (countRB > 0)
            // {
            // Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText("Вы не можете открыть меню крафта пока на вас Рюкзак"), 5000);
            // return;
            // }

            // ItemId Bags1 = Chars.Repository.GetItemData(player, "accessories", 8).ItemId;
            // if (Bags1 == ItemId.Bag)
            // {
            // VehicleManager.WarpPlayerOutOfVehicle(player);
            // Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете открыть меню крафта пока на вас {Chars.Repository.ItemsInfo[Bags1].Name}.", 7000);
            // return;
            // }
            
            craftingRecipes.Add(ItemId.Cocaine, new CraftingRecipe(new Dictionary<ItemId, int> { { ItemId.Cocaine, 10 } }, new Dictionary<ItemId, int> { { ItemId.Analgetic, 1 } }, 1, 8));
            craftingRecipes.Add(ItemId.Analgin, new CraftingRecipe(new Dictionary<ItemId, int> { { ItemId.Analgin, 1 } }, new Dictionary<ItemId, int> { { ItemId.Analgetic, 4 }, { ItemId.Cocaine, 5 } }, 1, 8));
            craftingRecipes.Add(ItemId.Ibyprofen, new CraftingRecipe(new Dictionary<ItemId, int> { { ItemId.Ibyprofen, 15 } }, new Dictionary<ItemId, int> { { ItemId.Cocaine, 10 }, { ItemId.Analgetic, 8 } },  1, 8));
            craftingRecipes.Add(ItemId.HeavySniperMk2, new CraftingRecipe(new Dictionary<ItemId, int> { { ItemId.HeavySniperMk2, 1 } }, new Dictionary<ItemId, int> { { ItemId.HeavySniperMk2, 1 }, { ItemId.Clipsniper, 1 }, { ItemId.Sniperscope, 1 }, { ItemId.Sniperbarrel, 1 }, { ItemId.CleaningKit, 1 } },  1, 8));           
               

            List<Dictionary<ItemId, int>> resultItemsList = craftingRecipes.Values.Select(recipe => recipe.ResultItems).ToList();
            List<object> resultItemsArray = new List<object>();
            foreach (var resultItem in resultItemsList)
            {
                foreach (var item in resultItem)
                {
                    resultItemsArray.Add(new { Item = item.Key, Count = item.Value });
                }
            }
            //Console.WriteLine("=======================================craftList:");
            foreach (var item in resultItemsArray)
            {
                var itemObj = (dynamic)item;
                //Console.WriteLine($"Item: {itemObj.Item}, Count: {itemObj.Count}");
            }
            Trigger.ClientEvent(player, "loadStupidInfo", resultItemsArray);
            GetMoreInfoInfo(player, 0);
        }

        [CustomEvent("server.gta5devcraft.getinfo")]
        public static void GetMoreInfoInfo(ExtPlayer player, int index)
        {
            CraftingRecipe CraftingRecipe = craftingRecipes.ElementAtOrDefault(index).Value;

            // Проверяем, что данные первого крафта не равны null
            if (CraftingRecipe != null)
            {
                List<object> ingredientsList = new List<object>();
                foreach (var ingredient in CraftingRecipe.Ingredients)
                {
                    ingredientsList.Add(new { Item = ingredient.Key, Count = ingredient.Value });
                }

                Trigger.ClientEvent(player, "loadMoreInfoInfo", GetFirstResultItemKeyName(CraftingRecipe), ingredientsList, CraftingRecipe.CraftShance, CraftingRecipe.CraftTime);
                // Отправляем данные первого крафта клиенту
            }
        }

        public static ItemId GetFirstResultItemKeyName(CraftingRecipe recipe)
        {
            if (recipe.ResultItems != null && recipe.ResultItems.Count > 0)
            {
                ItemId firstKey = recipe.ResultItems.Keys.FirstOrDefault();
                return firstKey; // Возвращаем название первого ключа
            }
            return ItemId.Debug; // Возвращаем null, если словарь пуст
        }

        [CustomEvent("server.gta5devcraft.startcraft")]
        public static void checkCraft(ExtPlayer player, int itemId, int value, bool info)
        {
            ItemId itemToCraft = (ItemId)System.Enum.Parse(typeof(ItemId), itemId.ToString());

            if (craftingRecipes.ContainsKey(itemToCraft))
            {
                CraftingRecipe recipe = craftingRecipes[itemToCraft];
                //Console.WriteLine($"Рецепт крафта для {itemToCraft}:");
                foreach (var ingredient in recipe.Ingredients)
                {
                    //Console.WriteLine($"- {ingredient.Value} шт. {ingredient.Key}");
                }
                //Console.WriteLine($"Время крафта: {recipe.CraftTime} секунд");
                //Console.WriteLine("Результаты крафта:");
                foreach (var resultItem in recipe.ResultItems)
                {
                    Console.WriteLine($"- {resultItem.Value} шт. {resultItem.Key}");
                }
                StartCraft(player, itemToCraft, value, info);
            }
            else
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Рецепт крафта для {itemToCraft} не найден.", 3000);
                //Console.WriteLine($"Рецепт крафта для {itemToCraft} не найден.");
            }
        }

        public static void StartCraft(ExtPlayer player, ItemId itemToCraft, int value, bool info)
        {
            CraftingRecipe recipe = craftingRecipes[itemToCraft];

            foreach (var ingredient in recipe.Ingredients)
            {
                int count = getCountInv(player, ingredient.Key);
                if (count < ingredient.Value * value)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Недостаточно ресурсов", 3000);
                    return;
                }
            }

            foreach (var resultItem in recipe.ResultItems)
            {
                int var = Chars.Repository.isFreeSlots(player, resultItem.Key, resultItem.Value * value);
                Console.WriteLine($"====================================================={var}");
                if (var > 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInventory), 3000);
                    return;
                }
            }

            if (info == false)
            {
                foreach (var ingredient in recipe.Ingredients)
                {
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Забираем ресурсы", 3000);
                    removeItemCount(player, ingredient.Key, ingredient.Value * value);
                }

                Random random = new Random();
                double rnd = random.NextDouble();
                //Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"рандом {rnd}", 3000);

                if (rnd < recipe.CraftShance)
                {
                    foreach (var resultItem in recipe.ResultItems)
                    {
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы успешно скрафтили предмет ", 3000);
                        addCraftedItemToInv(player, resultItem.Key, resultItem.Value * value);
                    }
                }
                else
                {
                    Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Увы вам не удалось скрафтить предмет", 3000);
                }
            }
            else
            {
                Trigger.ClientEvent(player, "clien.gta5devcraft.allowcraft", itemToCraft, recipe.CraftTime, value);
            }
        }

        public static void addCraftedItemToInv(ExtPlayer player, ItemId item, int count)
        {
            if (item == ItemId.HeavySniperMk2)
                {
                    Chars.Repository.AddNewItem(player, $"char_{player.CharacterData.UUID}", "inventory", item, count, "ARMY56789_100_5");
                    return;
                }
                
            Chars.Repository.AddNewItem(player, $"char_{player.CharacterData.UUID}", "inventory", item, count);
        }

        public static int getCountInv(ExtPlayer player, ItemId item)
        {
            int count = Chars.Repository.getCountItem($"char_{player.CharacterData.UUID}", item, bagsToggled: false);
            return count;
        }


        public static void removeItemCount(ExtPlayer player, ItemId item, int count)
        {
            Chars.Repository.Remove(player, $"char_{player.CharacterData.UUID}", "inventory", item, count);
        }
    }
}
