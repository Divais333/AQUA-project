using System.Collections.Generic;

namespace NeptuneEvo.EternalDev.Animations.Classes
{
    public class AnimationData
    {
        public string Dictionary { get; set; }
        public string Name { get; set; }
        public int Flag { get; set; }
        public bool AllowSprint { get; set; }
        public bool Looped { get; set; }
        public int Price { get; set; }
        public string Music { get; set; }
        public List<AnimationPropsData> PropsData { get; set; }
        public List<AnimationData> PairAnimation { get; set; }

        public int VipStatus { get; set; }

        public bool Battlepass { get; set; }

        public AnimationData(string dictionary, string name, int flag, bool looped, bool allowSprint = false, int price = 0, string music = "", List<AnimationPropsData> propsData = null, List<AnimationData> pairAnimation = null, int vipStatus = 0, bool battlepass = false)
        {
            Dictionary = dictionary;
            Name = name;
            Flag = flag;
            AllowSprint = allowSprint;
            Looped = looped;
            Price = price;
            Music = music;
            PropsData = propsData;
            PairAnimation = pairAnimation;
            VipStatus = vipStatus;
            Battlepass = battlepass;
        }
    }
}
