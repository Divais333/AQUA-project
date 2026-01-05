using GTANetworkAPI;
using Localization;
using NeptuneEvo.Character;
using NeptuneEvo.Core;
using NeptuneEvo.Fractions;
using NeptuneEvo.Fractions.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using NeptuneEvo.Organizations.Player;
using NeptuneEvo.Players;
using NeptuneEvo.Players.Phone.Messages.Models;
using NeptuneEvo.Players.Popup.List.Models;
using NeptuneEvo.Table.Models;
using NeptuneEvo.VehicleData.LocalData.Models;
using NeptuneEvo.VehicleData.Models;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.X509;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Timers;

namespace NeptuneEvo.VehicleModel.Carmarket.Models
{
    public class CarMarket
    {
        private static readonly nLog Log = new nLog("CarMarket");

        public int Id { get; set; }
        public List<CarmarketVehicle> Vehicles { get; set; } = new List<CarmarketVehicle>();


    
private static Timer _teleportTimer;

 private static Timer syncTimer;


    // Метод для инициализации таймера
//     public void StartTeleportTimer()
//     {

//         _teleportTimer = new Timer(5000);

        
//         // Назначаем метод TeleportVehiclesToPositions для вызова по таймеру
//         _teleportTimer.Elapsed += (sender, e) => TeleportVehiclesToPositions();
        
//         // Включаем таймер
//         _teleportTimer.AutoReset = true; // Повторный запуск
//         _teleportTimer.Enabled = true;


//     }

// [CustomEvent("console.logs")]
// public void TeleportVehiclesToPositions1()
// {
//     Console.WriteLine("1");
// }











        public List<MarketPosition> VehiclePositions { get; set; } = new List<MarketPosition>();
        public MarketPosition MarketPosition { get; set; }

        public CarMarket(int id, MarketPosition position, List<MarketPosition> positions)
        {
            Id = id;
            MarketPosition = position;
            VehiclePositions = positions;

            GTAElements();
        }

        // Список для хранения занятых позиций
        public List<MarketPosition> occupiedPositions = new List<MarketPosition>();


public void LogCarmarketVehicles()
{
    Log.Write("=== Выгрузка информации о транспортных средствах на рынке ===");

    foreach (var vehicle in Vehicles)
    {
        Log.Write($"Market ID: {vehicle.MarketId}, " +
                  $"Model: {vehicle.Model}, " +
                  $"Number: {vehicle.Number}, " +
                  $"Holder: {vehicle.Holder}, " +
                  $"Health: {vehicle.Health}, " +
                  $"Fuel: {vehicle.Fuel}, " +
                  $"Price: {vehicle.Price}, " +
                  $"Time: {vehicle.Time}");

        Log.Write($"Position: X = {vehicle.Position.X}, Y = {vehicle.Position.Y}, Z = {vehicle.Position.Z}");

        // Логирование компонентов кастомизации (если есть)
        if (vehicle.Components != null)
        {
            Log.Write("Component : " + vehicle.Components.ToString());
        }
        else
        {
            Log.Write("Component not found");
        }
    }

    Log.Write("=== Выгрузка завершена ===");
}




    public void ReloadVehicles()
        {
        // Удаление всех автомобилей
        foreach (var vehicle in Vehicles)
        {
            vehicle.Delete1();
        }
        
        // Очищаем списки
      //  Vehicles.Clear();
     //   occupiedPositions.Clear();

        // Заново загружаем автомобили
        Reload();
    }

