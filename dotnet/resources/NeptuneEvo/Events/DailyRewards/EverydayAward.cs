using Database;
using GTANetworkAPI;
using NeptuneEvo.Handles;
using NeptuneEvo.Accounts;
using NeptuneEvo.Character;
using NeptuneEvo.Chars;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core;
using NeptuneEvo.Functions;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Localization;
using NeptuneEvo.Players.Phone.Messages.Models;
using System.Threading.Tasks;
using LinqToDB;

namespace NeptuneEvo.Events
{
    class DailyRewards : Script
    {

            [ServerEvent(Event.ResourceStart)]
    public async void OnResourceStart()
    {
        await InitializeRewards();

        Console.WriteLine($"INFO | Total Daily Rewards Loaded: {DailyRewardItems.Count}");
        Console.WriteLine($"INFO | Total Premium Rewards Loaded: {PremiumRewardItems.Count}");
    }

    public static Dictionary<int, RewardData> DailyRewardItems = new Dictionary<int, RewardData>();
    public static Dictionary<int, RewardData> PremiumRewardItems = new Dictionary<int, RewardData>();

    public class RewardData
    {
        public int Id { get; set; }
        public int Type { get; set; }
        public int Rarity { get; set; }
        public int Count { get; set; }
        public int SellPrice { get; set; }
        public bool Currency { get; set; }
        public string Name { get; set; }
        public int Line { get; set; }
        public string Category { get; set; }
        public List<string> Images { get; set; }
    }

        [Command(AdminCommands.InitializeRewards)]
        public static void  InitializeRewardsCommand(ExtPlayer player)
        {
            try
            { 
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.InitializeRewards)) return;

                NAPI.Task.Run(async () =>
                {
                 //   await Task.Delay(20000); // Задержка в 10 секунд
                   // Console.WriteLine("open menu");
                    await InitializeRewards();
                });
            }
            catch (Exception e)
            {
                // Логируем ошибку в случае возникновения
                Console.WriteLine($"MarketPlaceList Exception for player {player.Name}: {e}");
            }
        }


   public static async Task InitializeRewards()
   {
        DailyRewardItems.Clear();  // Очищает кэш для обычных наград
        PremiumRewardItems.Clear();  // Очищает кэш для премиум наград

        await using var db = new ServerBD("MainDB");
        var rewards = await db.daily_rewards.ToListAsync();
        var premiumRewards = await db.daily_rewards_premium.ToListAsync();

        foreach (var reward in rewards)
        {
            DailyRewardItems[reward.id] = new RewardData
            {
                Id = reward.id,
                Type = 0,
                Rarity = reward.line,
                Count = reward.count,
                SellPrice = reward.sellprice,
                Currency = true,
                Name = reward.name,
                Line = reward.line,
                Category = reward.category ?? "Неизвестно",
                Images = GenerateImageUrls(reward.type, reward.itemdata, reward.itemid).ToList()
            };
        }

        foreach (var reward in premiumRewards)
        {
            PremiumRewardItems[reward.id] = new RewardData
            {
                Id = reward.id,
                Type = 1,
                Rarity = reward.line,
                Count = reward.count,
                SellPrice = reward.sellprice,
                Currency = true,
                Name = reward.name,
                Line = reward.line,
                Category = reward.category ?? "Неизвестно",
                Images = GenerateImageUrls(reward.type, reward.itemdata, reward.itemid).ToList()
            };
        }
    }


        [CustomEvent("server.open.daily.rewards")]
        public static void  PlayerConnectDailyRewards(ExtPlayer player)
        {
            try
            { 
                NAPI.Task.Run(async () =>
                {
                 //   await Task.Delay(20000); // Задержка в 10 секунд
                   // Console.WriteLine("open menu");
                    await OpenDailyRewards(player, 1);
                });
            }
            catch (Exception e)
            {
                // Логируем ошибку в случае возникновения
                Console.WriteLine($"MarketPlaceList Exception for player {player.Name}: {e}");
            }
        }

        // [CustomEvent("server.claim.daily.reward")]
        // public static async Task ClaimDailyReward(ExtPlayer player)
        // {
        //     try
        //     {
        //         await using var db = new ServerBD("MainDB");
        //         var playerUUID = player.GetUUID(); // Получаем UUID игрока

        //         // Получаем прогресс игрока по дням
        //         var rewardProgress = await db.daily_rewards_list.FirstOrDefaultAsync(r => r.uuid == playerUUID);
        //         if (rewardProgress == null)
        //         {
        //             player.SendChatMessage("Нет доступных наград.");
        //             return;
        //         }

        //         // Проверяем, забрана ли награда за текущий день
        //         if (rewardProgress.claimed)
        //         {
        //             player.SendChatMessage("Вы уже забрали награду за этот день.");
        //             return;
        //         }

        //         // Находим награду за текущий день
        //         var reward = await db.daily_rewards.FirstOrDefaultAsync(r => r.line == rewardProgress.day);
        //         if (reward != null)
        //         {
        //             // Выдаём предмет игроку
        //           //  player.AddItem(reward.itemid, reward.count); 

        //             // Обновляем прогресс: награда забрана
        //             rewardProgress.claimed = true;
        //             rewardProgress.day += 1;
        //           //  await db.SaveChangesAsync();

        //             player.SendChatMessage("Вы успешно забрали награду за этот день!");
        //         }
        //         else
        //         {
        //             player.SendChatMessage("Награда за этот день не найдена.");
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine($"Ошибка при выдаче награды: {ex.Message}");
        //         player.SendChatMessage("Произошла ошибка при получении награды.");
        //     }
        // }

