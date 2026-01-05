using EternalCore;
using GTANetworkAPI;
using NeptuneEvo.Character;
using NeptuneEvo.Chars;
using NeptuneEvo.EternalDev.Animations.Classes;
using NeptuneEvo.EternalDev.Animations.Data;
using NeptuneEvo.EternalDev.Animations.DTOs;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using NeptuneEvo.Players.Models;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.X509;
using Redage.SDK;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NeptuneEvo.EternalDev.Animations
{
    public class AnimationsManager : Script
    {
        public static ConcurrentDictionary<string, AnimationData> Animations = new ConcurrentDictionary<string, AnimationData>();

        public static AnimationsConfig Config = ELib.JsonReader.Read<AnimationsConfig>(AnimationsConfig.Path);

        [ServerEvent(Event.ResourceStart)]
        public static void OnStart()
        {
            foreach (var categoryData in Config.Animations)
            {
                foreach (var animation in categoryData.Animations)
                {
                    Animations.TryAdd(animation.Key, animation.Value);
                }
            }

            Players.Controller.OnStart();
        }

        public static bool GetAnimationData(string animationId, out AnimationData animationData)
            => Animations.TryGetValue(animationId, out animationData);

        public static void LoadPlayer(ExtPlayer player)
        {
            UpdatePurchasedAnimations(player);
            UpdateFavouriteAnimations(player);
        }

        [CustomEvent("e-dev.animations.play_animation")]
        public static void PlayAnimation(ExtPlayer player, string animationKey)
        {
            if (!GetAnimationData(animationKey, out AnimationData animationData))
                return;

            PlayAnimation(player, animationData, null);
        }

        [CustomEvent("e-dev.animations.stop_animation")]
        public static void StopAnimation(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData is null)
                return;

            var ownerAnimation = sessionData.AnimationData.Owner;
            if (ownerAnimation == player)
            {
                sessionData.AnimationData.Subscribers.ToList().ForEach(sub
                    => StopAnimation(sub));
            }
            else if (ownerAnimation != null)
            {
                ownerAnimation.SessionData.AnimationData.Subscribers.Remove(player);
                ownerAnimation.SetSharedData("e-dev.anim-pairs", ownerAnimation.SessionData.AnimationData.CurrentAnimation.PairAnimation is null ? 0
                   : ownerAnimation.SessionData.AnimationData.CurrentAnimation.PairAnimation.Count - ownerAnimation.SessionData.AnimationData.Subscribers.Count);
            }

            sessionData.AnimationData.CurrentAnimation = null;
            sessionData.AnimationData.Owner = null;

            player.SetSharedData("e-dev.anim-pairs", 0);
            player.SetSharedData("e-dev.animation", 0);

            player.StopAnimation();

            if (sessionData.AnimationData.SoundId != null)
                Sounds.Controller.Destroy(sessionData.AnimationData.SoundId);

            sessionData.AnimationData.SoundId = null;
        }

        [CustomEvent("e-dev.animations.buy_animation")]
        public static void BuyAnimation(ExtPlayer player, string animationKey)
        {
            if (!GetAnimationData(animationKey, out var animationData))
                return;

            if (Players.Controller.HasAnimation(player.GetUUID(), animationKey))
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У вас уже есть данная анимация!", 3000);
                return;
            }

            var accountData = player.AccountData;

            if (animationData.Battlepass)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter,
                    $"Данную анимацию нельзя купить", 3000);
                return;
            }

            // Проверка VIP-статуса
            if (accountData.VipLvl < animationData.VipStatus) // Если текущий VIP-уровень ниже требуемого
            {
                var requiredVipName = NeptuneEvo.Core.Group.GroupNames[animationData.VipStatus];
                var currentVipName = accountData.VipLvl > 0 ? NeptuneEvo.Core.Group.GroupNames[accountData.VipLvl] : "Без VIP";
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter,
                    $"Для покупки требуется VIP-статус {requiredVipName}, ваш статус: {currentVipName}", 3000);
                return;
            }

            if (player.AccountData.Aquacoins < animationData.Price)
            {                                   
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У вас недостаточно Aquacoins!", 3000);
                return;
            }

            UpdateData.Aquacoins(player, -animationData.Price, $"Покупка анимации");
            Players.Controller.AddAnimation(player.GetUUID(), animationKey);

            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно приобрели анимацию!", 3000);
            UpdatePurchasedAnimations(player);
        }

        [CustomEvent("e-dev.animations.set_favourite")]
        public static void SetFavourite(ExtPlayer player, string animationKey)
        {
            Players.Controller.SetFavourite(player.GetUUID(), animationKey);
            UpdateFavouriteAnimations(player);
        }

        [CustomEvent("e-dev.animations.paired.request")]
        public static void RequestPaired(ExtPlayer player, ExtPlayer target)
        {
            if (target is null || target.SessionData is null)
                return;

            var targetAnimationData = target.SessionData.AnimationData;
            if (targetAnimationData.Owner != target || targetAnimationData.CurrentAnimation.PairAnimation is null 
                || targetAnimationData.CurrentAnimation.PairAnimation.Count <= targetAnimationData.Subscribers.Count || targetAnimationData.Subscribers.Contains(player))
                return;

            var animationData = targetAnimationData.CurrentAnimation.PairAnimation[targetAnimationData.Subscribers.Count];
            PlayAnimation(player, animationData, target);
        }

        public static void PlayAnimation(ExtPlayer player, AnimationData animationData, ExtPlayer ownerAnimation = null)
        {
            var sessionData = player.GetSessionData();
            if (sessionData is null)
                return;

            if (sessionData.AnimationData.CurrentAnimation == animationData)
                return;

            if (sessionData.AnimationData.CurrentAnimation != null)
                StopAnimation(player);

            sessionData.AnimationData.CurrentAnimation = animationData;
            sessionData.AnimationData.Owner = ownerAnimation is null ? player : ownerAnimation;

            if (ownerAnimation != null)
            {
                ownerAnimation.SessionData.AnimationData.Subscribers.Add(player);
                ownerAnimation.SetSharedData("e-dev.anim-pairs", ownerAnimation.SessionData.AnimationData.CurrentAnimation.PairAnimation is null ? 0 
                    : ownerAnimation.SessionData.AnimationData.CurrentAnimation.PairAnimation.Count - ownerAnimation.SessionData.AnimationData.Subscribers.Count);
            }

            // player.PlayAnimation(animationData.Dictionary, animationData.Name, animationData.Flag);
            player.SetSharedData("e-dev.animation", JsonConvert.SerializeObject(new AnimationDataDTO(animationData, sessionData.AnimationData.Owner.Value)));

            if (ownerAnimation is null)
                sessionData.AnimationData.Owner.SetSharedData("e-dev.anim-pairs", animationData.PairAnimation is null ? 0 : animationData.PairAnimation.Count - sessionData.AnimationData.Subscribers.Count);

            if (animationData.Music != string.Empty)
                sessionData.AnimationData.SoundId = Sounds.Controller.CreateSound(player, Sounds.Enums.SoundType.Player,
                    $"{Config.MusicUrl}/{animationData.Music}.ogg", Config.DefaultMusicVolume, true);
        }

        public static void UpdatePurchasedAnimations(ExtPlayer player)
        {
            var purchasedAnims = new List<string>();
            if (Players.Controller.PurchasedPlayerAnimations.TryGetValue(player.GetUUID(), out var playerAnimationsData))
                purchasedAnims = playerAnimationsData.PurchasedAnimations;

            Trigger.ClientEvent(player, "e-dev.animations.update_purchased", JsonConvert.SerializeObject(purchasedAnims));
        }

        public static void UpdateFavouriteAnimations(ExtPlayer player)
        {
            var favouriteAnims = new List<string>();
            if (Players.Controller.PurchasedPlayerAnimations.TryGetValue(player.GetUUID(), out var playerAnimationsData))
                favouriteAnims = playerAnimationsData.FavouriteAnimations;

            Trigger.ClientEvent(player, "e-dev.animations.update_favourites", JsonConvert.SerializeObject(favouriteAnims));
        }
    }
}
