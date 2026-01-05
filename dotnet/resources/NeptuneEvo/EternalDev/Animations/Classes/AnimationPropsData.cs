using GTANetworkAPI;

namespace NeptuneEvo.EternalDev.Animations.Classes
{
    public class AnimationPropsData
    {
        public string Model { get; set; }
        public string Dictionary { get; set; }
        public string Name { get; set; }
        public int Bone { get; set; }
        public Vector3 OffsetPosition { get; set; }
        public Vector3 OffsetRotation { get; set; }

        public AnimationPropsData(string model, string dictionary, string name, int bone, Vector3 offsetPosition, Vector3 offsetRotation)
        {
            Model = model;
            Dictionary = dictionary;
            Name = name;
            Bone = bone;
            OffsetPosition = offsetPosition;
            OffsetRotation = offsetRotation;
        }
    }
}
