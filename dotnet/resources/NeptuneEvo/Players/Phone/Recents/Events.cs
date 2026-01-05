using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Players.Phone.Recents
{
    public class Events : Script
    {
        [CustomEvent("server.phone.recentsClear")]
        public void RecentsClear(ExtPlayer player) => Repository.Clear(player);
    }
}