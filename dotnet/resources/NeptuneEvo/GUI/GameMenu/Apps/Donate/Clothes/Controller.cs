using GTANetworkAPI;
using NeptuneEvo.Handles;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.GUI.GameMenu.Apps.Donate.Clothes
{
    public class Controller
    {
        [CustomEvent("server.game_menu.app_donate.clothes.buy")]
        public void OnBuy(ExtPlayer player, int clothesId, int textureId)
            => DonateApp_Clothes.OnEvent(player, clothesId, textureId);
    }
}
