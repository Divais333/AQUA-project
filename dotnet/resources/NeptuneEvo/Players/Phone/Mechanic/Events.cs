using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Players.Phone.Mechanic
{
    public class Events : Script
    {
        [CustomEvent("server.phone.mech.order")]
        public void OnOrder(ExtPlayer player) => Repository.OnOrder(player);
        [CustomEvent("server.phone.mech.cancel")]
        public void OnCancel(ExtPlayer player) => Repository.OnCancel(player);
    }
}