[Command("openmenus")]
public void OpenDailyMenu2(ExtPlayer player)
{

    Trigger.ClientEvent(player, "client.open.casino");
}

    private static Random random = new Random();

    [Command("startcrash")]
    public void StartCrash(ExtPlayer player)
    {

        // if (!player.HasSharedData("CasinoCrash") || !player.GetSharedData<bool>("CasinoCrash"))
        // {
        //     player.SendChatMessage("Вы не находитесь в интерфейсе краша.");
        //     return;
        // }
        player.SetData("CasinoCrash", true);

        // Генерация случайного множителя с учётом вероятности
        double multiplier = GenerateRandomMultiplier();
        Console.WriteLine($"generate x: {multiplier}x");

        // Отправляем множитель всем игрокам, которые находятся в интерфейсе краша
        NAPI.Task.Run(() =>
        {
            int totalChecked = 0;
            int totalTriggered = 0;

            foreach (ExtPlayer target in NAPI.Pools.GetAllPlayers())
            {
                totalChecked++; // Увеличиваем счётчик проверенных игроков

                if (target.HasSharedData("CasinoCrash") && target.GetSharedData<bool>("CasinoCrash"))
                {
                    totalTriggered++; // Увеличиваем счётчик тех, кому вызван ивент
                    target.TriggerEvent("client:showCrashMultiplier", multiplier);
                    Trigger.ClientEvent(target, "loadDailyRewards", multiplier);
                }
            }

            // Выводим результаты в консоль
            Console.WriteLine($"Total players checked: {totalChecked}");
            Console.WriteLine($"Total players triggered event: {totalTriggered}");
        }, delayTime: 10000); // Задержка в миллисекундах


    }

    private double GenerateRandomMultiplier()
    {
        // Задаём диапазоны множителей и их вероятности
        List<(double Min, double Max, double Chance)> ranges = new List<(double, double, double)>
        {
            (1.0, 2.0, 0.50),   // 50% шанса (множители от 1.0 до 2.0)
            (2.1, 5.0, 0.30),   // 30% шанса (множители от 2.1 до 5.0)
            (5.1, 10.0, 0.15),  // 15% шанса (множители от 5.1 до 10.0)
            (10.1, 100.0, 0.05) // 5% шанса (множители от 10.1 до 100.0)
        };

        double roll = random.NextDouble(); // Число от 0.0 до 1.0
        double cumulative = 0.0;

        foreach (var range in ranges)
        {
            cumulative += range.Chance;
            if (roll <= cumulative)
            {
                // Генерируем случайное значение в пределах текущего диапазона
                return Math.Round(random.NextDouble() * (range.Max - range.Min) + range.Min, 2);
            }
        }

        // Если вдруг не сработает (маловероятно)
        return 1.0;
    }


