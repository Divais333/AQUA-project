using NeptuneEvo.Handles;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.Animations.Classes
{
    public class AnimationPlayerData
    {
        public AnimationData CurrentAnimation { get; set; } = null;
        public ExtPlayer Owner { get; set; } = null;
        public List<ExtPlayer> Subscribers { get; set; } = new List<ExtPlayer>();
        public string SoundId { get; set; } = string.Empty;
    }
}
