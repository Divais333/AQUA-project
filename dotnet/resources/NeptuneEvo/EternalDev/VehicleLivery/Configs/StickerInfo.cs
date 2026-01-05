using NeptuneEvo.EternalDev.VehicleLivery.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.VehicleLivery.Configs
{
    public class StickerInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int Cost { get; set; }
        public PaymentType PaymentType { get; set; }

        public StickerInfo(int id, string name, string path, int cost, PaymentType paymentType)
        {
            Id = id;
            Name = name;
            Path = path;
            Cost = cost;
            PaymentType = paymentType;
        }
    }
}
