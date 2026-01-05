using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Fractions.Table.Rank
{
    public class Events : Script
    {
        [CustomEvent("server.frac.main.rankAccessLoad")]
        public void RankAccessLoad(ExtPlayer player, int id) => 
            Repository.RankAccessLoad(player, id);
        
        [CustomEvent("server.frac.main.updateRankAccess")]
        public void UpdateRankAccess(ExtPlayer player, int id, string json) => 
            Repository.UpdateRankAccess(player, id, json);
        
        [CustomEvent("server.frac.main.updateRankName")]
        public void UpdateRankName(ExtPlayer player, int id, string name) => 
            Repository.UpdateRankName(player, id, name);
        
        [CustomEvent("server.frac.main.updateRankScore")]
        public void UpdateRankScore(ExtPlayer player, int id, int score) => 
            Repository.UpdateRankScore(player, id, score);

        [CustomEvent("server.frac.main.deletePlayer")]
        public void DeletePlayer(ExtPlayer player, int uuid) => 
            Repository.DeletePlayer(player, uuid);
        
        [CustomEvent("server.frac.main.updateMemberRankAccess")]
        public void UpdateMemberRankAccess(ExtPlayer player, int uuid, string json) => 
            Repository.UpdateMemberRankAccess(player, uuid, json);
        
        [CustomEvent("server.frac.main.updatePlayerRank")]
        public void UpdatePlayerRank(ExtPlayer player, int uuid, int rank) => 
            Repository.UpdatePlayerRank(player, uuid, rank);
        
        [CustomEvent("server.frac.main.defaultRanks")]
        public void DefaultRanks(ExtPlayer player) => 
            Repository.DefaultRanks(player);
    }
}