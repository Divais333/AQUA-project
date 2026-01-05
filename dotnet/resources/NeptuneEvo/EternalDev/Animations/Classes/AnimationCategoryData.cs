using System.Collections.Generic;

namespace NeptuneEvo.EternalDev.Animations.Classes
{
    public class AnimationCategoryData
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public Dictionary<string, AnimationData> Animations { get; set; } = new Dictionary<string, AnimationData>();

        public AnimationCategoryData(string name, string type, Dictionary<string, AnimationData> animations)
        {
            Name = name;
            Type = type;
            Animations = animations;
        }
    }
}