//[Command("opendaily")]
public static async Task OpenDailyMenu(ExtPlayer player, int currentDay)
{
    try
    {
        // Подключение к базе данных для получения статусов
        await using var db = new ServerBD("MainDB");
        var playerUUID = player.GetUUID();

        // Получаем запись игрока из daily_rewards_list для проверки Telegram, Discord и YouTube
        var playerRewardRecord = await db.daily_rewards_list.FirstOrDefaultAsync(r => r.uuid == playerUUID);

        // Проверяем, если запись игрока существует
        if (playerRewardRecord == null)
        {
            Console.WriteLine("Player reward record not found.");
            return;
        }

        // Загружаем социальные блоки из базы данных
        var socialBlocksData = await db.daily_rewards_link.ToListAsync();
        var socialBlocks = socialBlocksData.Select(s => new
        {
            id = s.id,
            name = s.Name,
            icon = s.Icon,
            coins = s.Coins,
            currency = s.Currency,
            description = s.Description,
            link = s.Link,
            isAvailable = s.Name switch
            {
                "Telegram" => !(playerRewardRecord?.telegram ?? false),
                "Discord" => !(playerRewardRecord?.discord ?? false),
                "YouTube" => !(playerRewardRecord?.youtube ?? false),
                _ => s.IsAvailable
            }
        }).ToList();

        // Конвертируем socialBlocks в JSON и отправляем на клиент
        var jsonDatasocialBlocks = JsonConvert.SerializeObject(socialBlocks);

        // Дальнейшая логика обработки наград
        var rewardsStatus = new List<object>();
        bool hasPremiumPass = playerRewardRecord?.premium_rewards ?? false;

        for (int day = 1; day <= DailyRewardItems.Count; day++)
        {
            // Получаем текущий статус из базы данных для конкретного игрока и дня
            var rewardRecord = await db.daily_rewards_list.FirstOrDefaultAsync(r => r.day == day && r.uuid == playerUUID);
            bool rewardClaimed = rewardRecord?.claimed ?? false;
            bool premiumClaimed = rewardRecord?.premium_claimed ?? false;

            // Устанавливаем статус для обычной и премиум награды на основе данных базы
            int status = GetRewardStatus(day, currentDay, rewardClaimed);
            int premiumStatus = hasPremiumPass ? GetRewardStatus(day, currentDay, premiumClaimed) : 2;

            // Получаем данные награды из хеша для обычной награды
            if (DailyRewardItems.TryGetValue(day, out var dailyReward))
            {
                rewardsStatus.Add(new
                {
                    id = dailyReward.Id,
                    type = 0,
                    status = status,
                    rarity = dailyReward.Rarity,
                    count = dailyReward.Count,
                    price = dailyReward.SellPrice,
                    currency = dailyReward.Currency,
                    name = dailyReward.Name,
                    day = day,
                    category = dailyReward.Category,
                    images = dailyReward.Images,
                    typeLink = "vehicles"
                });
            }

            // Получаем данные награды из хеша для премиум награды
            if (PremiumRewardItems.TryGetValue(day, out var premiumReward))
            {
                rewardsStatus.Add(new
                {
                    id = premiumReward.Id,
                    type = 1,
                    status = premiumStatus,
                    rarity = premiumReward.Rarity,
                    count = premiumReward.Count,
                    price = premiumReward.SellPrice,
                    currency = premiumReward.Currency,
                    name = premiumReward.Name,
                    day = day,
                    category = premiumReward.Category,
                    images = premiumReward.Images,
                    typeLink = "vehicles"
                });
            }
        }

        var jsonData = JsonConvert.SerializeObject(rewardsStatus);
        var currentDate = DateTime.UtcNow.ToString("dd/MM/yyyy");
        var currentTime = DateTime.UtcNow.ToString("HH:mm");

        var dateInfo = new
        {
            date = currentDate,
            time = "23:59"
        };

        Trigger.ClientEvent(player, "loadDailyRewards", jsonData, dateInfo.date, dateInfo.time, jsonDatasocialBlocks);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error while opening rewards menu: {ex.Message}");
    }
}



private static int GetRewardStatus(int day, int currentDay, bool isClaimed)
{
    if (day < currentDay)
    {
        return 1; // Все дни до текущего считаются «полученными»
    }
    else if (day == currentDay)
    {
        return isClaimed ? 1 : 0; // Текущий день: если награда забрана, то Claimed (1), иначе Active (0)
    }
    else // Дни после текущего
    {
        return 2; // Награды закрыты (Closed)
    }
}