        public void Load()
        {
            try
            {
                var data = MySQL.QueryRead($"SELECT * FROM `carmarket` WHERE `marketid`={Id}");
                if (data != null && data.Rows.Count != 0)
                {
                    foreach (DataRow row in data.Rows)
                    {
                        var vehicle = new CarmarketVehicle()
                        {
                            MarketId = Convert.ToInt32(row["marketid"]),
                            Components = JsonConvert.DeserializeObject<VehicleCustomization>(row["components"].ToString()),
                            Holder = Convert.ToString(row["holder"]),
                            Number = Convert.ToString(row["number"]),
                            Model = Convert.ToString(row["model"]),
                            Fuel = Convert.ToInt32(row["fuel"]),
                            Health = Convert.ToInt32(row["health"]),
                            Price = Convert.ToInt32(row["price"]),
                            Time = Convert.ToInt32(row["time"]),
                            Position = JsonConvert.DeserializeObject<MarketPosition>(row["position"].ToString()),
                        };

                        // Добавляем позицию в список занятых
                        occupiedPositions.Add(vehicle.Position);
                        Vehicles.Add(vehicle);

                        vehicle.Set();
                    }
                }

                CarmarketManager.AddMarket(this);

                // StartTeleportTimer();
            }
            catch (Exception ex) { Log.Write("Load: " + ex.ToString()); }
        }

       public void Reload()
{
    try
    {
        // Очищаем существующие позиции и автомобили
        // foreach (var vehicle in Vehicles)
        // {
        //     vehicle.Delete();
        // }

        // Vehicles.Clear();
        // occupiedPositions.Clear();

        // Загружаем данные из базы
        var data = MySQL.QueryRead($"SELECT * FROM `carmarket` WHERE `marketid`={Id}");
        if (data != null && data.Rows.Count != 0)
        {
            foreach (DataRow row in data.Rows)
            {
                var vehicle = new CarmarketVehicle()
                {
                    MarketId = Convert.ToInt32(row["marketid"]),
                    Components = JsonConvert.DeserializeObject<VehicleCustomization>(row["components"].ToString()),
                    Holder = Convert.ToString(row["holder"]),
                    Number = Convert.ToString(row["number"]),
                    Model = Convert.ToString(row["model"]),
                    Fuel = Convert.ToInt32(row["fuel"]),
                    Health = Convert.ToInt32(row["health"]),
                    Price = Convert.ToInt32(row["price"]),
                    Time = Convert.ToInt32(row["time"]),
                    Position = JsonConvert.DeserializeObject<MarketPosition>(row["position"].ToString())
                };

                // Добавляем позицию в список занятых
                occupiedPositions.Add(vehicle.Position);
                Vehicles.Add(vehicle);

                vehicle.SetVehicleOnly(); // Создаем только машину
            }
        }

        CarmarketManager.AddMarket(this);
    }
    catch (Exception ex) { Log.Write("Reload: " + ex.ToString()); }
}


        private ExtColShape _colShape { get; set; }
        private Ped _ped { get; set; }
        private Blip _blip { get; set; }

        private void GTAElements()
        {
            try
            {
            //    _colShape = CustomColShape.CreateCylinderColShape(MarketPosition.GetVector3(), 2, 2, 0, ColShapeEnums.CarmarketRent);
             //   _colShape.OnEntityEnterColShape += (s, e) =>
            //    {
             //       e.SetData("_carmarket.rent", this);
             //   };
            //    _colShape.OnEntityExitColShape += (s, e) =>
            //    {
              //      e.ResetData("_carmarket.rent");
             //   };

               // _ped = NAPI.Ped.CreatePed((uint)PedHash.Airhostess01SFY, MarketPosition.GetVector3(), MarketPosition.Heading, false, true, true, true, 0);
                _blip = NAPI.Blip.CreateBlip(641, MarketPosition.GetVector3(), .9f, 4, "Авторынок", 255, 0, true, 0, 0);
            }
            catch(Exception ex) { Log.Write("GTAElements: " + ex.ToString()); }
        }


