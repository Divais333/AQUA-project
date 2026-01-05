using GTANetworkAPI;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core.Improvements.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Core.Improvements.Data
{
    public class Config
    {
        public static readonly Dictionary<ItemId, ImprovementsData> IMPROVEMENTS_DATA = new Dictionary<ItemId, ImprovementsData>()
        {
            { ItemId.Medovuha, new ImprovementsData(damageMultiplayer: 30, timeEffect: 60, attachmentHash: NAPI.Util.GetHashKey("beer"), healing: 0) },
            { ItemId.Spank, new ImprovementsData(damageMultiplayer: 40, timeEffect: 100, attachmentHash: NAPI.Util.GetHashKey(""), healing: 30) },
            { ItemId.Analgetic, new ImprovementsData(damageMultiplayer: 20, timeEffect: 60, attachmentHash: NAPI.Util.GetHashKey(""), healing: 0) },
            { ItemId.Analgin, new ImprovementsData(damageMultiplayer: 50, timeEffect: 240, attachmentHash: NAPI.Util.GetHashKey(""), healing: 0) },
            { ItemId.Ibyprofen, new ImprovementsData(damageMultiplayer: 50, timeEffect: 240, attachmentHash: NAPI.Util.GetHashKey(""), healing: 0) },
            { ItemId.EnergeticLit, new ImprovementsData(damageMultiplayer: 20, timeEffect: 60, attachmentHash: NAPI.Util.GetHashKey(""), healing: 20) }
        };

        /// <summary>
        /// Кулдаун на использование баффа после последнего попадания в игрока
        /// </summary>
        public static readonly int COOLDOWN_TO_USE_AFTER_GET_DAMAGE = 10;
    }
}
