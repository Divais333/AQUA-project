using NeptuneEvo.EternalDev.Improvements.Classes;
using NeptuneEvo.EternalDev.Improvements.Configs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NeptuneEvo.EternalDev.Improvements.Session
{
    public class PlayerImprovementsData
    {
        /// <summary>
        /// Текущие эффект на игроке
        /// </summary>
        public List<EffectController> CurrentEffects { get; set; } = new List<EffectController>();

        /// <summary>
        /// Список всех сценариев
        /// </summary>
        public ScenarioController CurrentScenario { get; set; } = null;

        public int GetTotalResist()
            => !CurrentEffects.Any() ? 0 : CurrentEffects.Select(x => x.BoosterConfig.Resist).Sum();
    }
}