        public void SetVehicle(ExtPlayer player, string itemindex1, string itemindex2, int priceValItems, string textitems, int type)
        {
            try
            {
                var vehicleData = VehicleManager.GetVehicleToNumber(itemindex2);
                if (vehicleData is null) return;

                // Проверяем, достаточно ли мест на рынке
                // if (Vehicles.Count >= VehiclePositions.Count)
                // {
                //     Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"На рынке нет места!", 3000);
                //     return;
                // }

                // Определяем список свободных позиций
                var freePositions = VehiclePositions.Except(occupiedPositions).ToList();

                if (freePositions.Count == 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Нет свободных позиций на рынке!", 3000);
                    return;
                }

                // Берем первую свободную позицию
                MarketPosition position = freePositions.First();


                var vehicleMarket = new CarmarketVehicle()
                {
                    MarketId = Id,
                    Components = vehicleData.Components,
                    Holder = vehicleData.Holder,
                    Number = vehicleData.Number,
                    Model = vehicleData.Model,
                    Fuel = vehicleData.Fuel,
                    Health = vehicleData.Health,
                    Position = position,
                    Time = CarmarketManager.DefaultTime,
                    Price = priceValItems,
                };
                Vehicles.Add(vehicleMarket);

                // Добавляем машину в базу данных
                MySQL.Query($"INSERT INTO `carmarket` (`marketid`,`number`,`holder`,`model`,`components`,`position`,`health`,`fuel`,`time`,`price`) VALUES({Id},'{vehicleMarket.Number}', '{vehicleMarket.Holder}', '{vehicleMarket.Model}'," +
                            $"'{JsonConvert.SerializeObject(vehicleMarket.Components)}', '{JsonConvert.SerializeObject(vehicleMarket.Position)}', {vehicleMarket.Health}, {vehicleMarket.Fuel}, {vehicleMarket.Time}, {vehicleMarket.Price})");

                // Обновляем список занятых позиций
                occupiedPositions.Add(position);

                vehicleMarket.Set();
                VehicleManager.Remove(itemindex2);

                Players.Phone.Messages.Repository.AddSystemMessage(player, (int)DefaultNumber.Informer, $"Вы установили транспорт {vMain.GetName(NAPI.Util.GetHashKey(vehicleData.Model))} на авторынок за {vehicleMarket.Price}$", DateTime.Now);
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы установили ваше авто {itemindex2} на рынок. Ваше место - {VehiclePositions.IndexOf(position) + 1}", 3000);


                CarmarketManager.marketplacesellcar1(player, itemindex1, itemindex2, priceValItems, textitems, type);
                
            }
            catch (Exception ex) { Log.Write("SetVehicle: " + ex.ToString()); }
        }




        public void OnEveryMinute()
        {
            try
            {
                Vehicles.ToList().ForEach(veh => veh.OnEveryMinute());
            }
            catch(Exception ex) { Log.Write("OnEveryMinute: " + ex.ToString()); }
        }

        public void Save()
        {
            try
            {
                Vehicles.ToList().ForEach(veh => veh.Save());
            }
            catch(Exception ex) { Log.Write("Save: " + ex.ToString()); }
        }

        public CarmarketVehicle GetVehicle(string number)
        {
            return Vehicles.ToList().Find(x => x.Number == number);
        }

        public static Vehicle GetClosestVehicle(ExtPlayer player, float distance)
        {
            Vehicle closestVehicle = null;
            float closestDistance = float.MaxValue;

            foreach (Vehicle vehicle in NAPI.Pools.GetAllVehicles())
            {
                float distanceToVehicle = player.Position.DistanceTo(vehicle.Position);
                if (distanceToVehicle < closestDistance && distanceToVehicle <= distance)
                {
                    closestVehicle = vehicle;
                    closestDistance = distanceToVehicle;
                }
            }

            return closestVehicle;
        }


