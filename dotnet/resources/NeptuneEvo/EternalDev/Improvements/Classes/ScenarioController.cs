using GTANetworkAPI;
using NeptuneEvo.Chars;
using NeptuneEvo.EternalDev.Improvements.Configs;
using NeptuneEvo.Handles;
using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NeptuneEvo.EternalDev.Improvements.Classes
{
    public class ScenarioController
    {
        public ExtPlayer Player { get; set; }
        public ItemScenarioConfig Config { get; set; }

        public ScenarioController(ExtPlayer player, ItemScenarioConfig scenarioConfig)
        {
            Player = player;
            Config = scenarioConfig;
        }

        public string AnimationTimer { get; set; }
        public string SoundTimer { get; set; }
        
        public void Init()
        {
            Player.PlayAnimation(Config.AnimationDictionary, Config.AnimationName, Config.AnimationFlag);

            if (Config.Prop != 0)
                Attachments.AddAttachment(Player, Config.Prop);

            if (Config.Sound != null)
                SoundTimer = Timers.StartOnce(Config.Sound.Delay * 1000, () =>
                {
                    if (Player is null)
                        return;

                    Trigger.ClientEvent(Player, "StartDangerButtonSound_client", Config.Sound.URL);
                }, true);

            AnimationTimer = Timers.StartOnce(Config.Duration * 1000, () =>
            {
                if (Player is null)
                    return;

                Trigger.StopSmoothAnimation(Player);
                Attachments.RemoveAttachment(Player, Config.Prop);

                Player.SessionData.ImprovementsData.CurrentScenario = null;
            }, true);
        }
    }
}
