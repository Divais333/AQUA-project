using Database;
using GTANetworkAPI;
using LinqToDB;
using Localization;
using NeptuneEvo.Character;
using NeptuneEvo.Core;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using NeptuneEvo.Players.Phone.Messages.Models;
using NeptuneEvo.VehicleData.Models;
using NeptuneEvo.VehicleModel.Carmarket.Models;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace NeptuneEvo.VehicleModel.Carmarket
{
    public class CarmarketVehicle
    {
        private static readonly nLog Log = new nLog("CarmarketVehicle");

        public int MarketId { get; set; }
        public int Time { get; set; }
        public string Model { get; set; }
        public string Number { get; set; }
        public VehicleCustomization Components { get; set; }
        public string Holder { get; set; }
        public int Health { get; set; }
        public int Fuel { get; set; }
        public MarketPosition Position { get; set; }
        public int Price { get; set; }

        [JsonIgnore]
        private ExtVehicle _vehicle { get; set; }

        [JsonIgnore]
        private ExtColShape _colShape { get; set; }

        [JsonIgnore]
        private Marker _marker { get; set; }


        public void SetVehicleOnly()
            {
                if (_vehicle != null) return;

                NAPI.Task.Run(() =>
                {
                    _vehicle = (ExtVehicle)NAPI.Vehicle.CreateVehicle(
                        NAPI.Util.GetHashKey(Model),
                        Position.GetVector3(),
                        Position.Heading,
                        Components.PrimModColor,
                        Components.SecModColor,
                        Number,
                        255, true, false, 0
                    );

                    // Применяем модификации автомобиля, если они существуют
                    _vehicle.SetMod(0, Components.Spoiler);
                    _vehicle.SetMod(1, Components.FrontBumper);
                    _vehicle.SetMod(2, Components.RearBumper);
                    // Добавьте сюда любые другие нужные модификации...
                    
                    _vehicle.SetSharedData("IS_CARMARKET_VEHICLE", true);
                });
            }
        
        public void Set()
        {
            try
            {
                if (_vehicle != null) return;

                var offsetPosition = CarmarketManager.GetOffsetPosition(Position.GetVector3(), Position.Heading + 90, 4.5f);

                NAPI.Task.Run(() =>
                {
                    _vehicle = ExtVehicle.CreateExtVehicle(
                        (uint)NAPI.Util.GetHashKey(Model),
                        Position.GetVector3(),
                        Position.Heading,
                        Components.PrimModColor,
                        Components.SecModColor,
                        Number,
                        255,
                        true,
                        false,
                        0
                    );
                    

                    _colShape = CustomColShape.CreateCylinderColShape(offsetPosition, 2, 2, 0, ColShapeEnums.CarmarketVehicle);
                    _colShape.OnEntityEnterColShape += (s, e) =>
                    {
                        e.SetData("_carmarket.vehicle", this);
                    };
                    _colShape.OnEntityExitColShape += (s, e) =>
                    {
                        e.ResetData("_carmarket.vehicle");
                    };

                    _marker = NAPI.Marker.CreateMarker(1, offsetPosition - new Vector3(0, 0, 1.25), new Vector3(), new Vector3(), 0.6f, new Color(255, 0, 0, 255), false, 0);

                    if (Components.NeonColor.Alpha != 0 || Components.NeonIndex >= 0)
                    {
                        if (Components.NeonIndex == -1) Components.NeonIndex = 7;
                        if (Components.NeonIndex > 0)
                            _vehicle.SetSharedData("vNeon",
                                $"{Components.NeonIndex}|{Components.NeonColor.Red}|{Components.NeonColor.Green}|{Components.NeonColor.Blue}");
                    }

                    _vehicle.SetMod(0, Components.Spoiler);
                    _vehicle.SetMod(1, Components.FrontBumper);
                    _vehicle.SetMod(2, Components.RearBumper);
                    _vehicle.SetMod(3, Components.SideSkirt);
                    _vehicle.SetMod(4, Components.Muffler);
                    _vehicle.SetMod(5, Components.Frame);
                    _vehicle.SetMod(6, Components.Lattice);
                    _vehicle.SetMod(7, Components.Hood);
                    _vehicle.SetMod(8, Components.Wings);
                    if (Model.Equals("MazdaRX7")) _vehicle.SetMod(9, Components.Wings);
                    if (!Core.VehicleManager.VehicleToWeapon.Contains(_vehicle.Model)) _vehicle.SetMod(10, Components.Roof);
                    _vehicle.SetMod(48, Components.Vinyls);

                    _vehicle.SetMod(11, Components.Engine);
                    _vehicle.SetMod(18, Components.Turbo);
                    _vehicle.SetMod(13, Components.Transmission);
                    _vehicle.SetMod(15, Components.Suspension);
                    _vehicle.SetMod(12, Components.Brakes);
                    _vehicle.SetMod(14, Components.Horn);

                    _vehicle.WindowTint = Components.WindowTint;
                    _vehicle.NumberPlateStyle = Components.NumberPlate;

                    _vehicle.SetSharedData("vHeadlights", Components.Headlights);

                    _vehicle.WheelType = Components.WheelsType;
                    _vehicle.SetMod(23, Components.Wheels);
                    //veh.WheelColor = data.WheelsColor;

                    _vehicle.SetSharedData("vCover", Components.Cover);

                    _vehicle.SetSharedData("vExtraColours", $"{Components.ColorAdditional}|{Components.WheelsColor}");
                    _vehicle.SetSharedData("IS_CARMARKET_VEHICLE", true);

                });


              
            }
            catch(Exception ex) { Log.Write("Set: " + ex.ToString()); }
        }

        public void OnEveryMinute()
        {
            try
            {
                Time--;
                if (Time <= 0)
                    BackAuto();
            }
            catch(Exception ex) { Log.Write("OnEveryMinute: " + ex.ToString()); }
        }

        public void Save()
        {
            try
            {
                MySQL.Query($"UPDATE `carmarket` SET `time`={Time} WHERE `marketid`={MarketId} AND `number`='{Number}'");
            }
            catch(Exception ex) { Log.Write("Save: " + ex.ToString()); }
        }

       public void BackAuto()
{
    try
    {
        // Найти игрока, связанного с машиной
        var player = Main.GetPlayerByName(Holder);
        if (player != null)
        {
            // Создать транспорт для игрока
            VehicleManager.Create(player, Model, Number, Components, Health, Fuel, Logs: $"backCarmarket({Model})");
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Транспорт вернулся к вам с авторынка. Закончилась аренда!", 3000);
        }
        else
        {
            // Создать транспорт без игрока (на основе Holder)
            VehicleManager.Create(Holder, Model, Number, Components, Health, Fuel, Logs: $"backCarmarket({Model})");
        }


        // Удалить сам объект автомобиля
        Delete();
    }
    catch (Exception ex)
    {
        Log.Write("BackAuto: " + ex.ToString());
    }
}


        public void Delete()
        {
            try
            {
            NAPI.Task.Run(() =>
                {
                MySQL.Query($"DELETE FROM `carmarket` WHERE `marketid`={MarketId} AND `number`='{Number}'");

                var market = CarmarketManager.GetCarMarket(MarketId);
                market.Vehicles.Remove(this);

                if (_colShape != null)
                    CustomColShape.DeleteColShape(_colShape);
                _colShape = null;

                if (_marker != null)
                    _marker.Delete();
                _marker = null;

                if (_vehicle != null)
                    _vehicle.Delete();
                _vehicle = null;
                });
            }
            catch(Exception ex) { Log.Write("Delete: " + ex.ToString()); }
        }

                public void Delete1()
        {
            try
            {
            NAPI.Task.Run(() =>
                {
              //  MySQL.Query($"DELETE FROM `carmarket` WHERE `marketid`={MarketId} AND `number`='{Number}'");

                var market = CarmarketManager.GetCarMarket(MarketId);
               // market.Vehicles.Remove(this);

                // if (_colShape != null)
                //     CustomColShape.DeleteColShape(_colShape);
                // _colShape = null;

                // if (_marker != null)
                //     _marker.Delete();
                // _marker = null;

                if (_vehicle != null)
                    _vehicle.Delete();
                _vehicle = null;
                });
            }
            catch(Exception ex) { Log.Write("Delete: " + ex.ToString()); }
        }


public void BuyAuto(ExtPlayer player)
{
    try
    {
        var characterData = player.GetCharacterData();
        if (characterData is null) return;

        // Выполнение всех операций с игровыми API в основном потоке
        NAPI.Task.Run(() =>
        {
            var playerName = player.Name; // Доступ к свойству в основном потоке
            var vehiclesCount = VehicleManager.GetVehiclesCarCountToPlayer(playerName);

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

            if (!MoneySystem.Wallet.Change(player, -Price))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, 
                    $"Недостаточно средств", 3000);
                return;
            }

            // Проверка владельца в основном потоке
            var owner = Main.GetPlayerByName(Holder);
            if (owner != null)
            {
                MoneySystem.Wallet.Change(owner, Price);
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, 
                    $"Ваше авто было куплено на авторынке", 3000);
            }
            else
            {
                // Асинхронная операция для работы с базой данных
                NAPI.Task.Run(async () =>
                {
                    string[] name = Holder.Split("_");
                    await using var db = new ServerBD("MainDB");

                    var character = await db.Characters
                        .Where(c => c.Firstname == name[0] && c.Lastname == name[1])
                        .Select(c => new { c.Uuid, c.Money })
                        .FirstOrDefaultAsync();

                    if (character != null)
                    {
                        await db.Characters
                            .Where(v => v.Firstname == name[0])
                            .Where(v => v.Lastname == name[1])
                            .Set(v => v.Money, character.Money + Price)
                            .UpdateAsync();
                    }
                });
            }

            VehicleManager.Create(player, Model, Number, Components, Health, Fuel, Logs: $"buyCarmarket({Model}");
            Players.Phone.Messages.Repository.AddSystemMessage(player, (int)DefaultNumber.Bank, 
                LangFunc.GetText(LangType.Ru, DataName.YouBuyCarV3, Model), DateTime.Now);

            Delete();
        });
    }
    catch (Exception ex)
    {
        Log.Write("BuyAuto: " + ex.ToString());
    }
}



