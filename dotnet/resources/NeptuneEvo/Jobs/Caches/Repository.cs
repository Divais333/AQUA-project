using System;
using System.Collections.Generic;
using System.Linq;
using GTANetworkAPI;
using Localization;
using NeptuneEvo.Character;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using NeptuneEvo.Players.Models;
using Newtonsoft.Json;
using Redage.SDK;
using System.Threading.Tasks;
using System.Timers;


namespace NeptuneEvo.Events.Caches
{
    public class Repository
    {

   //    private static readonly uint CacheObjectHash = NAPI.Util.GetHashKey("prop_box_wood01a"); // Хэш объекта для тайников
        private static readonly List<Cache> CacheList = new List<Cache>();

        public bool IsHacked { get; set; } = false; // Новое свойство

        // [Command("starteventsadasd")]
        // public static void StartCarry(ExtPlayer player)
        // {
        //     Console.WriteLine($"start {player.Name}");
        //     NAPI.Task.Run(() =>
        //         {
        //             try
        //             {
        //                StartCreateScheduler();
        //                Console.WriteLine($"CreateCaches executed successfully at {DateTime.Now}");
        //             }
        //             catch (Exception ex)
        //             {
        //                 Console.WriteLine($"Error in CreateCaches: {ex.Message}");
        //             }
        //         });
        // }

