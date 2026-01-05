using Database;
using GTANetworkAPI;
using LinqToDB;
using NeptuneEvo.Character;
using NeptuneEvo.Database.Models;
using NeptuneEvo.Handles;
using NeptuneEvo.VehicleModel.Carmarket.Models;
using Redage.SDK;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NeptuneEvo.VehicleModel.Carmarket
{
    public class CarmarketManager : Script
    {
        private static readonly nLog Log = new nLog("CarMarket Manager");
        private static ConcurrentDictionary<int, CarMarket> _markets = new ConcurrentDictionary<int, CarMarket>();

        // Время, на которое устанавливается авто по стандарту
        public static readonly int DefaultTime = 24 * 60;

        // Минимальная цена на авто
        public static readonly int MinPrice = 1000;

        public static CarMarket GetDefaultMarket()
        {
            return _markets.Values.FirstOrDefault(); // Предполагаем, что _markets содержит единственный рынок
        }

        [ServerEvent(Event.ResourceStart)]
        public static void OnStart()
        {
            try
            {
                var market = new CarMarket(1, new MarketPosition(-1596.0847, -872.455, 9.893801, -125), new List<MarketPosition>()
                {
                    new MarketPosition(-1714.0248, -895.9003, 7.8199615, -40),
                    new MarketPosition(-1708.9423, -899.3239, 7.831884, -40),
                    new MarketPosition(-1704.8151, -904.0951, 7.7953434, -40),
                    new MarketPosition(-1699.7534, -907.366, 7.8208427, -40),
                    new MarketPosition(-1695.0245, -911.51904, 7.819477, -40),
                    new MarketPosition(-1690.8645, -915.94867, 7.799274, -40),
                    new MarketPosition(-1685.5675, -919.4288, 7.8240604, -40),
                    new MarketPosition(-1679.5968, -924.6667, 7.8214583, -40),
                    new MarketPosition(-1674.7635, -928.50244, 7.829613, -40),
                    new MarketPosition(-1669.8894, -932.17676, 7.847896, -40),
                    new MarketPosition(-1644.5101, -935.53723, 8.257763, -40),
                    new MarketPosition(-1649.6672, -932.1201, 8.234556, -40),
                    new MarketPosition(-1653.9182, -927.88116, 8.244892, -40),
                    new MarketPosition(-1658.5349, -923.94916, 8.243118, -40),
                    new MarketPosition(-1663.7688, -920.21844, 8.226429, -40),
                    new MarketPosition(-1668.2075, -916.2143, 8.230201, -40),
                    new MarketPosition(-1672.9125, -912.0499, 8.233839, -40),
                    new MarketPosition(-1676.4288, -908.9289, 8.234022, -40),
                    new MarketPosition(-1681.3792, -905.0246, 8.226416, -40),
                    new MarketPosition(-1685.8717, -900.3921, 8.241705, -40),
                    new MarketPosition(-1690.9357, -897.1853, 8.2176895, -40),
                    new MarketPosition(-1695.0358, -892.8193, 8.23374, -40),
                    new MarketPosition(-1700.063, -888.8366, 8.226246, -40),
                    new MarketPosition(-1704.713, -884.7883, 8.22801, -40),
                    new MarketPosition(-1692.122, -869.999, 8.598392, -40),
                    new MarketPosition(-1687.3942, -874.2944, 8.597158, -40),
                    new MarketPosition(-1682.7953, -878.27765, 8.596792, -40),
                    new MarketPosition(-1677.9604, -881.97986, 8.603326, -40),
                    new MarketPosition(-1673.3339, -885.97565, 8.603094, -40),
                    new MarketPosition(-1668.7076, -889.7402, 8.606346, -40),
                    new MarketPosition(-1663.75, -893.80615, 8.609517, -40),
                    new MarketPosition(-1660.172, -896.7971, 8.610447, -40),
                    new MarketPosition(-1655.5118, -901.1544, 8.605994, -40),
                    new MarketPosition(-1651.1515, -905.1322, 8.603404, -40),
                    new MarketPosition(-1645.8315, -908.9039, 8.616003, -40),
                    new MarketPosition(-1641.3955, -913.2813, 8.6101265, -40),
                    new MarketPosition(-1636.8749, -917.1053, 8.61245, -40),
                    new MarketPosition(-1632.1353, -920.7169, 8.6184635, -40),
                    new MarketPosition(-1618.8279, -905.3689, 8.973212, -40),
                    new MarketPosition(-1623.8442, -901.8422, 8.961459, -40),
                    new MarketPosition(-1628.6681, -898.0352, 8.956637, -40),
                    new MarketPosition(-1633.2269, -893.6228, 8.964443, -40),
                    new MarketPosition(-1637.6509, -889.5842, 8.967059, -40),
                    new MarketPosition(-1642.5989, -886.10925, 8.956269, -40),
                    new MarketPosition(-1646.7635, -881.40356, 8.971608, -40),
                    new MarketPosition(-1650.7992, -878.9174, 8.958418, -40),
                    new MarketPosition(-1655.754, -875.094, 8.952364, -40),
                    new MarketPosition(-1659.8837, -870.29144, 8.969482, -40),
                    new MarketPosition(-1664.4774, -866.26514, 8.970512, -40),
                    new MarketPosition(-1669.3041, -862.45917, 8.966791, -40),
                    new MarketPosition(-1673.9636, -858.21356, 8.968806, -40),
                    new MarketPosition(-1678.7482, -854.3446, 8.963841, -40),
                    new MarketPosition(-1603.1553, -886.67206, 9.580291, -40),
                    new MarketPosition(-1607.1125, -882.0566, 9.568003, -40),
                    new MarketPosition(-1612.1499, -878.3095, 9.606513, -40),
                    new MarketPosition(-1616.2554, -873.7489, 9.629282, -40),
                    new MarketPosition(-1621.2806, -870.4597, 9.606049, -40),
                    new MarketPosition(-1627.957, -863.9934, 9.628685, -40),
                    new MarketPosition(-1634.2561, -859.2453, 9.613368, -40),
                    new MarketPosition(-1638.8522, -855.0679, 9.60797, -40),
                    new MarketPosition(-1643.4796, -851.12775, 9.559904, -40),
                    new MarketPosition(-1648.5619, -847.0849, 9.501099, -40),
                    new MarketPosition(-1652.7686, -843.0106, 9.575856, -40),
                });
                market.Load();
            }
            catch(Exception ex) { Log.Write("OnStart: " + ex.ToString()); }
        }

                [Command("occupiedpositions")]
        public static void GetOccupiedPositions(ExtPlayer player)
        {
            try
            {
                // Получаем рынок, к которому игрок обращается (например, по ID рынка)
                var market = GetCarMarket(1); // Пример для рынка с ID 1
                if (market == null)
                {
                    player.SendChatMessage("Рынок не найден.");
                    return;
                }

                // Проверяем, есть ли занятые позиции
                if (market.occupiedPositions.Count == 0)
                {
                    player.SendChatMessage("Нет занятых маркеров.");
                    return;
                }

                // Выводим занятые маркеры
                player.SendChatMessage("Занятые маркеры:");
                foreach (var position in market.occupiedPositions)
                {
                    Console.WriteLine($"Pos: X: {position.X}, Y: {position.Y}, Z: {position.Z}, Heading: {position.Heading}");
                    player.SendChatMessage($"Позиция: X: {position.X}, Y: {position.Y}, Z: {position.Z}, Heading: {position.Heading}");
                }
            }
            catch (Exception ex)
            {
                Log.Write("GetOccupiedPositions: " + ex.ToString());
                player.SendChatMessage("Произошла ошибка при выполнении команды.");
            }
        }
        

        public static void AddMarket(CarMarket market)
        {
            _markets.TryAdd(market.Id, market);
        }

        public static CarMarket GetCarMarket(int id)
        {
            _markets.TryGetValue(id, out CarMarket market);
            return market;
        }

        public static void OnEveryMinute()
        {
            _markets.Values.ToList().ForEach(market => market.OnEveryMinute());
        }

        public static void OnSaving()
        {
            _markets.Values.ToList().ForEach(market => market.Save());
        }

        public static void SellVehicle(ExtPlayer player, string itemindex1, string itemindex2, int priceValItems, string textitems, int type)
        {
            try
            {
                string numberPlate = player.GetData<string>("_carmarket.numberPlate");

                // Получаем рынок из данных игрока, если его нет, используем дефолтный рынок
                CarMarket market = player.GetData<CarMarket>("_carmarket.rent") ?? CarmarketManager.GetDefaultMarket();

                if (market is null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Нет доступного рынка для продажи.", 3000);
                    return;
                }

                var vehicles = NeptuneEvo.Core.VehicleManager.GetVehiclesCarNumberToPlayer(player.Name);

                // Проверяем, владеет ли игрок текущей машиной
                if (!vehicles.Contains(itemindex2))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не владеете этой машиной.", 3000);
                    return;
                }

                if (priceValItems < CarmarketManager.MinPrice)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Минимальная сумма - {CarmarketManager.MinPrice}$", 3000);
                    return;
                }

                market.SetVehicle(player, itemindex1, itemindex2, priceValItems, textitems, type);
            }
            catch (Exception ex)
            {
                Log.Write("SellVehicle: " + ex.ToString());
            }
        }



        [CustomEvent("server.marketplace.sell.car")]
        public static void marketplacesellcar(ExtPlayer player, string itemindex1, string itemindex2, int priceValItems, string textitems, int type)
        {
            try  
            {
                
             //   Console.WriteLine($"{itemindex1}{itemindex2}{priceValItems}{textitems}{type}");
                //string locationName = $"Marketplace_{player.GetUUID()}";
                // List<InventoryItemData> items = GetInventoryItems(locationName);
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                var number = characterData.Sim;

                // Получаем предмет из указанного слота
                //   var itemToRemove = items.FirstOrDefault(item => item.Index == slotId);

             //   MoneySystem.Wallet.Change(player, -10000); // total price добавить
                player.SetData("_carmarket.numberPlate", itemindex2); // ТОЛЬКО ЭТООООООООООООООООО

                DateTime removalTime = DateTime.Now;



                // Добавляем системное сообщение игроку
                // Players.Phone.Messages.Repository.AddSystemMessage(player, (int)NeptuneEvo.Players.Phone.Messages.Models.DefaultNumber.Warehouse,
                //     $"Автомобиль {itemindex1} с номерами {itemindex2} был выставлен на маркет плейс, цена которую вы указали: {priceValItems}, коментарий к объявлению {textitems}, выставили объевление на {type} часов, дата выставления: {removalTime}.",
                //     removalTime);

                // string formattedTime = removalTime.ToString("dd.MM.yyyy HH:mm");

                // // Подключаемся к базе данных и сохраняем информацию о предмете на маркетплейсе
                // await using var db = new ServerBD("MainDB");
                // int itemSqlID = await db.InsertWithInt32IdentityAsync(new MarketPlace_Sell
                // {
                //     uuid = player.GetUUID(),
                //     type = "Car",
                //     itemid = 220,  // Используем числовой идентификатор предмета
                //     coment = textitems,
                //     itemdata = itemindex1,  // Не изменяем itemToRemove.Data
                //     timeads = type,  // Используем строковое представление времени
                //     price = priceValItems,
                //     isActive = true,
                //     count = 1,
                //     simseller = characterData.Sim,
                //     nameseller = player.Name,
                //     selltime = formattedTime,
                //     isGender = false,
                //     is_deactivatetime = true,
                //     Likeme = false,
                //     carnumber = itemindex2,
                //     Tuning = "00000"
                // });

                SellVehicle(player, itemindex1, itemindex2, priceValItems, textitems, type);

            }
            catch (Exception e)
            {
                // Логируем ошибку, если она возникает
                Log.Write($"RemoveItemBySlotId Exception: {e}");
            }
        }

        public static async void marketplacesellcar1(ExtPlayer player, string itemindex1, string itemindex2, int priceValItems, string textitems, int type)
        {
            try  
            {
                
             //   Console.WriteLine($"{itemindex1}{itemindex2}{priceValItems}{textitems}{type}");
                //string locationName = $"Marketplace_{player.GetUUID()}";
                // List<InventoryItemData> items = GetInventoryItems(locationName);
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                var number = characterData.Sim;

                // Получаем предмет из указанного слота
                //   var itemToRemove = items.FirstOrDefault(item => item.Index == slotId);

                MoneySystem.Wallet.Change(player, -10000); // total price добавить
              //  player.SetData("_carmarket.numberPlate", itemindex2); // ТОЛЬКО ЭТООООООООООООООООО

                DateTime removalTime = DateTime.Now;



                // Добавляем системное сообщение игроку
                Players.Phone.Messages.Repository.AddSystemMessage(player, (int)NeptuneEvo.Players.Phone.Messages.Models.DefaultNumber.Warehouse,
                    $"Автомобиль {itemindex1} с номерами {itemindex2} был выставлен на маркет плейс, цена которую вы указали: {priceValItems}, коментарий к объявлению {textitems}, выставили объевление на {type} часов, дата выставления: {removalTime}.",
                    removalTime);

                string formattedTime = removalTime.ToString("dd.MM.yyyy HH:mm");

                // Подключаемся к базе данных и сохраняем информацию о предмете на маркетплейсе
                await using var db = new ServerBD("MainDB");
                int itemSqlID = await db.InsertWithInt32IdentityAsync(new MarketPlace_Sell
                {
                    uuid = player.GetUUID(),
                    type = "Car",
                    itemid = 220,  // Используем числовой идентификатор предмета
                    coment = textitems,
                    itemdata = itemindex1,  // Не изменяем itemToRemove.Data
                    timeads = type,  // Используем строковое представление времени
                    price = priceValItems,
                    isActive = true,
                    count = 1,
                    simseller = characterData.Sim,
                    nameseller = player.Name,
                    selltime = formattedTime,
                    isGender = false,
                    is_deactivatetime = true,
                    Likeme = false,
                    carnumber = itemindex2,
                    Tuning = "00000"
                });

                // SellVehicle(player, itemindex1, itemindex2, priceValItems, textitems, type);

            }
            catch (Exception e)
            {
                // Логируем ошибку, если она возникает
                Log.Write($"RemoveItemBySlotId Exception: {e}");
            }
        }

        //  public static void SellVehicle2(ExtPlayer player, string itemindex1, string itemindex2, int priceValItems, string textitems, int type)
        // {     
        //     SellVehicle(player, itemindex1, itemindex2, priceValItems, textitems, type);
        // }