private static string[] GenerateImageUrls(string type, string itemdata, int itemid)
{
    // Разделяем itemdata на массив строк, если данные разделены запятыми
    var items = itemdata.Split(',');

    // Формируем ссылки на основе каждого элемента массива
    return items.Select(item =>
    {
        switch (type.ToLower())
        {
            case "armorskin":
                return $"https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/{item.Trim()}.png";
            case "animation":
                return $"https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/animation/{item.Trim()}.png";
            case "weaponskin":
                return $"https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/{item.Trim()}.png";
            case "carcoupon":
                return $"https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/vehicle/{item.Trim()}.png";    
            case "itemid":
                return $"https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/items/{itemid}.png";
                // https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/items/666.png
            case "ac":
                return $"https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/ac.png"; 
            case "rb":
                return $"https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/roulette/rb.png"; 
            case "money":
                return $"https://gta5ghost.eu/cdn/cdn/cloud/cloud/img/money.png";  
            case "accessories":
                return $"https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/accessories/{item.Trim()}.png";
            case "bags":
                return $"https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/clothes/male/bags/{item.Trim()}.png";   

            case "icon":
                return $"https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/{item.Trim()}.png";            

                //https://gta5ghost.eu/cdn/cdn/cloud/cloud/inventoryItems/status/verify_2.png        
            // Добавьте другие типы и соответствующие ссылки здесь
            default:
                return "https://cdn.majestic-files.com/public/master/static/img/default.png";
        }
    }).ToArray();
}

[CustomEvent("server.open.link.reward")]
public static void ClaimDailyReward1(ExtPlayer player, string id, string reward)
{
    switch (id)
    {
        case "1":
            // Handle case for id "1"
            Trigger.ClientEvent(player, "openDialog", "", "Для того что бы получить бонус нужно потвердить подписку через бота телеграм: @aquaragemp_bot");
            break;

        case "2":
            // Handle case for id "2"
            Console.WriteLine($"Case 2 triggered for reward: {reward}");
            // Add logic for case 2 here
            break;

        case "3":
            // Handle case for id "3"
            Console.WriteLine($"Case 3 triggered for reward: {reward}");
            // Add logic for case 3 here
            break;

        default:
            // Handle unknown id
            Console.WriteLine($"Unknown id: {id} with reward: {reward}");
            break;
    }
}



