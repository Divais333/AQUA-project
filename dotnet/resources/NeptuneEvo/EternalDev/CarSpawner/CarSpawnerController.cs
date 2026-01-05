using GTANetworkAPI;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;

namespace NeptuneEvo.EternalDev.CarSpawner
{
    public class CarSpawnerController : Script
    {
        [ServerEvent(Event.ResourceStart)]
        public void OnStart() => CarSpawnerService.Instance.Init();

        [Interaction(ColShapeEnums.CarSpawner)]
        public void OnInteraction(ExtPlayer player) => CarSpawnerService.Instance.OpenMenu(player);

        [CustomEvent("e-dev.car-spawner.deliver-vehicle")]
        public void On_DeliverVehicle(ExtPlayer player, string locationType, string plateNumber) 
            => CarSpawnerService.Instance.DeliverVehicle(player, locationType, plateNumber, isAdmin: false);
    }
}
