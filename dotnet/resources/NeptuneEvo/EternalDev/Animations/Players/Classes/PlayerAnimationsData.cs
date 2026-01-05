using Newtonsoft.Json;
using Redage.SDK;
using System.Collections.Generic;

namespace NeptuneEvo.EternalDev.Animations.Players.Classes
{
    public class PlayerAnimationsData
    {
        public int UUID { get; set; }
        public List<string> PurchasedAnimations { get; set; } = new List<string>();
        public List<string> FavouriteAnimations { get; set; } = new List<string>();

        public void Create()
        {
            Controller.PurchasedPlayerAnimations.TryAdd(UUID, this);
            MySQL.Query($"INSERT INTO `e-dev_animations` (`uuid`, `purchased`, `favourites`) " +
                $"VALUES({UUID}, '{JsonConvert.SerializeObject(PurchasedAnimations)}', '{JsonConvert.SerializeObject(FavouriteAnimations)}')");
        }

        public void Update()
        {
            MySQL.Query($"UPDATE `e-dev_animations` SET `purchased`='{JsonConvert.SerializeObject(PurchasedAnimations)}', `favourites`='{JsonConvert.SerializeObject(FavouriteAnimations)}' " +
                $"WHERE `uuid`={UUID}");
        }
    }
}
