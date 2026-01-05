using GTANetworkAPI;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.VehicleLivery.Configs
{
    public class ServicePosition
    {
        public Vector3 Position { get; set; }
        public float Heading { get; set; }

        [JsonConstructor]
        public ServicePosition(Vector3 position, double heading)
        {
            Position = position;
            Heading = (float)heading;
        }

        public ServicePosition(Vector3 position, float heading)
        {
            Position = position;
            Heading = heading;
        }
    }
}
