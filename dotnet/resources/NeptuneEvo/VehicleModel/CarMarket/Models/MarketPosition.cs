using GTANetworkAPI;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.VehicleModel.Carmarket.Models
{
    public class MarketPosition
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public float Heading { get; set; }

        public MarketPosition(double x, double y, double z, float heading)
        {
            X = x;
            Y = y;
            Z = z;
            Heading = heading;
        }

        public override bool Equals(object obj)
        {
            if (obj is MarketPosition other)
            {
                return X == other.X && Y == other.Y && Z == other.Z && Heading == other.Heading;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z, Heading);
        }

        public Vector3 GetVector3()
        {
            return new Vector3(X, Y, Z);
        }
    }
}
