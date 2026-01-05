using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Organizations.Table.Player
{
    public class Events : Script
    {
        [CustomEvent("server.org.main.mainLoad")]
        public void MainLoad(ExtPlayer player) => 
            Repository.MainLoad(player);
        
        [CustomEvent("server.org.main.membersLoad")]
        public void GetMembers(ExtPlayer player) => 
            Repository.GetMembers(player);
        
        [CustomEvent("server.org.main.invitePlayer")]
        public void InvitePlayer(ExtPlayer player, string name) => 
            Repository.InvitePlayer(player, name);
        
        [CustomEvent("server.org.main.addPlayerScore")]
        public void AddPlayerScore(ExtPlayer player, int uuid, int value) => 
            Repository.AddPlayerScore(player, uuid, value);
        
        [CustomEvent("server.org.main.reprimand")]
        public void Reprimand(ExtPlayer player, int uuid, string name, string text) => 
            Repository.Reprimand(player, uuid, name, text);  
        
        [CustomEvent("server.org.main.avatar")]
        public void Avatar(ExtPlayer player, string url) => 
            Repository.Avatar(player, url);  
        
        
        [CustomEvent("server.org.main.leave")]
        public void Leave(ExtPlayer player) => 
            Repository.Leave(player);  
        
        [CustomEvent("server.org.main.disolver")]
        public void Disolver(ExtPlayer player) => 
            Repository.Disolver(player);   
    }
}