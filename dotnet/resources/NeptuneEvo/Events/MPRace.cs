using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using GTANetworkAPI;
using Localization;
using NeptuneEvo;
using NeptuneEvo.Character;
using NeptuneEvo.Chars;
using NeptuneEvo.Core;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using NeptuneEvo.MoneySystem;
using NeptuneEvo.Players;
using NeptuneEvo.VehicleData.LocalData.Models;
using Redage.SDK;
using Telegram.Bot.Types;

public class RaceManager : Script
{
    private static Timer raceTimer = null;  // Таймер для отсчета времени до старта гонки
    private static Timer eventTimer = null; // Таймер для завершения гонки через 7 минут
    private static DateTime raceStartTime;
    private static Dictionary<string, RaceData> races = new Dictionary<string, RaceData>();
    private static Dictionary<ExtPlayer, (string raceName, int checkpointIndex)> playerCheckpoints = new Dictionary<ExtPlayer, (string, int)>();
    private static int rewardAmount = 1000;
    private static List<ExtPlayer> finishedPlayers = new List<ExtPlayer>();
    private static Dictionary<ExtPlayer, Vector3> playerOriginalPositions = new Dictionary<ExtPlayer, Vector3>();

    bool donateEnabled = false;
    bool healOnTeleport = false;

    [Command("openmenus")]
    public void OpenDailyMenu2(ExtPlayer player)
    {

        Trigger.ClientEvent(player, "client.open.casino");
    }


    [Command("checkplayerpositions")]
    public void CheckPlayerPositions(ExtPlayer player)
    {
        if (playerOriginalPositions.Count == 0)
        {
            player.SendChatMessage("Словарь playerOriginalPositions пуст!");
            return;
        }

        foreach (var entry in playerOriginalPositions)
        {
            ExtPlayer p = entry.Key;
            Vector3 position = entry.Value;
            player.SendChatMessage($"Игрок {p.Name} - Исходная позиция: {position.X}, {position.Y}, {position.Z}");
        }
    }

    public RaceManager()
    {
        InitializeRaces();
    }

    private void InitializeRaces()
    {
        races["Saspa"] = new RaceData(
            new List<Vector3>
            {
                new Vector3(1873.1141, 2648.6753, 45.560364),  // 1
                new Vector3(1860.122, 2701.2092, 45.825367),   // 2
                new Vector3(1820.6616, 2746.5068, 45.82727),   // 3
                new Vector3(1725.4791, 2773.4285, 45.81566),   // 4
                new Vector3(1645.0345, 2799.5984, 41.065285),  // 5
                new Vector3(1580.4115, 2781.8928, 38.4854),    // 6
                new Vector3(1488.4879, 2725.925, 37.730045),   // 7
                new Vector3(1460.2142, 2679.8694, 42.31299),   // 8
                new Vector3(1380.9218, 2593.4224, 38.11466),   // 9
                new Vector3(1398.37, 2545.4993, 40.522778),    // 10
                new Vector3(1432.0542, 2452.7307, 52.425022),  // 11
                new Vector3(1402.7557, 2379.427, 67.28439),    // 12
                new Vector3(1420.6438, 2316.9678, 74.714386),  // 13
                new Vector3(1490.7863, 2172.353, 84.91485),    // 14
                new Vector3(1506.1542, 2063.7322, 94.68649),   // 15
                new Vector3(1483.4019, 1872.3362, 107.041954), // 16
                new Vector3(1500.5087, 1744.7023, 109.0169),   // 17
                new Vector3(1502.8397, 1635.3076, 112.427895), // 18
                new Vector3(1508.3867, 1409.0006, 100.24924),  // 19
                new Vector3(1613.71, 1216.9586, 85.48658),     // 20
                new Vector3(1599.525, 1086.7662, 81.13055)     // 21
            },
            new List<(Vector3, float)>
            {
                (new Vector3(1855.1915, 2606.818, 45.563454), 1.6784887f),

            }
        );

        races["Chiliad"] = new RaceData(
        new List<Vector3>
        {
            new Vector3(-1500.1057, 4948.385, 64.21193),
            new Vector3(-1521.1433, 4914.945, 65.52765),
            new Vector3(-1565.4221, 4859.1523, 59.678493),
            new Vector3(-1585.9071, 4763.0225, 50.56693),
            new Vector3(-1560.6641, 4735.9526, 50.59462),
            new Vector3(-1489.7008, 4788.249, 74.296616),
            new Vector3(-1374.7456, 4798.2876, 127.06914),
            new Vector3(-1309.5573, 4849.61, 144.63324),
            new Vector3(-1263.0518, 4847.4634, 161.3856),
            new Vector3(-1174.4955, 4854.451, 193.04422),
            new Vector3(-1065.7114, 4789.947, 232.19244),
            new Vector3(-991.6702, 4717.4688, 255.38008),
            new Vector3(-920.8686, 4761.004, 289.47168),
            new Vector3(-838.6083, 4886.2935, 281.0395),
            new Vector3(-749.84216, 4794.8926, 228.91655),
            new Vector3(-667.17145, 4732.067, 239.20464),
            new Vector3(-567.20416, 4745.213, 215.07098),
            new Vector3(-427.7377, 4732.3623, 252.29286),
            new Vector3(-427.7377, 4732.3623, 252.29286),
            new Vector3(-290.96222, 4687.527, 238.74234),
            new Vector3(-375.07492, 4910.514, 193.79909),
            new Vector3(-336.87262, 4996.5107, 221.36632),
            new Vector3(-283.41736, 4951.921, 260.30222),
            new Vector3(-226.41599, 4904.715, 311.552),
            new Vector3(-124.19052, 4922.7607, 360.54828),
            new Vector3(-29.398727, 5013.7544, 423.37286),
            new Vector3(21.372429, 5044.2637, 454.30014),
            new Vector3(94.269745, 5030.745, 467.70685),
            new Vector3(114.01961, 5151.797, 523.7282),
            new Vector3(145.01979, 5184.529, 551.1748),
            new Vector3(192.06741, 5233.9385, 585.4298),
            new Vector3(233.10333, 5304.499, 620.5042),
            new Vector3(334.01447, 5432.4194, 666.8822),
            new Vector3(426.80957, 5505.3115, 742.73267),
            new Vector3(502.624, 5555.166, 780.0251)
        },
        new List<(Vector3, float)>
        {
            (new Vector3(-1485.6704, 5019.3013, 62.63465), -159.39874f)
        }
    );

    }

