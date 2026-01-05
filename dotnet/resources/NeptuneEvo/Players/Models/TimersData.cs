using GTANetworkAPI;
using NeptuneEvo.Handles;
using System;
using System.Threading;
using NeptuneEvo.Character;

namespace NeptuneEvo.Players.Models

{
    public class TimersData
    {
        public string DeathTimer { get; set; } = null;
        public string ArrestTimer { get; set; } = null;
        public string MuteTimer { get; set; } = null;
        public string ResistTimer { get; set; } = null;
        public string LoadMatsTimer { get; set; } = null;
        public string HealTimer { get; set; } = null;
        public string SchoolTimer { get; set; } = null;
        public string WorkExitTimer { get; set; } = null;
        public string BusTimer { get; set; } = null;
        public string TestDriveTimer { get; set; } = null;
        public string AutoDCTimer { get; set; } = null;
        public string CheckInVeh { get; set; } = null;

        public string GangTimer {  get; set; } = null;
        public string ImprovementData { get; set; } = null;

        public Timer MovementRestrictionTimer { get; set; }


        public static void RestrictPlayerMovement(ExtPlayer player, Vector3 prisonPosition, float maxDistance = 25f)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                // Создаем новый таймер для отслеживания позиции игрока
                sessionData.TimersData.MovementRestrictionTimer = new Timer((state) =>
                {
                    // Проверяем дистанцию между игроком и тюремной позицией
                    float distance = player.Position.DistanceTo(prisonPosition);

                    if (distance > maxDistance)
                    {
                        // Если игрок вышел за пределы разрешенной дистанции, телепортируем его обратно в тюремную позицию
                        player.Position = prisonPosition;
                        player.SendChatMessage("Вы не можете покинуть тюремную зону! Вас вернули обратно.");
                    }
                }, null, 0, 1000); // Таймер срабатывает каждые 1000 миллисекунд (1 секунда)
            }
            catch (Exception e)
            {
                Console.WriteLine($"RestrictPlayerMovement Exception: {e.ToString()}");
            }
        }

        // Метод для остановки и удаления таймера
        public static void StopPlayerMovementRestriction(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData?.TimersData.MovementRestrictionTimer != null)
            {
                sessionData.TimersData.MovementRestrictionTimer.Change(Timeout.Infinite, Timeout.Infinite);
                sessionData.TimersData.MovementRestrictionTimer.Dispose();
                sessionData.TimersData.MovementRestrictionTimer = null; // Освобождаем ссылку на таймер
            }
        }
    }
}