         public static async void StartCreateScheduler()
    {
        Console.WriteLine("Starting scheduler with 3-minute intervals...");

        while (true)
        {
            try
            {
                NAPI.Task.Run(() =>
                {
                    try
                    {
                        CreateCaches();
                        Console.WriteLine($"CreateCaches executed successfully at {DateTime.Now}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in CreateCaches: {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in scheduler loop: {ex.Message}");
            }

            await Task.Delay(5400000);
        }
    }

       public static void CreateCaches()
        {
            try
            {
                
                var i = 1; // Начинаем с 1
                foreach (var cache in CacheList)
                {
                    // Удаляем предметы из текущей локации
                    Chars.Repository.RemoveAll($"Tayniki_{i}");
                    KeyClamp.ClearKeyClamp(ColShapeEnums.CachesOpen, i);

                    // Удаляем объект
                    NAPI.Task.Run(() =>
                    {
                        if (cache.Obj != null && cache.Obj.Exists)
                        {
                            cache.Obj.Delete();
                        }
                    });

                    // Удаляем колшейп
                    var shape = cache.Shape;
                    NAPI.Task.Run(() => shape?.Delete());

                    Console.WriteLine($"locationName Tayniki_{i} delete item");

                    i++;
                }

                // Очищаем список кэшей
                CacheList.Clear();

                // Лог для дебага
                Console.WriteLine("old tainiky delete and create new ");

                // Спавним новые тайники
                SpawnCaches();
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }


        private static string GetBoxType()
        {
            var rand = new Random();
            var types = new[] { "Weapon", "Medical", "Other" };
            return types[rand.Next(0, types.Length)];
        }

        private static uint GetCacheObjectHash(string boxType)
        {
            return boxType switch
            {
                "Weapon" => NAPI.Util.GetHashKey("prop_box_ammo03a"), // Хэш для оружейного ящика
                "Medical" => NAPI.Util.GetHashKey("ex_prop_crate_med_sc"), // prop_box_wood02a_pu для медицинского ящика
                "Other" => NAPI.Util.GetHashKey("imp_prop_impexp_boxwood_01"), // Хэш для обычного ящика
                _ => NAPI.Util.GetHashKey("imp_prop_impexp_boxwood_01") // Хэш по умолчанию
            };
        }


        public static void SpawnCaches()
        {
            try
            {
                ClearCaches(); // Удаляем старые тайники

                // Используем NAPI.Task для создания задержки
                NAPI.Task.Run(() =>
                {
                    var rand = new Random();
                    int groupIndex = rand.Next(CacheCoordinates.PositionGroups.Length);

                    var selectedPositions = CacheCoordinates.PositionGroups[groupIndex];
                    var selectedRotations = CacheCoordinates.RotationGroups[groupIndex];

                    var boxRandom = NewCasino.Horses.Shuffle(Enumerable.Range(0, selectedPositions.Length).ToList());

                    for (var i = 0; i < selectedPositions.Length; i++)
                    {
                        var boxType = GetBoxType();
                        CreateItems($"Tayniki_{i + 1}", "Tayniki", boxRandom[i], boxType);

                        var cache = new Cache
                        {
                            Obj = (ExtObject)NAPI.Object.CreateObject(
                                GetCacheObjectHash(boxType),
                                selectedPositions[i],
                                selectedRotations[i],
                                dimension: 0),
                            Shape = CustomColShape.CreateCylinderColShape(
                                selectedPositions[i],
                                1.5f,
                                5,
                                0,
                                ColShapeEnums.CachesOpen,
                                i + 1)
                        };

                        cache.Shape.SetData("BoxType", boxType);
                        cache.Shape.SetData("Index", i + 1);
                        CacheList.Add(cache);

                        // Отправка позиции тайника клиенту
                    }

                    var gangZonePosition = CalculateGangZonePosition(selectedPositions);

                    foreach (var player in Character.Repository.GetPlayers())
                    {
                        foreach (var cache1 in CacheList)
                        {
                            var position = cache1.Obj.Position; // Берём позицию конкретного тайника
                            Trigger.ClientEvent(player, "createCacheSprite", position.X, position.Y, position.Z);
                        }
                        Trigger.ClientEvent(player, "create.blip.caches", gangZonePosition.X, gangZonePosition.Y, gangZonePosition.Z);
                        Trigger.SendChatMessage(player, "~o~На карте появилась специальная зона, где можно найти тайники с ценными предметами.");
                    }

                    Trigger.ClientEventForAll("client.tayniki.create", gangZonePosition, 150, 38);

                    // Задержка в 1 минуту (60 секунд)
                    NAPI.Task.Run(async () =>
                    {
                        await Task.Delay(TimeSpan.FromMinutes(30)); // Задержка 30 минут

                        // После 30 минут вызываем метод ClearCaches для удаления тайников
                        ClearCaches();

                        // Логируем завершение
                        Console.WriteLine("Tayniki delete after 30 minutes");
                    });


                }, delayTime: 5000); // Задержка перед выполнением в миллисекундах (например, 5 секунд)
            }
            catch (Exception e)
            {
                Debugs.Repository.Exception(e);
            }
        }




private static Vector3 CalculateGangZonePosition(Vector3[] positions)
{
    if (positions.Length == 0)
        return new Vector3(0, 0, 0);

    float x = 0, y = 0, z = 0;

    foreach (var position in positions)
    {
        x += position.X;
        y += position.Y;
        z += position.Z;
    }

    int count = positions.Length;
    return new Vector3(x / count, y / count, z / count);
}


       public static void ClearCaches()
    {
        try
        {
            var i = 1; // Начинаем с 1
            foreach (var cache in CacheList)
            {
                // Удаляем предметы из текущей локации
                Chars.Repository.RemoveAll($"Tayniki_{i}");
                KeyClamp.ClearKeyClamp(ColShapeEnums.CachesOpen, i);

                // Удаляем объект
                NAPI.Task.Run(() =>
                {
                    if (cache.Obj != null && cache.Obj.Exists)
                    {
                        cache.Obj.Delete();
                    }
                });

                // Удаляем колшейп
                var shape = cache.Shape;
                NAPI.Task.Run(() => shape?.Delete());

                i++;
            }

            // Очищаем список кэшей
            CacheList.Clear();

            // Уведомляем всех клиентов о необходимости удалить спрайты
            Trigger.ClientEventForAll("clearCacheSprites");

            // Удаляем блиты и зоны
            Trigger.ClientEventForAll("remove.blip.caches");
            Trigger.ClientEventForAll("client.tayniki.remove");
        }
        catch (Exception e)
        {
            Debugs.Repository.Exception(e);
        }
    }



        // public static void PlayerDisconnected(ExtPlayer player)
        // {
        //     try
        //     {
        //         var sessionData = player.GetSessionData();
        //         if (sessionData == null) return;

        //         Trigger.ClientEvent(player, "client.tayniki.remove");

        //         Trigger.ClientEvent(player, "remove.blip.caches");

        //     }
        //     catch (Exception e)
        //     {
        //         Console.Write($"Event_OnPlayerDisconnected Exception: {e.ToString()}");
        //     }
        // }


// [Interaction(ColShapeEnums.CachesOpen)]
// public void OpenCaches(ExtPlayer player, int index)
// {
//     var sessionData = player.GetSessionData();
//     if (sessionData == null)
//         return;

//     var characterData = player.GetCharacterData();
//     if (characterData == null)
//         return;

//     // Идентификатор тайника
//     var locationName = $"Tayniki_{index}";
//     var location = "Tayniki";

//     // Загрузка предметов
//     Chars.Repository.LoadOtherItemsData(player, location, locationName, 12);

//     Console.WriteLine($"Player {player.Name} open  {locationName} ({location}).");
// }

    [Interaction(ColShapeEnums.CachesOpen)]
    public void OpenCaches(ExtPlayer player, int index)
    {
        var sessionData = player.GetSessionData();
        if (sessionData == null)
            return;

        var characterData = player.GetCharacterData();
        if (characterData == null)
            return;

        if (index < 1 || index > CacheList.Count)
            return;

        var cache = CacheList[index - 1];
        if (cache == null)
            return;

        if (cache.IsHacked)
        {
            // Ящик уже взломан, открываем инвентарь
            Chars.Repository.LoadOtherItemsData(player, "Tayniki", index.ToString(), 12);
            return;
        }

        if (cache.IsBeingHacked)
        {
            // Если уже идет процесс взлома, уведомляем игрока
            Trigger.SendChatMessage(player, LangFunc.GetText("Данный ящик уже взламывают"));
            return;
        }

        // Начинаем процесс взлома
        StartHacking(player, cache, index);
    }

    //player.PlayAnimation("mini@safe_cracking", "idle_base", 49); 
    //player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);

//NeptuneEvo.Fractions
    private void StartHacking(ExtPlayer player, Cache cache, int index)
    {
        if (!player.IsCharacterData())
            return;

        // Проверяем, не взламывается ли уже этот тайник
        cache.IsBeingHacked = true;

        // Анимация взлома
        player.PlayAnimation("mini@safe_cracking", "idle_base", 49);
        Commands.RPChat("sme", player, LangFunc.GetText("открывает ящик"));
        Trigger.ClientEvent(player, "fullblockMove", true);
        Trigger.ClientEvent(player, "freeze", true);

        // Уведомление полиции
        NeptuneEvo.Fractions.Police.NotifyAnimation(player, 10, 3);

        // Таймер на 10 секунд
        NAPI.Task.Run(() =>
        {
            if (!player.IsCharacterData()) return;

            // Завершаем взлом
            cache.IsHacked = true; // Устанавливаем флаг
            cache.IsBeingHacked = false; // Сбрасываем состояние взлома
            Trigger.ClientEvent(player, "fullblockMove", false);
            Trigger.ClientEvent(player, "freeze", false);
            player.PlayAnimation("rcmcollect_paperleadinout@", "kneeling_arrest_get_up", 33);

            // Уведомляем клиента о смене спрайта
            Trigger.ClientEventForAll("updateCacheSprite", cache.Obj.Position.X, cache.Obj.Position.Y, cache.Obj.Position.Z);

            // Открываем инвентарь после взлома
            Chars.Repository.LoadOtherItemsData(player, "Tayniki", index.ToString(), 12);
        }, delayTime: 10000); // 10 секунд

    }





private static void CreateItems(string locationName, string location, int index, string boxType)
{
    try
    {
        var rand = new Random();
        int item_chance = rand.Next(1, 101);

        // Console.WriteLine($"Create item: ArrayName {boxType}, index {index}, Location: {location}, locationName: {locationName}");

        switch (boxType)
        {
            case "Weapon":

                if (item_chance > 30) // 70% вероятность (все, что больше 30)
                {
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.RevolverMk2, rand.Next(1, 2), WeaponRepository.GetTaynikiSerial(), true, 100);
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.HeavyShotgun, rand.Next(1, 2), WeaponRepository.GetTaynikiSerial(), true, 100);
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.SniperAmmo, rand.Next(15, 50), "TAY123123", false, 100);
                }
                else if (item_chance > 3) // 27% вероятность (все, что от 4 до 30)
                {
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.CleaningKit, rand.Next(1, 3), WeaponRepository.GetTaynikiSerial(), true, 100);
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.HeavyRifle, rand.Next(1, 2), WeaponRepository.GetTaynikiSerial(), true, 100);
                }
                else // 3% вероятность (все, что от 1 до 3)
                {
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.CombatMGMk2, 1, WeaponRepository.GetTaynikiSerial(), true, 100);
                }

                Chars.Repository.AddNewItem(null, locationName, location, ItemId.BodyArmor, rand.Next(5, 15), $"100_False", true, 100);
                break;

            case "Medical":
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.HealthKit, rand.Next(1, 10), "TAY123123", false, 100);
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.Spank, rand.Next(1, 10), "TAY123123", false, 100);
                