        public static void playerOutCar2(ExtPlayer player, ExtPlayer target)
        {
            {
                try
                {
                    Log.Write($"playerOutCar2 called with player: {player.Name}, target: {target.Name}");
                    var frameList = new FrameListData();

                    frameList.Header = "Пассажиры в транспорте";
                    frameList.Callback = OnCallbackFrame2Correct;

                    // Получите ближайшее транспортное средство к игроку
                    var vehicle = GetClosestVehicle(player, 5);

                    

                    // Получите всех пассажиров в транспортном средстве
                    var passengers = vehicle.Occupants;
                    if (passengers.Count == 0)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"В транспортном средстве нет пассажиров", 3000);
                        return;
                    }

                    foreach (var passenger in passengers)
                    {
                        if (passenger is ExtPlayer extPassenger)
                        {
                            frameList.List.Add(new ListData($"{extPassenger.Name} (# {extPassenger.GetUUID()})", extPassenger.GetUUID()));
                        }
                    }

                    Players.Popup.List.Repository.Open(player, frameList);
                }
                catch (Exception ex) { Log.Write("OnInteraction: " + ex.ToString()); }
            }
        }

        public static void OnCallbackFrame2Correct(ExtPlayer player, object idObject)
        {
            try
            {
                var vehicle = CarMarket.GetClosestVehicle(player, 5);

                if (vehicle == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Рядом с вами нет транспортного средства", 3000);
                    return;
                }

                // Проверьте, является ли idObject типом int
                if (idObject is int id)
                {
                    var targetPlayer = Main.GetPlayerByUUID(id);

                    // Проверьте, не равен ли targetPlayer null
                    if (targetPlayer != null)
                    {
                        // Проверьте, не пытается ли игрок поместить самого себя в машину
                        if (player == targetPlayer)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете выкинуть сами себя", 3000);
                            return;
                        }              

                        // Проверьте, находится ли целевой игрок в машине
                        if (!targetPlayer.IsInVehicle)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Игрок не в машине", 3000);
                            return;
                        }

                        // Проверьте, находится ли игрок в той же машине, что и целевой игрок
                        if (player.IsInVehicle)
                        {
                            if (player.Vehicle == targetPlayer.Vehicle && targetPlayer.VehicleSeat == (int)VehicleSeat.Driver)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Нельзя выкинуть водителя", 3000);
                                return;
                            }
                            else if (player.Vehicle != targetPlayer.Vehicle)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Нельзя выкинуть человека, сидя в другой машине.", 3000);
                                return;
                            }
                        }

                        // Выполните действия
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы выкинули игрока ({targetPlayer.Value}) из машины", 3000);
                        Notify.Send(targetPlayer, NotifyType.Warning, NotifyPosition.BottomCenter, $"Игрок ({player.Value}) Выкинул Вас из машины", 3000);
                        VehicleManager.WarpPlayerOutOfVehicle(targetPlayer);
                        Commands.RPChat("sme", player, " вытащил {name} из машины", targetPlayer);
                    }
                    else
                    {
                        Log.Write("OnCallbackFrame2Correct: targetPlayer is null");
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Игрок с ID {id} не найден", 3000);
                    }
                }
                else
                {
                    // Обработайте случай, когда idObject не является типом int
                    Log.Write("OnCallbackFrame2Correct: idObject is not an int");
                }
            }
            catch (Exception ex) { Log.Write("OnCallbackFrame2Correct: " + ex.ToString()); }
        }


        public static void OnCallbackFrame3Correct(ExtPlayer player, object idObject)
        {
            try
            {
                if (!player.IsFractionAccess(RankToAccess.InCar, false) && !player.IsOrganizationAccess(RankToAccess.InCar)) return;

                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                var vehicle = CarMarket.GetClosestVehicle(player, 5);

                if (vehicle == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Рядом с вами нет транспортного средства", 3000);
                    return;
                }

                // Проверьте, является ли idObject типом int
                if (idObject is int id)
                {
                    var targetPlayer = Main.GetPlayerByUUID(id);

                    // Проверьте, не равен ли targetPlayer null
                    if (targetPlayer != null)
                    {
                        // Проверьте, не пытается ли игрок поместить самого себя в машину
                        if (player == targetPlayer)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете поместить сами себя в машину", 3000);
                            return;
                        }

                        // Проверьте, находится ли целевой игрок в пределах 5 единиц от игрока
                        if (player.Position.DistanceTo(targetPlayer.Position) > 5)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.PlayerTooFar), 3000);
                            return;
                        }

                        // Проверьте, находится ли целевой игрок в наручниках
                        var targetSessionData = targetPlayer.GetSessionData();
                        if (targetSessionData == null || !targetSessionData.CuffedData.Cuffed)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Игрок должен быть в наручниках", 3000);
                            return;
                        }

                        // Проверьте, не ведут ли целевого игрока за собой
                        if (targetSessionData.Following != null && targetSessionData.Following != player)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Человека ведут за собой", 3000);
                            return;
                        }

                        /*
                        if (!sessionData.WorkData.OnDuty && Manager.FractionTypes[player.GetFractionId()] == FractionsType.Gov)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WorkDayNotStarted), 3000);
                            return;
                        }*/


                        else FractionCommands.unFollow(player, targetPlayer);

                        // Проверьте, есть ли свободные места в машине
                        List<int> emptySlots = new List<int>
                        {
                            (int)VehicleSeat.LeftRear,
                            (int)VehicleSeat.RightFront,
                            (int)VehicleSeat.Driver
                        };
                        foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                        {
                            if (!foreachPlayer.IsCharacterData() || !foreachPlayer.IsInVehicle || foreachPlayer.Vehicle != vehicle) continue;
                            if (emptySlots.Contains(foreachPlayer.VehicleSeat)) emptySlots.Remove(foreachPlayer.VehicleSeat);
                        }
                        if (emptySlots.Count == 0)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoSpaceInCar), 3000);
                            return;
                        }

                        // Выполните действия
                        targetPlayer.SetIntoVehicle(vehicle, emptySlots[0]);
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы поместили игрока ({targetPlayer.Value}) в машину", 3000);
                        Notify.Send(targetPlayer, NotifyType.Warning, NotifyPosition.BottomCenter, $"Игрок ({player.Value}) поместил Вас в машину", 3000);
                        Commands.RPChat("sme", player, " поместил {name} в машину", targetPlayer);
                    }
                    else
                    {
                        Log.Write("OnCallbackFrame3Correct: targetPlayer is null");
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Игрок с ID {id} не найден", 3000);
                    }
                }
                else
                {
                    // Обработайте случай, когда idObject не является типом int
                    Log.Write("OnCallbackFrame3Correct: idObject is not an int");
                }
            }
            catch (Exception ex) { Log.Write("OnCallbackFrame3Correct: " + ex.ToString()); }
        }




        [Interaction(ColShapeEnums.CarmarketRent)]
        public static void OnInteraction(ExtPlayer player)
        {
            try
            {
                var frameList = new FrameListData();

                frameList.Header = "Ваш транспорт";
                frameList.Callback = OnCallbackFrame;

                var vehicles = VehicleManager.GetVehiclesCarNumberToPlayer(player.GetName()).ToList();
                if (vehicles.Count == 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У вас нет личного транспорта", 3000);
                    return;
                }

                foreach (var number in vehicles)
                {
                    var vehicleData = VehicleManager.GetVehicleToNumber(number);
                    if (vehicleData != null)
                    {
                        frameList.List.Add(new ListData($"{vMain.GetName(NAPI.Util.GetHashKey(vehicleData.Model))} - {vehicleData.Number}", vehicleData.Number));
                    }
                }
                Players.Popup.List.Repository.Open(player, frameList);
            }
            catch(Exception ex) { Log.Write("OnInteraction: " + ex.ToString()); }
        }
        
        public static void OnCallbackFrame(ExtPlayer player, object item)
        {
            try
            {
                if (!player.HasData("_carmarket.rent")) return;
                string numberPlate = Convert.ToString(item);
                if (String.IsNullOrEmpty(numberPlate)) return;

                CarMarket market = player.GetData<CarMarket>("_carmarket.rent");
                if (market is null) return;

                Trigger.ClientEvent(player, "openInput", "Укажите цену", "Цена", 50, "carmarket_sellVehicle");
                player.SetData("_carmarket.numberPlate", numberPlate);
            }
            catch(Exception ex) { Log.Write("OnCallbackFrame: " + ex.ToString()); }
        }
    }
}
