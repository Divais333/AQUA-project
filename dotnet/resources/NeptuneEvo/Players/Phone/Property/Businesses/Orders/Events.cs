using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Players.Phone.Property.Businesses.Orders
{
    public class Events : Script
    {
        [CustomEvent("server.phone.truck.load")]
        public void Open(ExtPlayer player) => Repository.Open(player);
        
        [CustomEvent("server.phone.truck.take")]
        public void Take(ExtPlayer player, int uid) => Repository.Take(player, uid);
        
        [CustomEvent("server.phone.truck.cancel")]
        public void Cancel(ExtPlayer player) => Repository.Cancel(player);
    }
}