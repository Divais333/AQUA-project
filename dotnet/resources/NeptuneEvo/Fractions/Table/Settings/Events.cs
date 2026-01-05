using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Fractions.Table.Settings
{
    public class Events : Script
    {
        [CustomEvent("server.frac.main.updateStock")]
        public void UpdateStock(ExtPlayer player) => 
            Repository.UpdateStock(player);
        
        [CustomEvent("server.frac.main.updateGunStock")]
        public void UpdateGunStock(ExtPlayer player) => 
            Repository.UpdateGunStock(player);
    }
}