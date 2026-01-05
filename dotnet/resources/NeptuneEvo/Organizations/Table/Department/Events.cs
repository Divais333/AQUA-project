using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Organizations.Table.Department
{
    public class Events : Script
    {
        [CustomEvent("server.org.main.departmentsLoad")]
        public void DepartmentsLoad(ExtPlayer player) => 
            Repository.DepartmentsLoad(player);
        
        [CustomEvent("server.org.main.createDepartment")]
        public void CreateDepartment(ExtPlayer player, string name, string tag) => 
            Repository.CreateDepartment(player, name, tag);
        
        [CustomEvent("server.org.main.updateDepartment")]
        public void UpdateDepartment(ExtPlayer player, int index, string name, string tag) => 
            Repository.UpdateDepartment(player, index, name, tag);

        [CustomEvent("server.org.main.removeDepartment")]
        public void RemoveDepartment(ExtPlayer player, int index) => 
            Repository.RemoveDepartment(player, index);
        
        [CustomEvent("server.org.main.departmentLoad")]
        public void DepartmentLoad(ExtPlayer player, int index) => 
            Repository.DepartmentLoad(player, index);
        
        [CustomEvent("server.org.main.departmentRankLoad")]
        public void DepartmentRankLoad(ExtPlayer player, int index) => 
            Repository.DepartmentRankLoad(player, index);
        
        [CustomEvent("server.org.main.departmentRankAccessLoad")]
        public void DepartmentRankAccessLoad(ExtPlayer player, int index, int id) => 
            Repository.DepartmentRankAccessLoad(player, index, id);


        [CustomEvent("server.org.main.updateDepartmentRankAccess")]
        public void UpdateDepartmentRankAccess(ExtPlayer player, int index, int id, string json) => 
            Repository.UpdateDepartmentRankAccess(player, index, id, json);
        
        [CustomEvent("server.org.main.updateDepartmentRankName")]
        public void UpdateDepartmentRankName(ExtPlayer player, int index, int id, string name) => 
            Repository.UpdateDepartmentRankName(player, index, id, name);
        
        //

        [CustomEvent("server.org.main.setLeadersDepartment")]
        public void SetLeadersDepartment(ExtPlayer player, int departmentId, string json) => 
            Repository.SetLeadersDepartment(player, departmentId, json);
        //

        [CustomEvent("server.org.main.deletePlayerDepartment")]
        public void DeletePlayerDepartment(ExtPlayer player, int departmentId, int uuid) => 
            Repository.DeletePlayerDepartment(player, departmentId, uuid);

        [CustomEvent("server.org.main.invitePlayerDepartment")]
        public void InvitePlayerDepartment(ExtPlayer player, int departmentId, int uuid) => 
            Repository.InvitePlayerDepartment(player, departmentId, uuid);
    }
}