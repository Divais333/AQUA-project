using System.Linq;
using GTANetworkAPI;
using NeptuneEvo.VehicleData.LocalData.Models;

namespace NeptuneEvo.Handles
{
    public class ExtVehicle : Vehicle
    {
        public ExtVehicle(NetHandle handle) : base(handle)
        {
        }  
        
        public VehicleLocalData VehicleLocalData;
        public void SetVehicleLocalData(VehicleLocalData vehicleLocalData)
        {
            VehicleLocalData = vehicleLocalData;
        }   
        
        public VehicleLocalStateData VehicleLocalStateData;
        public void SetVehicleLocalStateData(VehicleLocalStateData vehicleLocalStateData)
        {
            VehicleLocalStateData = vehicleLocalStateData;
        }

        /// <summary>
        /// Создает ExtVehicle из базового Vehicle
        /// </summary>
        /// <param name="vehicle">Базовый Vehicle</param>
        /// <returns>ExtVehicle или null если не удалось создать</returns>
        public static ExtVehicle FromVehicle(Vehicle vehicle)
        {
            if (vehicle == null || !vehicle.Exists)
                return null;

            if (vehicle is ExtVehicle extVehicle)
                return extVehicle;

            var handle = vehicle.Handle;

            try
            {
                var existing = RAGE.Entities.Vehicles.All
                    .OfType<ExtVehicle>()
                    .FirstOrDefault(v => v.Handle == handle);

                if (existing != null)
                    return existing;

                return new ExtVehicle(handle);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Создает ExtVehicle из NAPI.Vehicle.CreateVehicle
        /// </summary>
        /// <param name="model">Модель транспортного средства</param>
        /// <param name="pos">Позиция</param>
        /// <param name="rot">Поворот</param>
        /// <param name="color1">Цвет 1</param>
        /// <param name="color2">Цвет 2</param>
        /// <param name="numberPlate">Номерной знак</param>
        /// <param name="alpha">Прозрачность</param>
        /// <param name="locked">Заблокировано</param>
        /// <param name="engine">Двигатель</param>
        /// <param name="dimension">Измерение</param>
        /// <returns>ExtVehicle или null если не удалось создать</returns>
        public static ExtVehicle CreateExtVehicle(uint model, Vector3 pos, float rot, int color1, int color2, string numberPlate = "", byte alpha = 255, bool locked = false, bool engine = false, uint dimension = 0)
        {
            try
            {
                var baseVehicle = NAPI.Vehicle.CreateVehicle(model, pos, rot, color1, color2, numberPlate, alpha, locked, engine, dimension);
                return FromVehicle(baseVehicle);
            }
            catch
            {
                return null;
            }
        }
    }
}