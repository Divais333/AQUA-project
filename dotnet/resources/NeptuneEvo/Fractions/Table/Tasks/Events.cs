using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Fractions.Table.Tasks
{
    public class Events : Script
    {
        [CustomEvent("server.frac.main.tasksMyLoad")]
        public void TasksMyLoad(ExtPlayer player) => 
            Repository.TasksMyLoad(player);
        [CustomEvent("server.frac.main.tasksLoad")]
        public void TasksLoad(ExtPlayer player) => 
            Repository.TasksLoad(player);
        
        [CustomEvent("server.frac.main.missionsLoad")]
        public void MissionsLoad(ExtPlayer player) => 
            Repository.MissionsLoad(player);
        
        [CustomEvent("server.frac.main.missionUse")]
        public void MissionUse(ExtPlayer player, int index) => 
            Repository.MissionUse(player, index);
        
        
    }
}