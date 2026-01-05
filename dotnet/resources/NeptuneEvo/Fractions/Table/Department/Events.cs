using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Fractions.Table.Department
{
    public class Events : Script
    {
        [CustomEvent("server.frac.main.departmentsLoad")]
        public void DepartmentsLoad(ExtPlayer player) => 
            Repository.DepartmentsLoad(player);
        
        [CustomEvent("server.frac.main.createDepartment")]
        public void CreateDepartment(ExtPlayer player, string name, string tag) => 
            Repository.CreateDepartment(player, name, tag);
        
        [CustomEvent("server.frac.main.updateDepartment")]
        public void UpdateDepartment(ExtPlayer player, int index, string name, string tag) => 
            Repository.UpdateDepartment(player, index, name, tag);

        [CustomEvent("server.frac.main.removeDepartment")]
        public void RemoveDepartment(ExtPlayer player, int index) => 
            Repository.RemoveDepartment(player, index);
        
        [CustomEvent("server.frac.main.departmentLoad")]
        public void DepartmentLoad(ExtPlayer player, int index) => 
            Repository.DepartmentLoad(player, index);
        
        [CustomEvent("server.frac.main.departmentRankLoad")]
        public void DepartmentRankLoad(ExtPlayer player, int index) => 
            Repository.DepartmentRankLoad(player, index);

        [CustomEvent("server.frac.main.departmentRankAccessLoad")]
        public void DepartmentRankAccessLoad(ExtPlayer player, int index, int id) => 
            Repository.DepartmentRankAccessLoad(player, index, id);
       
        [CustomEvent("server.frac.main.updateDepartmentRankAccess")]
        public void UpdateDepartmentRankAccess(ExtPlayer player, int index, int id, string json) => 
            Repository.UpdateDepartmentRankAccess(player, index, id, json);
        
        [CustomEvent("server.frac.main.updateDepartmentRankName")]
        public void UpdateDepartmentRankName(ExtPlayer player, int index, int id, string name) => 
            Repository.UpdateDepartmentRankName(player, index, id, name);
        
        //

        [CustomEvent("server.frac.main.setLeadersDepartment")]
        public void SetLeadersDepartment(ExtPlayer player, int departmentId, string json) => 
            Repository.SetLeadersDepartment(player, departmentId, json);
        //

        [CustomEvent("server.frac.main.deletePlayerDepartment")]
        public void DeletePlayerDepartment(ExtPlayer player, int departmentId, int uuid) => 
            Repository.DeletePlayerDepartment(player, departmentId, uuid);

        [CustomEvent("server.frac.main.invitePlayerDepartment")]
        public void InvitePlayerDepartment(ExtPlayer player, int departmentId, int uuid) => 
            Repository.InvitePlayerDepartment(player, departmentId, uuid);
    }
}