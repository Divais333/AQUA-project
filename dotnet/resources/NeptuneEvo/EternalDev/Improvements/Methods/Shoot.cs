using GTANetworkAPI;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using System;

namespace NeptuneEvo.EternalDev.Improvements.Methods
{
    public class Shoot : Script
    {
        [CustomEvent("incomingDamage")]
        public static void On(ExtPlayer player, int damage)
        {
            if (!player.IsSessionData())
                return;

            player.SessionData.LastHit = DateTime.Now;
            Console.WriteLine($"incomingDamage: #{player.GetUUID()}: {damage}");
        }
    }
}