                if (item_chance > 70) // 30% вероятность (все, что больше 70)
                {
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.Ibyprofen, rand.Next(1, 50), "TAY123123", false, 100);
                }
                break;

            case "Other":
                Chars.Repository.AddNewItem(null, locationName, location, ItemId.Goldbar, rand.Next(1, 5), "TAY123123", false, 100);

                if (item_chance > 70) // 30% вероятность (все, что больше 70)
                {
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.SmugglingAC, rand.Next(1, 3), "TAY123123", false, 100);
                }
                else if (item_chance <= 3) // 3% вероятность (все, что от 1 до 3)
                {
                    Chars.Repository.AddNewItem(null, locationName, location, ItemId.CuponAC, 1, "TAY123123", false, 100);
                }
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error in CreateItems: {ex.Message}");
    }
}

[CustomEvent("server.exit.caches.colshape")]
public void ExitColshapeCaches(ExtPlayer player)
{
    try
    {
        var sessionData = player.GetSessionData();
        if (sessionData == null)
            return;

        var characterData = player.GetCharacterData();
        if (characterData == null)
            return;

        // Получаем предметы из инвентаря, быстрых слотов и рюкзака
        var inventoryItems = NeptuneEvo.Chars.Repository.GetPlayerInventoryItems(player);
        var fastSlotItems = Chars.Repository.GetFastSlotItems(player);
        var backpackItems = Chars.Repository.GetBackpackItems(player);

        // Функция для обновления Data
        void UpdateItemData(InventoryItemData item, string location, int index)
        {
            if (!string.IsNullOrEmpty(item.Data) && item.Data.StartsWith("TAY"))
            {
                // Удаляем "TAY" из начала Data
                var newData = item.Data.Replace("TAY", "FTAY");
                item.Data = newData;

                // Сохраняем изменения в соответствующем месте (инвентарь, быстрые слоты или рюкзак)
                Chars.Repository.SetItemData(player, location, index, item, true);
            }
        }

        // Обрабатываем инвентарь
        if (inventoryItems != null)
        {
            foreach (var item in inventoryItems)
            {
                UpdateItemData(item, "inventory", item.Index);
            }
        }

        // Обрабатываем быстрые слоты
        if (fastSlotItems != null)
        {
            foreach (var item in fastSlotItems)
            {
                UpdateItemData(item, "fastSlots", item.Index);
            }
        }

        // Обрабатываем рюкзак
        if (backpackItems != null)
        {
            foreach (var item in backpackItems)
            {
                UpdateItemData(item, "backpack", item.Index);
            }
        }
    }
    catch (Exception e)
    {
        Console.Write($"ExitColshapeCaches Exception: {e}");
    }
}




        
public static class CacheCoordinates
{
    public static Vector3[][] PositionGroups = {
        new[] {
            new Vector3(852.78723, 2142.3667, 51.4),
            new Vector3(850.9352, 2168.9897, 51.4),
            new Vector3(844.23663, 2193.1694, 51.4),
            new Vector3(805.3001, 2157.1204, 52.1),
            new Vector3(825.6069, 2174.1804, 51.4),
        },
        new[] {
            new Vector3(56.659042, 3690.161, 38.841276),
            new Vector3(60.56607, 3680.2336, 38.84001),
            new Vector3(46.639137, 3643.6587, 38.8),
            new Vector3(12.773376, 3723.5413, 38.7303),
            new Vector3(75.47036, 3701.662, 40.1),
        },
        new[] {
            new Vector3(2338.5596, 3057.8123, 46.98),
            new Vector3(2353.6948, 3118.1233, 46.98),
            new Vector3(2409.8743, 3030.784, 46.95),
            new Vector3(2432.5667, 3159.3162, 46.95),
            new Vector3(2376.5332, 3084.5269, 47.6)
        }
    };

    public static Vector3[][] RotationGroups = {
        new[] {
            new Vector3(0, 0, -5.2822495),
            new Vector3(0, 0, 66.830215),
            new Vector3(0, 0, -115.80581),
            new Vector3(0, 0, -114.172874),
            new Vector3(0, 0, -118.17213),
        },
        new[] {
            new Vector3(0, 0, -36.296455),
            new Vector3(0, 0, -34.18224),
            new Vector3(0, 0, 22.758299),
            new Vector3(0, 0, -135.45253),
            new Vector3(0, 0, -36.26209),
        },
        new[] {
            new Vector3(0, 0, 179.8576),
            new Vector3(0, 0, 168.02602),
            new Vector3(0, 0, 3.7418232),
            new Vector3(0, 0, -179.9828),
            new Vector3(0, 0, 91.46739)
        }
    };
}




    public class Cache
        {
            public ExtObject Obj { get; set; }
            public ExtColShape Shape { get; set; } // Используем ExtColShape для формы
            public int Health { get; set; }

            public bool IsHacked { get; set; } = false; // Добавьте это свойство

            public bool IsBeingHacked { get; set; } = false; // Указывает, идет ли процесс взлома

        }
    }
}






    