public void OpenMenu1(ExtPlayer player)
{
    try
    {
        string number = Number; 
        var owner = Main.GetPlayerByName(Holder);
        var vehicleData = VehicleManager.GetVehicleToNumber(number);   
        var modelHash = NAPI.Util.GetHashKey(Model);

        // Попытка получить данные о модели автомобиля
        bool modelExists = vMain.VehicleData.ContainsKey(modelHash);

        var Data = new
        {
            Model = vMain.GetName(modelHash), // Попытка получить название модели
            Number = Number,
            Owner = new
            {
                Id = player.GetUUID(),
                Name = player.Name
            },
            // Если модель не найдена в словаре, указываем значения по умолчанию
            govPrice = modelExists ? vMain.VehicleData[modelHash].Price : 100000, // Цена по умолчанию, если нет данных
            Price = Price,
            FuelType = "Regular",
            Mile = 1000,
            Slots = modelExists ? vMain.GetMaxSlots(modelHash) : 4, // Количество слотов по умолчанию
            NumberPlate = Number,
            Components = new
            {
                Engine = Components.Engine == -1 ? 0 : Components.Engine,
                Brakes = Components.Brakes == -1 ? 0 : Components.Brakes,
                Transmission = Components.Transmission == -1 ? 0 : Components.Transmission,
                Suspension = Components.Suspension == -1 ? 0 : Components.Suspension,
                Turbo = Components.Turbo == -1 ? 0 : Components.Turbo,
            },
        };

        // Логирование для проверки
        if (!modelExists)
        {
            Log.Write($"Модель автомобиля с хешем {modelHash} не найдена в базе данных. Используются значения по умолчанию.");
        }

        string jsonData = JsonConvert.SerializeObject(Data);
        Console.WriteLine($"Data being sent: {jsonData}");
        Console.WriteLine($"Data being sent: {MarketId}");
        Trigger.ClientEvent(player, "Carmarket.Open", MarketId, jsonData);

    }
    catch (Exception ex)
    {
        Log.Write("OpenMenu: " + ex.ToString());
    }
}