[CustomEvent("server.claim.rewards")]
public static async Task ClaimDailyReward(ExtPlayer player, string id, int currentImageIndex, string type)
{
    try
    {
      //  Console.WriteLine($"Type: {type}");
        await using var db = new ServerBD("MainDB");

        var playerUUID = player.GetUUID();
        var currentDate = DateTime.UtcNow.Date;

        // Find the reward progress for the player
        var rewardProgress = await db.daily_rewards_list
            .Where(item => item.uuid == playerUUID)
            .FirstOrDefaultAsync();

        if (rewardProgress == null)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Error 405"), 3000);
            return;
        }

        bool isPremium = type == "1"; // Проверяем, является ли тип премиальной наградой

        // Проверяем, была ли награда уже получена
        if (isPremium && rewardProgress.premium_claimed || !isPremium && rewardProgress.claimed)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Вы уже забрали награду за этот день."), 3000);
            return;
        }

        // Находим награду в зависимости от типа
        if (isPremium)
        {
            if (rewardProgress.premium_rewards == false)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Данная награда предназначена для игроков которые получили премиум-пропукс!"), 3000);
                return;
            }
            var premiumReward = await db.daily_rewards_premium.FirstOrDefaultAsync(r => r.id == rewardProgress.day);
            if (premiumReward != null)
            {
                // Разделяем itemdata на массив
                var itemDataArray = premiumReward.itemdata.Split(',');

                // Проверяем, что индекс находится в допустимых пределах
                if (currentImageIndex < 0 || currentImageIndex >= itemDataArray.Length)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Неверный индекс изображения."), 3000);
                    return;
                }

                // Получаем itemdata на основе выбранного индекса
                var selectedItemData = itemDataArray[currentImageIndex].Trim();

                // Вызов GiveReward для премиальной награды
                GiveReward(player, 
                         premiumReward.id, 
                         premiumReward.type, 
                         premiumReward.itemid, 
                         selectedItemData, 
                         premiumReward.sellprice, 
                         premiumReward.count, 
                         premiumReward.gender,
                         currentImageIndex);

                // Обновляем прогресс наград: отмечаем, что премиальная награда получена
                rewardProgress.premium_claimed = true;
                rewardProgress.last_claim_date = currentDate; // Обновляем дату получения награды
                await db.UpdateAsync(rewardProgress);

                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText("Вы успешно забрали премиальную награду за этот день, награду можно забрать в F2 хранилище!"), 5000);
            }
            else
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Премиальная награда за этот день не найдена!"), 3000);
            }
        }
        else
        {
            var regularReward = await db.daily_rewards.FirstOrDefaultAsync(r => r.id == rewardProgress.day);
            if (regularReward != null)
            {
                // Разделяем itemdata на массив
                var itemDataArray = regularReward.itemdata.Split(',');

                // Проверяем, что индекс находится в допустимых пределах
                if (currentImageIndex < 0 || currentImageIndex >= itemDataArray.Length)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Неверный индекс изображения."), 3000);
                    return;
                }

                // Получаем itemdata на основе выбранного индекса
                var selectedItemData = itemDataArray[currentImageIndex].Trim();

                // Вызов GiveReward для обычной награды
                GiveReward(player, 
                         regularReward.id, 
                         regularReward.type, 
                         regularReward.itemid, 
                         selectedItemData, 
                         regularReward.sellprice, 
                         regularReward.count, 
                         regularReward.gender,
                         currentImageIndex);

                // Обновляем прогресс наград: отмечаем, что обычная награда получена
                rewardProgress.claimed = true;
                rewardProgress.last_claim_date = currentDate; // Обновляем дату получения награды
                await db.UpdateAsync(rewardProgress);

                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText("Вы успешно забрали награду за этот день, награду можно забрать в F2 хранилище!"), 5000);
            }
            else
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Награда за этот день не найдена!"), 3000);
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка при выдаче награды: {ex.Message}");
    }
}




[CustomEvent("server.buy.reward.pass")]
public static async Task BuyPremiumPass(ExtPlayer player)
{
    try
    {
        await using var db = new ServerBD("MainDB");

        var playerUUID = player.GetUUID();
                var rewardProgress = await db.daily_rewards_list
            .Where(item => item.uuid == playerUUID)
            .FirstOrDefaultAsync();

        if (rewardProgress.premium_rewards)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("У вас уже приобритен ежедневный премиум пропуск"), 3000);
            return;
        }

        // Check if the player already has the premium pass set in their data
        if (!player.GetData<bool>("DailyRewardPremiumPass"))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Не замечено платежа на сумму 1500р"), 3000);
            return;
        }



        if (rewardProgress == null)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Error 405"), 3000);
            return;
        }

        // Define the price for the premium pass (example: 1000 currency units)
        // int premiumPassPrice = 1000;

        // // Check if the player has enough money
        // if (player.GetMoney() < premiumPassPrice)
        // {
        //     Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("You do not have enough money to buy the premium pass."), 3000);
        //     return;
        // }

        // Update the premium pass status in the database and set player data
        rewardProgress.premium_rewards = true;
        await db.UpdateAsync(rewardProgress);

        // Set the player's data to indicate they have purchased the premium pass
        player.SetData("DailyRewardPremiumPass", false);

        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText("Вы успешно приобрели ежедневный премиум пропуск!"), 5000);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error during premium pass purchase: {ex.Message}");
    }
}


