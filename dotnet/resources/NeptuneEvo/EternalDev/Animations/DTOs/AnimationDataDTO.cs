using NeptuneEvo.EternalDev.Animations.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.Animations.DTOs
{
    public class AnimationDataDTO : AnimationData
    {
        public int Owner {  get; set; }

        public AnimationDataDTO(AnimationData animationData, int owner) 
            : base(animationData.Dictionary, animationData.Name, animationData.Flag, animationData.Looped, animationData.AllowSprint, animationData.Price, animationData.Music, animationData.PropsData, animationData.PairAnimation, animationData.VipStatus, animationData.Battlepass)
        {
            Owner = owner;
        }
    }
}
