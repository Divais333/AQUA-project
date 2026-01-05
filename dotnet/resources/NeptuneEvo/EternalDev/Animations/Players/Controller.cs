using EternalCore;
using NeptuneEvo.EternalDev.Animations.Players.Classes;
using NeptuneEvo.Handles;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NeptuneEvo.EternalDev.Animations.Players
{
    public class Controller
    {
        public static ConcurrentDictionary<int, PlayerAnimationsData> PurchasedPlayerAnimations = new ConcurrentDictionary<int, PlayerAnimationsData>();

        public static void OnStart()
        {
            var data = MySQL.QueryRead("SELECT * FROM `e-dev_animations`");
            if (data != null && data.Rows.Count > 0)
            {
                foreach (DataRow row in data.Rows)
                {
                    var playerAnimationsData = new PlayerAnimationsData()
                    {
                        UUID = Convert.ToInt32(row["uuid"]),
                        PurchasedAnimations = JsonConvert.DeserializeObject<List<string>>(row["purchased"].ToString()),
                        FavouriteAnimations = JsonConvert.DeserializeObject<List<string>>(row["favourites"].ToString())
                    };

                    PurchasedPlayerAnimations.TryAdd(playerAnimationsData.UUID, playerAnimationsData);
                }
            }

            ELib.Logger.Done($"Loaded E-Animations System ({PurchasedPlayerAnimations.Count})");
        }

        public static bool HasAnimation(int uuid, string animationKey)
        {
            if (!PurchasedPlayerAnimations.TryGetValue(uuid, out var playerAnimationsData) || !playerAnimationsData.PurchasedAnimations.Contains(animationKey))
                return false;

            return true;
        }

        public static void AddAnimation(int uuid, string animationKey)
        {
            if (!PurchasedPlayerAnimations.TryGetValue(uuid, out var playerAnimationsData))
            {
                playerAnimationsData = new PlayerAnimationsData() { UUID = uuid, PurchasedAnimations = new List<string>() { animationKey } };
                playerAnimationsData.Create();

                return;
            }

            playerAnimationsData.PurchasedAnimations.Add(animationKey);
            playerAnimationsData.Update();
        }

        public static void SetFavourite(int uuid, string animationKey)
        {
            if (!PurchasedPlayerAnimations.TryGetValue(uuid, out var playerAnimationsData))
            {
                playerAnimationsData = new PlayerAnimationsData() { UUID = uuid, FavouriteAnimations = new List<string>() { animationKey } };
                playerAnimationsData.Create();

                return;
            }

            if (playerAnimationsData.FavouriteAnimations.Contains(animationKey))
                playerAnimationsData.FavouriteAnimations.Remove(animationKey);
            else
                playerAnimationsData.FavouriteAnimations.Add(animationKey);
            playerAnimationsData.Update();
        }                                                                 
    }                                                                 
}
