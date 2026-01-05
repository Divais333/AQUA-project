using GTANetworkAPI;
using NeptuneEvo.Handles;

namespace NeptuneEvo.Players.Phone.Gallery
{
    public class Events : Script
    {
        [CustomEvent("server.phone.addGallery")]
        public void AddGallery(ExtPlayer player, string link) =>
            Repository.AddGallery(player, link);   
        
        [CustomEvent("server.phone.dellGallery")]
        public void DellGallery(ExtPlayer player, string link) =>
            Repository.DellGallery(player, link);       
    }
}