public void OpenMenu(ExtPlayer player)
{
    try
    {
        string number = Number; 
        var owner = Main.GetPlayerByName(Holder);
        var vehicleData = VehicleManager.GetVehicleToNumber(number);   
        var modelHash = NAPI.Util.GetHashKey(Model);

        // Check if model exists in the vehicle data
        bool modelExists = vMain.VehicleData.ContainsKey(modelHash);

        // Default values in case model does not exist
        int defaultPrice = 100000; // Default government price
        int defaultSlots = 4; // Default baggage slots
        int price = Price; // Assume this is set somewhere else
        string fuelType = "Regular"; // Default fuel type
        int mile = 1000; // Default mileage

        // If the model doesn't exist, fetch default price and slots from BusinessManager
        if (!modelExists)
        {
            var busProductData = BusinessManager.GetBusProductData(Model);
            if (busProductData != null)
            {
                price = busProductData.Price > 0 ? busProductData.Price : busProductData.OtherPrice;
                price += (int)(price * (busProductData.Percent / 100.0)); // Calculate the final price
                defaultPrice = price; // Use the calculated price as the default
                defaultSlots = VehicleModel.vMain.GetMaxSlots(modelHash); // Get slots for the car model
                
            }

            // Log if the model does not exist
            Log.Write($"Модель автомобиля с хешем {modelHash} не найдена в базе данных. Используются значения по умолчанию.");
        }

        var Data = new
        {
            Model = Model, // Get the name of the model
            Number = Number,
            Owner = new
            {
                Id = player.GetUUID(),
                Name = Holder
            },
            govPrice = defaultPrice, // Use the government price
            Price = Price, // Use the calculated price
            FuelType = fuelType,
            Mile = mile,
            Slots = defaultSlots, // Use the baggage slots
            NumberPlate = Number,
            Components = new
            {
                Engine = Components.Engine == -1 ? 0 : Components.Engine,
                Brakes = Components.Brakes == -1 ? 0 : Components.Brakes,
                Transmission = Components.Transmission == -1 ? 0 : Components.Transmission,
                Suspension = Components.Suspension == -1 ? 0 : Components.Suspension,
                Turbo = Components.Turbo == -1 ? 0 : Components.Turbo,
            },
        };

        string jsonData = JsonConvert.SerializeObject(Data);
       // Console.WriteLine($"Data being sent: {jsonData}");
      //  Console.WriteLine($"Data being sent: {MarketId}");
        Trigger.ClientEvent(player, "Carmarket.Open", MarketId, jsonData);

    }
    catch (Exception ex)
    {
        Log.Write("OpenMenu: " + ex.ToString());
    }
}


        [Interaction(ColShapeEnums.CarmarketVehicle)]
        public static void OnInteraction(ExtPlayer player)
        {
            try
            {
                if (!player.HasData("_carmarket.vehicle")) return;

                CarmarketVehicle vehicle = player.GetData<CarmarketVehicle>("_carmarket.vehicle");
                if (vehicle is null) return;

                vehicle.OpenMenu(player);
            }
            catch(Exception ex) { Log.Write("OnInteraction: " + ex.ToString()); }
        }
    }
}
