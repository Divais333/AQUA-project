using GTANetworkAPI;
using NeptuneEvo.Core;
using NeptuneEvo.Handles;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Anticheat
{
    public class HitBoxChecker : Script
    {
        private static readonly nLog Log = new nLog("HitBoxChecker");
        
        // Минимальный уровень админки для получения уведомлений
        private static readonly int _minLvl = 1;

        [CustomEvent("anticheat.hitBox")]
        public static void IsHitboxChanged(ExtPlayer player)
        {
            try
            {
                if (player.HasData("hitbox.notifyed")) return;
                player.SetData("hitbox.notifyed", true);

                Trigger.SendToAdmins(_minLvl, $"АТБ и Ибрагим нашли подозреваемого хитбоксера ID:({player.Value}) вызовите этого человека на проверку что бы потвердить есть у него хитбоксы или нет.");
            }
            catch(Exception ex) { Log.Write("IsHitboxChanged: " + ex.ToString()); } 
        }
    }
}
