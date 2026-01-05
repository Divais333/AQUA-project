using EternalCore;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.EternalDev.Improvements.Classes;
using NeptuneEvo.EternalDev.Improvements.Configs;
using NeptuneEvo.EternalDev.Improvements.Enums;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using Redage.SDK;
using System;
using System.Linq;

namespace NeptuneEvo.EternalDev.Improvements
{
    public class Controller
    {
        public static ImprovementsConfig Config = ELib.JsonReader.Read<ImprovementsConfig>(ImprovementsConfig.Path);

        public static void UseItem(ExtPlayer player, InventoryItemData inventoryItem, string arrayName, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData is null) return;

            if (!Config.Items.TryGetValue(inventoryItem.ItemId, out var boosterItemConfig)) return;

            if (player.SessionData.ImprovementsData.CurrentScenario != null)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Не так часто!", 3000);
                return;
            }

            if (sessionData.ImprovementsData.CurrentEffects.Where(x => x.BoosterConfig.Type != boosterItemConfig.Type).Count() >= Config.MaxBoostersPerTime)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Невозможно использовать этот предмет", 3000);
                return;
            }

            if (sessionData.LastHit.AddSeconds(boosterItemConfig.CooldownAfterHit) > DateTime.Now) 
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"В вас недавно стреляли", 3000);
                return;
            }

            EffectController controller = null;
            if (sessionData.ImprovementsData.CurrentEffects.Any())
            {
                foreach (var effectController in sessionData.ImprovementsData.CurrentEffects)
                {
                    if (effectController.BoosterConfig.Type == boosterItemConfig.Type)
                    {
                        controller = effectController;
                        break;
                    }
                    else
                    {
                        if ((effectController.BoosterConfig.Type == ImprovementType.Legal && boosterItemConfig.Type == ImprovementType.Illegal) ||
                            (effectController.BoosterConfig.Type == ImprovementType.Legal && boosterItemConfig.Type == ImprovementType.Illegal))
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Текущие эффекты не могут быть скрещенны", 3000);
                            return;
                        }
                    }
                }
            }

            if (controller is null)
            {
                controller = new EffectController(boosterItemConfig);
                sessionData.ImprovementsData.CurrentEffects.Add(controller);
            }

            controller.Init(player);
            player.SetSharedData("e-dev.improvements.resist", sessionData.ImprovementsData.GetTotalResist());

            Console.WriteLine($"RESIST: {sessionData.ImprovementsData.GetTotalResist()}");

            Chars.Repository.RemoveIndex(player, arrayName, index);
        }
    }
}