     [Command("cancelrace", Alias = "cancelr")]
    public void CancelRace(ExtPlayer player)
    {
        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы отменили гонку!", 3000);
        EndRace("Гонка была отменена администратором!");
    }

        public static void CancelRacebyServer()
        {
            EndRace("Гонка была завершена");
        }

    [CustomEvent("server.race.menu")]
    public void StartRace(ExtPlayer player, string raceName, string vehicleModel, string MoneyWinner, bool donateEnabled1, bool healOnTeleport1, bool isArmor, bool isHeal, bool isWeapon)
    {
        if (!races.ContainsKey(raceName))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Такой локации не существует, пересмотрите RaceData races!", 3000);
            return;
        }

        if (raceTimer != null)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Гонка уже запущена! Дождитесь окончание гонки или отмените её что бы начать новую!", 3000);
            return;
        }

        if(donateEnabled1 == true)
        {
            if (!CommandsAccess.CanUseCmd(player, AdminCommands.Giveaquacoins)) return;
            donateEnabled = true;
        }
        else
        {
            donateEnabled = false;
        }

        if (int.TryParse(MoneyWinner, out int money))
        {
            rewardAmount = money;  // Преобразуем строку в число и присваиваем
        }
        else
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Некорректное значение для выигрыша!", 3000);
            return;
        }

        if(healOnTeleport1 == true)
        {
            healOnTeleport = true;
        }
        else
        {
            healOnTeleport = false;
        }
        var prizeType = donateEnabled1 ? "АС" : "$";
        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы запустили гонки {raceName} на {vehicleModel} приз: {rewardAmount} {prizeType}", 4000);
        var message = $"Администратор {player.Name} запустил RACE локация:{raceName}, транспорт: {vehicleModel}, призовой фонд: {MoneyWinner} {prizeType}";
        NAPI.Chat.SendChatMessageToPlayer(player, $"!{{#FFD900}}[RACE] {message}");


        races[raceName].VehicleModel = vehicleModel;
        raceStartTime = DateTime.Now.AddSeconds(10);
        raceTimer = new Timer(1000);
        raceTimer.Elapsed += (sender, e) => UpdateRaceTimer();
        raceTimer.AutoReset = true;
        raceTimer.Start();

        eventTimer = new Timer(1000 * 60 * 2);
        eventTimer.Elapsed += (sender, e) => CancelRacebyServer();
        eventTimer.Start();

        foreach (var participant in races[raceName].Players)
        {
            Trigger.ClientEvent(participant, "freeze", true);
        }

        player.SendChatMessage($"Гонка {raceName} начнется через 10 секунд! Вы участвуете на {vehicleModel}!");
    }

    [Command("joinrace")]
    public void JoinRace(ExtPlayer player, string raceName)
    {
        var characterData = player.GetCharacterData();

        if (characterData == null) return;

        if (raceTimer == null)
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Телепорт закрыт!", 3000);
            return;
        }

        if (!races.ContainsKey(raceName))
        {
            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Такой гонки не существует!", 3000);
            return;
        }

        var targetSessionData = player.GetSessionData();

        if (targetSessionData == null) return;
        if (!player.IsCharacterData() || targetSessionData.DeathData.IsDying || 100 < 0 || 0 > 100) return;

        if(healOnTeleport == true)
        {
            NAPI.Player.SetPlayerHealth(player, 100);
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "[RACE MP] изменил Вам уровень здоровья на 100.", 3000);
        }
        else
        {
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Heal HP - Отключено", 3000);
        }
    
        var race = races[raceName];

        // Сохраняем текущую позицию игрока перед телепортом
        playerOriginalPositions[player] = player.Position;

        playerCheckpoints[player] = (raceName, 0);
        TeleportPlayerToRace(player, raceName);
        SetNextCheckpoint(player);
        
        // Замораживаем игрока и отправляем ему оставшееся время
        Trigger.ClientEvent(player, "freeze", true);
        Trigger.ClientEvent(player, "blockMove", true);
        int secondsRemaining = (int)(raceStartTime - DateTime.Now).TotalSeconds;
        Trigger.ClientEvent(player, "updateRaceTimer", secondsRemaining);
    }

    public static void TeleportPlayerToRace(ExtPlayer player, string raceName)
    {
        // Получаем информацию о гонке по ее имени
        var race = races[raceName];
        
        // Получаем индекс игрока и рассчитываем позицию для спауна
        int playerIndex = race.Players.Count;
        var (spawnPosition, heading) = race.SpawnPoints[playerIndex % race.SpawnPoints.Count];

        // Телепортируем игрока на стартовую позицию
        NAPI.Entity.SetEntityPosition(player, spawnPosition);

        // Даем небольшой промежуток времени на прогрузку
        NAPI.Task.Run(() =>
        {
            // Используем модель автомобиля из гонки
            var vehicleModel = race.VehicleModel;

            // Спавним машину с моделью, указанной в гонке
            var vehicle = (ExtVehicle)VehicleStreaming.CreateVehicle(
                NAPI.Util.GetHashKey(vehicleModel), spawnPosition, heading, 0, 0, "RACE", acc: VehicleAccess.Event,
                by: player.Name, petrol: 9999, engine: true);

            // Сажаем игрока в только что созданный автомобиль
            player.SetIntoVehicle(vehicle, 0);
        }, 1000); // Задержка в 1000 миллисекунд (1 секунда)
    }

    public void SetNextCheckpoint(ExtPlayer player)
    {
        if (!playerCheckpoints.ContainsKey(player))
            return;

        var (raceName, checkpointIndex) = playerCheckpoints[player];
        var race = races[raceName];

        // Проверяем, является ли это финальным чекпоинтом
        if (checkpointIndex >= race.Checkpoints.Count)
        {
            Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/majsound/skill_up.ogg");
            Trigger.ClientEvent(player, "CreateOrUpdateFinishCheckpoint");
            AwardPlayerForFinishing(player);
            return;
        }

        // Если не финальный чекпоинт, играем другой звук
        Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/majsound/notification3.ogg");

        // Создаем или обновляем чекпоинт
        Vector3 checkpointPos = race.Checkpoints[checkpointIndex];
        Trigger.ClientEvent(player, "CreateOrUpdateCheckpoint", checkpointPos.X, checkpointPos.Y, checkpointPos.Z);
        Trigger.ClientEvent(player, "createWaypoint", checkpointPos.X, checkpointPos.Y, checkpointPos.Z);
    }

    [CustomEvent("OnPlayerEnterCheckpoint")]
    public void OnPlayerEnterCheckpoint(ExtPlayer player)
    {
        if (!playerCheckpoints.ContainsKey(player))
            return;

        var (raceName, checkpointIndex) = playerCheckpoints[player];
        if (checkpointIndex < races[raceName].Checkpoints.Count)
        {
            playerCheckpoints[player] = (raceName, checkpointIndex + 1);
            SetNextCheckpoint(player);
        }
    }

    private void AwardPlayerForFinishing(ExtPlayer player)
{
    if (finishedPlayers.Count < 3)
    {
        int place = finishedPlayers.Count + 1;
        finishedPlayers.Add(player);


        // If donateEnabled is true, send as donation
        if (donateEnabled)
        {
            // Handle donation-specific logic here
            // For example, send the reward via the donation system
            UpdateData.Aquacoins(player, +rewardAmount, "Race Donate");
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Поздравляем! Вы заняли {place}-е место и получили {rewardAmount}AC!", 10000);
        }
        else
        {
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Поздравляем! Вы заняли {place}-е место и получили {rewardAmount}$!", 10000);
            Wallet.Change(player, +rewardAmount);
        }

        foreach (var p in playerCheckpoints.Keys)
        {
            NAPI.Chat.SendChatMessageToAll($"!{{#FFD900}}[RACE] Игрок {player.Name} финишировал и занял {place}-е место!");
        }
    }
    else
    {
        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Спасибо за участие! Надеемся, что в следующий раз вы попадете в призовое место!", 10000);
    }

    if (finishedPlayers.Count == 3)
    {
        foreach (var p in playerCheckpoints.Keys)
        {
            Trigger.ClientEvent(p, "openDialog", "RACE_END", "Уже есть 3 побидителя. Хотите покинуть гонку? Если хотите продолжить заед нажмите Отмена.");
        }
    }
}



    [Command("leaverace")]
    public void LeaveRace(ExtPlayer player)
    {
        if (!playerCheckpoints.ContainsKey(player))
        {
            player.SendChatMessage("Вы не участвуете в гонке!");
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Вы не участвуете в гонке!", 2000);
            return;
        }

        playerCheckpoints.Remove(player);

        // Возвращаем игрока на исходную позицию
        if (playerOriginalPositions.ContainsKey(player))
        {
            Vector3 originalPos = playerOriginalPositions[player];
            NAPI.Entity.SetEntityPosition(player, originalPos);
            playerOriginalPositions.Remove(player);
        }

        player.SendChatMessage("Вы покинули гонку.");
        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Вы покинули гонку.", 2000);
            
        Trigger.ClientEvent(player, "CreateOrUpdateFinishCheckpoint");

        Trigger.ClientEvent(player, "clearRaceTimer");
    }




        // NAPI.Chat.SendChatMessageToPlayer(player, "!{#FFD900}[ВЗХ] МЕРОПРИЯТИЕ ВОЙНА ЗА ХАМЕРЫ ЗАКОНЧЕНО!");
        // NAPI.Chat.SendChatMessageToPlayer(player, "!{#FFD900}[ВЗХ] МЕРОПРИЯТИЕ ВОЙНА ЗА ХАМЕРЫ ЗАКОНЧЕНО!");
       public static void UpdateRaceTimer()
    {
        TimeSpan timeRemaining = raceStartTime - DateTime.Now;
        int secondsRemaining = (int)timeRemaining.TotalSeconds;

        if (secondsRemaining > 0)
        {
            foreach (var player in playerCheckpoints.Keys.ToList())
            {
                Trigger.ClientEvent(player, "updateRaceTimer", secondsRemaining);
            }
        }
        else
        {
            foreach (var player in playerCheckpoints.Keys.ToList())
            {
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Старт!", 2000);
                Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/majsound/radar.ogg");
                Trigger.ClientEvent(player, "freeze", false);
                Trigger.ClientEvent(player, "blockMove", false);
            }
            raceTimer?.Stop();
            raceTimer = null;
        }
    }