[CustomEvent("Carmarket.Buy")]
public static void OnEventBuy(ExtPlayer player, int marketId, string number)
{
    try
    {
        var market = GetCarMarket(marketId);
        if (market is null) return;

        var vehicle = market.GetVehicle(number);
        if (vehicle is null) return;

        NAPI.Task.Run(() =>
        {
            var playerName = player.Name; // Получаем имя игрока в основном потоке

            var vehiclesCount = NeptuneEvo.Core.VehicleManager.GetVehiclesCarCountToPlayer(playerName);

            if (vehiclesCount >= Houses.GarageManager.MaxGarageCars)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter,
                    $"У Вас максимальное кол-во машин", 3000);
                Trigger.ClientEvent(player, "Carmarket.Close");
                return;
            }

            var house = Houses.HouseManager.GetHouse(player, true);
            if (house != null &&
                vehiclesCount >= Houses.GarageManager
                .GarageTypes[Houses.GarageManager.Garages[house.GarageID].Type].MaxCars)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter,
                    $"У Вас максимальное кол-во машин, которое поддерживает Ваше место жительства.", 3000);
                Trigger.ClientEvent(player, "Carmarket.Close");
                return;
            }
        });


        //  Проверка на то, что игрок не покупает своё авто
        // if (player.GetName() == vehicle.Holder)
        // {
        //     Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Это ваше авто!", 3000);
        //     return;
        // }

        // Совершение покупки автомобиля
        vehicle.BuyAuto(player);

        // Освобождение позиции на рынке
        market.occupiedPositions.Remove(vehicle.Position);

        // Выполнение покупки автомобиля игроком
        NAPI.Task.Run(() =>
        {
            NeptuneEvo.Chars.Repository.BuyItemCar(player, number);
        });

        // Закрытие интерфейса автосалона
        Trigger.ClientEvent(player, "Carmarket.Close");
    }
    catch (Exception ex) 
    { 
        Log.Write("OnEventBuy: " + ex.ToString()); 
    }
}


      [CustomEvent("Carmarket.Back")]
    public static void OnEventBack(ExtPlayer player, int marketId, string number)
    {
        try
        {
            var market = GetCarMarket(marketId);
            if (market is null) return;

            var vehicle = market.GetVehicle(number);
            if (vehicle is null) return;

            if (player.GetName() != vehicle.Holder) return;

            // Возвращаем автомобиль владельцу
            vehicle.BackAuto();

            // Освобождаем позицию
            market.occupiedPositions.Remove(vehicle.Position);

            // Удаляем автомобиль с авторынка
            market.Vehicles.Remove(vehicle);

            // Удаляем автомобиль из базы данных
        //  MySQL.Query($"DELETE FROM `carmarket` WHERE `number` = '{number}'");

            // Возвращаем автомобиль игроку
            NAPI.Task.Run(() =>
            {
                NeptuneEvo.Chars.Repository.BuyItemCar(player, number, 1);
            });

            Trigger.ClientEvent(player, "Carmarket.Close");

            // Уведомляем игрока
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Ваш автомобиль {number} был успешно возвращён с авторынка.", 3000);
        }
        catch (Exception ex) 
        { 
            Log.Write("OnEventBack: " + ex.ToString()); 
        }
    }


        public static Vector3 GetOffsetPosition(Vector3 pos, float angle, float dist)
        {
            angle = angle * 0.0174533f;

            pos.Y = pos.Y + dist * (float)Math.Sin(angle);
            pos.X = pos.X + dist * (float)Math.Cos(angle);
            return pos;
        }
    }
}
