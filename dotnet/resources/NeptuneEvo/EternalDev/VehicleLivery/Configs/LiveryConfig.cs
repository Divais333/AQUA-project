using Newtonsoft.Json;
using GTANetworkAPI;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.VehicleLivery.Configs
{
    public class LiveryConfig
    {
        public static string Path => "livery.json";

        [JsonProperty("stickers")]
        public StickerInfo[] Stickers { get; set; } = new StickerInfo[]
        {
            new StickerInfo(id: 1, name: "Флаг россии", path: "flags/ru.svg", cost: 10000, paymentType: Enums.PaymentType.Cash),
            new StickerInfo(id: 2, name: "Флаг UK", path: "flags/uk.svg", cost: 100, paymentType: Enums.PaymentType.RedBucks),
            new StickerInfo(id: 3, name: "Sticker №1", path: "flags/graffiti_000.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 4, name: "Sticker №2", path: "flags/graffiti_001.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 5, name: "Sticker №3", path: "flags/graffiti_002.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 6, name: "Sticker №4", path: "flags/graffiti_003.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 7, name: "Sticker №5", path: "flags/graffiti_004.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 8, name: "Sticker №6", path: "flags/graffiti_005.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 9, name: "Sticker №7", path: "flags/graffiti_006.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 10, name: "Sticker №8", path: "flags/graffiti_007.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 11, name: "Sticker №9", path: "flags/graffiti_008.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 12, name: "Sticker №10", path: "flags/graffiti_009.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 13, name: "Sticker №11", path: "flags/graffiti_010.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 14, name: "Sticker №12", path: "flags/graffiti_011.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 15, name: "Sticker №13", path: "flags/graffiti_012.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 16, name: "Sticker №14", path: "flags/graffiti_013.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 17, name: "Sticker №15", path: "flags/graffiti_014.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 18, name: "Sticker №16", path: "flags/graffiti_015.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 19, name: "Sticker №17", path: "flags/graffiti_016.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 20, name: "Sticker №18", path: "flags/graffiti_017.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 21, name: "Sticker №19", path: "flags/graffiti_018.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 22, name: "Sticker №20", path: "flags/graffiti_019.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 23, name: "Sticker №21", path: "flags/graffiti_020.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 24, name: "Sticker №22", path: "flags/graffiti_021.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 25, name: "Sticker №23", path: "flags/graffiti_022.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),
            new StickerInfo(id: 26, name: "Sticker №24", path: "flags/graffiti_023.png", cost: 1000, paymentType: Enums.PaymentType.Aquacoins),

        };

        [JsonProperty("positions")]
        public ServicePosition[] Positions { get; set; } = new ServicePosition[]
        {
            new ServicePosition(position: new Vector3(), heading: 0)
        };
    }
}