public static void EndRace(string message)
{
    foreach (var player in playerCheckpoints.Keys.ToList())
    {
        NAPI.Chat.SendChatMessageToAll($"!{{#FFD900}}[RACE] {message}");
        
        if (playerOriginalPositions.ContainsKey(player))
        {
            Vector3 originalPos = playerOriginalPositions[player];

            // Переносим SetEntityPosition в главный поток
            NAPI.Task.Run(() =>
            {
                NAPI.Entity.SetEntityPosition(player, originalPos);
            });

            playerOriginalPositions.Remove(player);
        }
        
        Trigger.ClientEvent(player, "clearRaceTimer");
    }

    playerCheckpoints.Clear();
    finishedPlayers.Clear();
    raceTimer?.Stop();
    eventTimer?.Stop();
    raceTimer = null;
    eventTimer = null;
}


    public class RaceData
    {
        public string VehicleModel { get; set; }  
        public List<Vector3> Checkpoints { get; }
        public List<(Vector3 position, float heading)> SpawnPoints { get; }
        public List<ExtPlayer> Players { get; }

        public RaceData(List<Vector3> checkpoints, List<(Vector3, float)> spawnPoints)
        {
            Checkpoints = checkpoints;
            SpawnPoints = spawnPoints;
            Players = new List<ExtPlayer>();
            VehicleModel = "infernus";
        }
    }
}