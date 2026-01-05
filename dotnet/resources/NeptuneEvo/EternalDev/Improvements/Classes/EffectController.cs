using NeptuneEvo.EternalDev.Improvements.Configs;
using NeptuneEvo.EternalDev.Improvements.Enums;
using NeptuneEvo.Handles;
using NeptuneEvo.Players.Models;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.Improvements.Classes
{
    public class EffectController
    {
        public BoosterItemConfig BoosterConfig { get; set; }
        public string Timer { get; set; }

        public EffectController(BoosterItemConfig boosterConfig)
        {
            BoosterConfig = boosterConfig;
        }

        public void Init(ExtPlayer player)
        {
            if (player is null)
                return;

            Destroy();

            Timer = Timers.StartOnce(1000 * BoosterConfig.Duration, () => Stop(player), true);

            if (BoosterConfig.InstantHeal > 0)
            {
                var healAmount = Convert.ToInt32(player.Health * BoosterConfig.InstantHeal / 100.0);
                player.Health = Math.Min(player.Health + healAmount, 100);
            }

            player.SessionData.ImprovementsData.CurrentScenario = new ScenarioController(player, BoosterConfig.Scenario);
            player.SessionData.ImprovementsData.CurrentScenario.Init();
            
            Trigger.ClientEvent(player, "e-dev.improvements.start-timer", BoosterConfig.Type.ToString(), BoosterConfig.Duration);
        }

        private void Destroy()
        {
            if (Timer != null)
                Timers.Stop(Timer);
        }

        public void Stop(ExtPlayer player)
        {
            Destroy();

            if (player is null)
                return;

            player.SessionData.ImprovementsData.CurrentEffects.Remove(this);
            player.SetSharedData("e-dev.improvements.resist", player.SessionData.ImprovementsData.GetTotalResist());
            Trigger.ClientEvent(player, "e-dev.improvements.stop-timer", BoosterConfig.Type.ToString());
        }
    }
}
