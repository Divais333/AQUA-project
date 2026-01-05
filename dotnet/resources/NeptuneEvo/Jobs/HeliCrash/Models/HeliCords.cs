using GTANetworkAPI;
using System;

namespace NeptuneEvo.Events.HeliCrash.Models
{
    public class HeliCords
    {
        public string Name { get; private set; }
        public Vector3 HeliPosition { get; private set; }
        public Vector3 HeliRotation { get; private set; }
        public Vector3[] BoxPositions { get; private set; }
        public Vector3[] BoxRotations { get; private set; }
        public DateTime LastUsedTime { get; set; }

        public void UpdateLastUsedTime()
    {
        LastUsedTime = DateTime.Now;
    }

        public HeliCords(string name, Vector3 heliPos, Vector3 heliRot, Vector3[] boxPos, Vector3[] boxRot)
        {
            this.Name = name;
            this.HeliPosition = heliPos;
            this.HeliRotation = heliRot;
            this.BoxPositions = boxPos;
            this.BoxRotations = boxRot;
        }
    }
}

