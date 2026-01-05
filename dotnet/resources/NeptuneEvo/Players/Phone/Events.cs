using System;
using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Players.Phone
{
    public class Events : Script
    {
        [Command("phonenotify")]
        public void notify(ExtPlayer player, int number, string text)
        {
            
            Trigger.ClientEvent(player, "phone.notify", number, text, 10);
        }
        [CustomEvent("server.phone.open")]
        public void Open(ExtPlayer player)
            => Repository.Open(player);
        
        [CustomEvent("server.phone.close")]
        public void Close(ExtPlayer player)
            => Repository.Close(player);        
        [CustomEvent("server.phone.anim")]
        public void PhoneAnim(ExtPlayer player, int id)
            => Repository.PhoneAnim(player, id);
    }
}