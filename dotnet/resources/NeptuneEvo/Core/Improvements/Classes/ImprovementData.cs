using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Core.Improvements.Classes
{
    public class ImprovementsData
    {
        public int DamageMultiplayer { get; set; }
        public int TimeEffect { get; set; }
        public uint AttachmentHash { get; set; }
        public int Healing { get; set; }

        public ImprovementsData(int damageMultiplayer, int timeEffect, uint attachmentHash, int healing = 0)
        {
            DamageMultiplayer = damageMultiplayer;
            TimeEffect = timeEffect;
            AttachmentHash = attachmentHash;
            Healing = healing;
        }
    }
}
