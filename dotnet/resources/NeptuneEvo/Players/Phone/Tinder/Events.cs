using GTANetworkAPI;
using NeptuneEvo.Handles;
using NeptuneEvo.Players.Phone.Tinder.Models;

namespace NeptuneEvo.Players.Phone.Tinder
{
    public class Events : Script
    {
        [CustomEvent("server.phone.tinder.load")]
        public void OnLoad(ExtPlayer player) => 
            Repository.Init(player);
        
        [CustomEvent("server.phone.tinder.action")]
        public void OnAction(ExtPlayer player, int uuid, bool isLove) => 
            Repository.OnAction(player, uuid, isLove);
        
        [CustomEvent("server.phone.tinder.save")]
        public void OnSave(ExtPlayer player, string avatar, string text, int type, bool isVisible) => 
            Repository.OnSave(player, avatar, text, (TinderType) type, isVisible);
    }
} 