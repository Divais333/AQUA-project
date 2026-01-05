using GTANetworkAPI;
using NeptuneEvo.Handles;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Jobs.Fishing
{
    public class FishingController : Script
    {
        [CustomEvent("server.fishing.minigame.end")]
        public void Event_MinigameEnd(ExtPlayer player, bool state) 
            => FishingManager.EndMinigame(player, state);

        [CustomEvent("server.fishing.store.action")]
        public void Event_StoreAction(ExtPlayer player, string category, int index, int value)
            => Store.StorePlace.OnAction(player, category, index, value);

        [ServerEvent(Event.PlayerDeath)]
        public void OnDeath(ExtPlayer player, ExtPlayer killer, uint weapon) 
            => FishingManager.Reset(player);
    }
}
