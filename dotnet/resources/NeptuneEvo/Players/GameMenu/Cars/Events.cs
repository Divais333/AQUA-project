using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Players.GameMenu.Cars
{
    public class Events : Script
    {
        [CustomEvent("server.gamemenu.cars.load")]
        public void GetData(ExtPlayer player) => Repository.GetCarData(player);
    }
}