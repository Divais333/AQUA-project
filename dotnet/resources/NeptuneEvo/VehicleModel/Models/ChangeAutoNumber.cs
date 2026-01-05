namespace NeptuneEvo.VehicleModel.Models
{
    /// <summary>
    /// Данные об авто
    /// </summary>
    public class VehicleInfo
    {
        /// <summary>
        /// Класс авто
        /// </summary>
        public string Class;
        /// <summary>
        /// Максиммальное колличество слотов инвентаря
        /// </summary>
        public int MaxSlots;
        /// <summary>
        /// Цена
        /// </summary>
        public int Price;
        /// <summary>
        /// Название
        /// </summary>
        public string Name;

        /// <summary>
        /// Вес
        /// </summary>
        public int Weight {  get; set; }


        public VehicleInfo(string Class, int MaxSlots, int Price, string Name = null, int weight = 15 * 1000)
        {
            this.Class = Class;
            this.MaxSlots = MaxSlots;
            this.Price = Price;
            this.Name = Name;
            this.Weight = weight;
        }
    }
}