[CustomEvent("server.sell.item")]
public static async Task SellItem(ExtPlayer player, string id, int currentImageIndex, int type)
{
    try
    {
   //     Console.WriteLine("");
        await using var db = new ServerBD("MainDB");

        var playerUUID = player.GetUUID();
        var currentDate = DateTime.UtcNow.Date;

        // Find the reward progress for the player
        var rewardProgress = await db.daily_rewards_list
            .Where(item => item.uuid == playerUUID)
            .FirstOrDefaultAsync();

        if (rewardProgress == null)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Error 405"), 3000);
            return;
        }

        bool isPremium = type == 1; // Проверяем, является ли тип премиальной наградой

        // Проверяем, была ли награда уже продана
        if ((isPremium && rewardProgress.premium_claimed) || (!isPremium && rewardProgress.claimed))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Вы уже продали награду за этот день."), 3000);
            return;
        }

        // Переменная для хранения награды
        object reward = null;

        // Находим награду в зависимости от типа
        if (isPremium)
        {
            reward = await db.daily_rewards_premium.FirstOrDefaultAsync(r => r.id == rewardProgress.day);
        }
        else
        {
            reward = await db.daily_rewards.FirstOrDefaultAsync(r => r.id == rewardProgress.day);
        }

        if (reward != null)
        {
            string itemdata;
            int sellprice;
            int count;
            string rewardType;
            int itemid;
            bool gender;

            // Извлекаем данные в зависимости от типа награды
            if (isPremium)
            {
                var premiumReward = (daily_rewards_premium)reward;
                itemdata = premiumReward.itemdata;
                sellprice = premiumReward.sellprice;
                count = premiumReward.count;
                rewardType = premiumReward.type;
                itemid = premiumReward.itemid;
                gender = premiumReward.gender;
            }
            else
            {
                var regularReward = (daily_rewards)reward;
                itemdata = regularReward.itemdata;
                sellprice = regularReward.sellprice;
                count = regularReward.count;
                rewardType = regularReward.type;
                itemid = regularReward.itemid;
                gender = regularReward.gender;
            }

            // Разделяем itemdata на массив
            var itemDataArray = itemdata.Split(',');

            // Проверяем, что индекс находится в допустимых пределах
            if (currentImageIndex < 0 || currentImageIndex >= itemDataArray.Length)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Error 507 image."), 3000);
                return;
            }

            // Получаем itemdata на основе выбранного индекса
            var selectedItemData = itemDataArray[currentImageIndex].Trim();

            // Рассчитываем общую стоимость на основе sellprice и count
            // var totalPrice = sellprice * count;

            // Добавляем общую стоимость в баланс игрока
            UpdateData.Aquacoins(player, sellprice, "Продажа наград с ежедневного пропуска");
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText($"Вы получили {sellprice} AC за продажу награды!"), 3000);

            // Обновляем прогресс наград: отмечаем, что награда продана
            if (isPremium)
            {
                rewardProgress.premium_claimed = true;
            }
            else
            {
                rewardProgress.claimed = true;
            }

            rewardProgress.last_claim_date = currentDate; // Обновляем дату последней продажи
            await db.UpdateAsync(rewardProgress);

           // Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText($"Вы успешно продали предмет за {totalPrice}! Деньги были добавлены на ваш счет."), 5000);
        }
        else
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Error 455"), 3000);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error during item sale: {ex.Message}");
        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText("Произошла ошибка при продаже предмета."), 3000);
    }
}



