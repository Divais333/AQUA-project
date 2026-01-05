using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Fractions.Table.Player
{
    public class Events : Script
    {
        [CustomEvent("server.frac.main.mainLoad")]
        public void MainLoad(ExtPlayer player) => 
            Repository.MainLoad(player);
        
        [CustomEvent("server.frac.main.membersLoad")]
        public void GetMembers(ExtPlayer player) => 
            Repository.GetMembers(player);
        
        [CustomEvent("server.frac.main.invitePlayer")]
        public void InvitePlayer(ExtPlayer player, string name) => 
            Repository.InvitePlayer(player, name);
        
        [CustomEvent("server.frac.main.addPlayerScore")]
        public void AddPlayerScore(ExtPlayer player, int uuid, int value) => 
            Repository.AddPlayerScore(player, uuid, value);
        
        
        [CustomEvent("server.frac.main.reprimand")]
        public void Reprimand(ExtPlayer player, int uuid, string name, string text) => 
            Repository.Reprimand(player, uuid, name, text);  
        
        [CustomEvent("server.frac.main.avatar")]
        public void Avatar(ExtPlayer player, string url) => 
            Repository.Avatar(player, url);   
        
        [CustomEvent("server.frac.main.leave")]
        public void Leave(ExtPlayer player) => 
            Repository.Leave(player);   
        
    }
}