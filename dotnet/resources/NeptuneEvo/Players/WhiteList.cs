using System;
using System.Collections.Generic;
using System.Linq;
using NeptuneEvo.Core;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Players
{
    public class WhiteList
    {
        public static List<string> Logins = new List<string>();

        public static bool Check(ExtPlayer player, string login)
        {
            if (login == String.Empty)
                return true;
            
            login = login.ToLower();

            if (Logins.Count > 0 && !Logins.Any(l => l.ToLower() == login))
            {
                Trigger.ClientEvent(player, "restart", "Server Maintenance is active. Please contact the Chief Administrator for access :)");
                
                var sessionData = player.GetSessionData();
                if (sessionData != null)
                {
                    Trigger.Dimension(player, Dimensions.RequestPrivateDimension(sessionData.Value));
                    
                    var auntificationData = sessionData.AuntificationData;

                    auntificationData.IsBlockAuth = true;
                }
                
                GTANetworkAPI.NAPI.Task.Run(() => { try { player.Kick(); } catch { } }, 2000);

                
                return false;
            }

            return true;
        }
    }
}