private static void GiveReward(ExtPlayer player, int id, string type, int itemid, string itemdata, int sellprice, int count, bool gender, int currentImageIndex)
{
    try
    {
        var characterData = player.GetCharacterData();
        if (characterData == null) return;

    //    Console.WriteLine($"int {id}, string {type}, int {itemid}, string {itemdata}, int {sellprice}, int {count}, bool {gender}");

        switch (type.ToLower())
        {
            case "donateac":
            UpdateData.Aquacoins(player, count, "Ежедневная награда");
                break;

            case "money":
            MoneySystem.Wallet.Change(player, count);
                break;
            case "donaterb":
            UpdateData.RedBucks(player, count, "Ежедневная награда");
                break;

            case "weaponskin":
             //   player.SendChatMessage($"Ваш скин изменен на ID {itemdata}.");
            Chars.Repository.AddNewItemWarehouse(player, (ItemId)itemid, count, itemdata);
                break;
            case "armorskin":
            Chars.Repository.AddNewItemWarehouse(player, (ItemId)itemid, count, itemdata);
                break;  

            case "car":
            Chars.Repository.AddNewItemWarehouse(player, (ItemId)itemid, count, itemdata);
                break; 

            case "itemid": // itemid
                Chars.Repository.AddNewItemWarehouse(player, (ItemId)itemid, count, itemdata);
                break;       
            case "bags": 
                Chars.Repository.AddNewItemWarehouse(player, (ItemId)itemid, count, itemdata);
                break; 
            case "icon": 
                player.SetData("ReplenishedMin9999", true);
                Donate.PurchaseVip(player, 1);
                break;         
                
            default:
                Chars.Repository.AddNewItemWarehouse(player, (ItemId)itemid, count, itemdata);
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка при выдаче награды: {ex.Message}");
        player.SendChatMessage("Произошла ошибка при выдаче награды.");
    }
}



//server.open.daily.rewards
[CustomEvent("server.open.daily")]
public static async Task OpenDailyRewards(ExtPlayer player, int type)
{
    try
    {
        await using var db = new ServerBD("MainDB");

        var playerUUID = player.GetUUID();
        var currentDate = DateTime.UtcNow.Date;
        var playerLogin = player.AccountData.Login;

        // Найти прогресс наград для игрока
        var rewardProgress = await db.daily_rewards_list
            .Where(item => item.uuid == playerUUID)
            .FirstOrDefaultAsync();

        if (rewardProgress == null)
        {
            // Проверяем, существует ли запись с таким логином в daily_rewards_list
            var existingLogin = await db.daily_rewards_list
                .Where(item => item.account == playerLogin)
                .FirstOrDefaultAsync();

            if (existingLogin != null)
            {
                Console.WriteLine($"existingLogin duplication");
                return;
            }

            // Создаем новую запись для игрока, если её нет и логин уникален
            rewardProgress = new daily_rewards_list
            {
                uuid = playerUUID,
                day = 1,
                claimed = false,
                premium_claimed = false,
                last_claim_date = currentDate,
                account = playerLogin
            };

            await db.InsertAsync(rewardProgress);
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText("Начинаем с первого дня!"), 3000);
        }
        else
        {
            // Приведение last_claim_date к DateTime (если нужно) и сравнение разницы дней
            var lastClaimDate = rewardProgress.last_claim_date.Date; // Преобразуем к дате без времени
            var daysSinceLastClaim = (currentDate - lastClaimDate).Days;

            //Console.WriteLine($"currentDate: {currentDate}, lastClaimDate: {lastClaimDate}, daysSinceLastClaim: {daysSinceLastClaim}");

            if (daysSinceLastClaim == 1) // Если прошел ровно один день
            {
                rewardProgress.day += 1; // Увеличиваем день
                rewardProgress.claimed = false; // Сбрасываем статус награды
                rewardProgress.premium_claimed = false; // Сбрасываем статус награды
                rewardProgress.last_claim_date = currentDate; // Обновляем дату последнего получения

                await db.UpdateAsync(rewardProgress); // Обновляем прогресс в базе данных
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText($"Добро пожаловать! Сегодня ваш день {rewardProgress.day}"), 3000);
            }
            else if (daysSinceLastClaim > 1) // Если прошло больше одного дня
            {
                rewardProgress.day = 1; // Сбрасываем на первый день
                rewardProgress.claimed = false; // Сбрасываем статус награды
                rewardProgress.premium_claimed = false; // Сбрасываем статус награды
                rewardProgress.last_claim_date = currentDate; // Обновляем дату последнего получения

                await db.UpdateAsync(rewardProgress); // Обновляем прогресс в базе данных
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText("Вы пропустили несколько дней, прогресс сброшен на первый день"), 3000);
            }
            else if (rewardProgress.claimed)
            {
                // Если награда уже была забрана сегодня
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText($"Сегодня ваш день {rewardProgress.day}, награда уже забрана"), 3000);
            }
            else
            {
                // Если награда за сегодня еще не была забрана
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText($"Сегодня ваш день {rewardProgress.day}, у вас есть возможность забрать награду"), 3000);
            }
        }

        if (type == 2)
            {
            await OpenDailyMenu(player, rewardProgress.day);
            }
        // Открываем меню наград только если есть награда для получения
         if (!rewardProgress.claimed)
         {
            await OpenDailyMenu(player, rewardProgress.day);
         }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка при открытии наград: {ex.Message}");
        player.SendChatMessage("Произошла ошибка при открытии наград.");
    }
}






    }
}