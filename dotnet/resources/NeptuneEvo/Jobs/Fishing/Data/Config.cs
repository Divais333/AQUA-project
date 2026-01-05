using NeptuneEvo.Jobs.Fishing.Classes;
using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;
using NeptuneEvo.Chars.Models;
using Newtonsoft.Json;
using NeptuneEvo.Jobs.Fishing.Store;
using NeptuneEvo.Jobs.Fishing.Store.Classes;

namespace NeptuneEvo.Jobs.Fishing.Data
{
    public class Config
    {
        public static void Initialize()
        {
            STORES.ForEach(b => { b.GTAElements(); b.UpdatePrices(); });
            SPOTS_DATA.ForEach(s => s.GTAElements());
        }

        // Данные о удочках
        public static readonly Dictionary<ItemId, RodData> RODS_DATA = new Dictionary<ItemId, RodData>()
        {
            { ItemId.Rod, new RodData(wear: 1, minTime: 10, maxTime: 20) },
            { ItemId.RodUpgraded, new RodData(wear: .5, minTime: 5, maxTime: 15) },
            { ItemId.RodMk2, new RodData(wear: .25, minTime: 3, maxTime: 5) },
        };

        // Список всех рыб
        public static readonly List<FishItemData> FISH_ITEMS_DATA = new List<FishItemData>()
        {
             new FishItemData(ItemId.Sterlad, minLvl: 0, chance: 75, minPrice: 1000, maxPrice: 10000),
             new FishItemData(ItemId.Losos, minLvl: 0, chance: 60, minPrice: 2500, maxPrice: 25000),
             new FishItemData(ItemId.Osetr, minLvl: 0, chance: 50, minPrice: 5000, maxPrice: 40000),
             new FishItemData(ItemId.BlackAmur, minLvl: 2, chance: 50, minPrice: 7500, maxPrice: 70000),
             new FishItemData(ItemId.Skat, minLvl: 3, chance: 50, minPrice: 10000, maxPrice: 100000),
             new FishItemData(ItemId.Tunec, minLvl: 4, chance: 50, minPrice: 20000, maxPrice: 150000),
             new FishItemData(ItemId.Malma, minLvl: 5, chance: 50, minPrice: 40000, maxPrice: 300000),
             new FishItemData(ItemId.Fugu, minLvl: 6, chance: 10, minPrice: 100, maxPrice: 10000, rods: new List<ItemId>() { ItemId.RodMk2 }, isDonate: false),
        };

        // Список всех точек ловли рыбы
        public static readonly List<FishSpot> SPOTS_DATA = new List<FishSpot>()
        {
            new FishSpot("Pier 1", 50, new Vector3(-1829.282, -1212.4371, 13.017266), 
                new List<SpotPosition>()
                {
                    new SpotPosition(-1857.672f, -1244.2069f, 8.6157875f, 140),
                    new SpotPosition(-1863.0182f, -1239.723f, 8.6157875f, 140),
                    new SpotPosition(-1861.9038f, -1240.6666f, 8.6157875f, 140),
                    new SpotPosition(-1860.556f, -1241.7869f, 8.6157875f, 140),
                    new SpotPosition(-1859.7726f, -1242.4438f, 8.6157875f, 140),
                    new SpotPosition(-1859.2192f, -1242.9086f, 8.6157875f, 140),
                    new SpotPosition(-1858.3052f, -1243.6688f, 8.6157875f, 140),
                    new SpotPosition(-1857.6769f, -1244.2026f, 8.6157875f, 140),
                    new SpotPosition(-1856.6631f, -1245.0535f, 8.6157875f, 140),
                    new SpotPosition(-1856.0242f, -1245.5895f, 8.6157875f, 140),
                    new SpotPosition(-1855.1157f, -1246.3517f, 8.6157875f, 140),
                    new SpotPosition(-1854.2733f, -1247.0581f, 8.6157875f, 140),
                    new SpotPosition(-1853.2933f, -1247.8805f, 8.615789f, 140),
                    new SpotPosition(-1852.4861f, -1248.558f, 8.615789f, 140),
                    new SpotPosition(-1852.0193f, -1248.9437f, 8.615789f, 140),
                    new SpotPosition(-1851.1365f, -1249.6904f, 8.615789f, 140),
                    new SpotPosition(-1850.6691f, -1250.0902f, 8.615789f, 140),
                    new SpotPosition(-1849.7377f, -1250.8639f, 8.615789f, 140),
                    new SpotPosition(-1848.8411f, -1251.6157f, 8.615789f, 140),
                    new SpotPosition(-1848.047f, -1252.2821f, 8.615789f, 140),
                    new SpotPosition(-1846.9498f, -1253.2213f, 8.615789f, 140),
                    new SpotPosition(-1845.8433f, -1254.1315f, 8.615789f, 140),
                    new SpotPosition(-1846.4031f, -1253.661f, 8.615789f, 140),
                    new SpotPosition(-1845.2051f, -1254.6671f, 8.615789f, 140),
                    new SpotPosition(-1844.3721f, -1255.3658f, 8.615789f, 140),
                    new SpotPosition(-1843.4595f, -1256.1311f, 8.615789f, 140),
                    new SpotPosition(-1842.4747f, -1256.958f, 8.615789f, 140),
                    new SpotPosition(-1843.208f, -1256.3427f, 8.615788f, 140),
                    new SpotPosition(-1842.3679f, -1257.047f, 8.615788f, 140),
                    new SpotPosition(-1841.3782f, -1257.885f, 8.615788f, 140),
                    new SpotPosition(-1840.732f, -1258.4199f, 8.615788f, 140),
                    new SpotPosition(-1840.3094f, -1258.7742f, 8.615788f, 140),
                    new SpotPosition(-1839.5084f, -1259.4462f, 8.615788f, 140),
                    new SpotPosition(-1840.1511f, -1258.9073f, 8.615788f, 140),
                    new SpotPosition(-1838.8995f, -1259.9573f, 8.615788f, 140),
                    new SpotPosition(-1838.0381f, -1260.6802f, 8.615788f, 140),
                    new SpotPosition(-1837.4497f, -1261.1732f, 8.615787f, 140),
                    new SpotPosition(-1836.997f, -1261.5537f, 8.615787f, 140),
                    new SpotPosition(-1836.5509f, -1261.9313f, 8.615787f, 140),
                    new SpotPosition(-1835.8871f, -1262.485f, 8.615787f, 140),
                    new SpotPosition(-1834.4529f, -1263.6885f, 8.618261f, 140),
                    new SpotPosition(-1833.9666f, -1264.0963f, 8.618261f, 140),
                    new SpotPosition(-1833.6436f, -1264.3674f, 8.618261f, 140),
                    new SpotPosition(-1833.1573f, -1264.7773f, 8.618277f, 140),
                    new SpotPosition(-1832.7397f, -1265.1257f, 8.618277f, 140),
                    new SpotPosition(-1832.2462f, -1265.5396f, 8.618269f, 140),
                    new SpotPosition(-1831.5056f, -1266.1611f, 8.618269f, 140),
                    new SpotPosition(-1830.9052f, -1266.665f, 8.618269f, 140),
                    new SpotPosition(-1829.7631f, -1267.6233f, 8.618269f, 140),
                    new SpotPosition(-1828.901f, -1268.3461f, 8.618269f, 140),
                    new SpotPosition(-1828.1371f, -1268.987f, 8.618258f, 140),
                    new SpotPosition(-1827.1252f, -1269.8362f, 8.618272f, 140),
                    new SpotPosition(-1865.4305f, -1237.6973f, 8.615788f, 140),
                    new SpotPosition(-1864.856f, -1238.1787f, 8.615788f, 140),
                    new SpotPosition(-1863.3574f, -1239.4448f, 8.615788f, 140),
                    new SpotPosition(-1862.8278f, -1239.8811f, 8.615788f, 140),
                    new SpotPosition(-1861.8385f, -1240.6853f, 8.615788f, 140),
                    new SpotPosition(-1860.923f, -1241.4792f, 8.615788f, 140),
                    new SpotPosition(-1860.012f, -1242.243f, 8.615788f, 140),
                    new SpotPosition(-1859.0747f, -1243.03f, 8.615788f, 140),
                    new SpotPosition(-1858.2966f, -1243.6825f, 8.615788f, 140),
                    new SpotPosition(-1857.6755f, -1244.2007f, 8.615788f, 140),
                    new SpotPosition(-1856.2502f, -1245.3999f, 8.615787f, 140),
                    new SpotPosition(-1856.6188f, -1245.0905f, 8.615787f, 140),
                    new SpotPosition(-1855.8531f, -1245.7328f, 8.615787f, 140),
                    new SpotPosition(-1855.1104f, -1246.3562f, 8.615787f, 140),
                    new SpotPosition(-1854.4335f, -1246.9237f, 8.615787f, 140),
                    new SpotPosition(-1853.8818f, -1247.3866f, 8.61582f, 140),
                    new SpotPosition(-1852.8014f, -1248.2954f, 8.615788f, 140),
                    new SpotPosition(-1851.3928f, -1249.5155f, 8.615788f, 140),
                    new SpotPosition(-1850.398f, -1250.3182f, 8.615788f, 140),
                    new SpotPosition(-1849.1641f, -1251.3978f, 8.615788f, 140),
                    new SpotPosition(-1848.4275f, -1251.8253f, 8.615788f, 140),
                    new SpotPosition(-1846.9498f, -1253.2026f, 8.615788f, 140),
                    new SpotPosition(-1846.0359f, -1253.9808f, 8.615779f, 140),
                    new SpotPosition(-1844.7833f, -1255.0208f, 8.615779f, 140),
                    new SpotPosition(-1843.4808f, -1256.1135f, 8.615779f, 140),
                    new SpotPosition(-1842.4808f, -1256.9523f, 8.615779f, 140),
                    new SpotPosition(-1840.9274f, -1258.2561f, 8.615779f, 140),
                    new SpotPosition(-1839.867f, -1259.1459f, 8.615779f, 140),
                    new SpotPosition(-1838.8729f, -1259.9799f, 8.615779f, 140),
                    new SpotPosition(-1837.8254f, -1260.8583f, 8.615779f, 140),
                    new SpotPosition(-1837.0039f, -1261.5575f, 8.615779f, 140),
                    new SpotPosition(-1835.797f, -1262.5605f, 8.615779f, 140),
                    new SpotPosition(-1834.486f, -1263.6603f, 8.618263f, 140),
                    new SpotPosition(-1833.598f, -1264.4052f, 8.618263f, 140),
                    new SpotPosition(-1832.6172f, -1265.2283f, 8.618274f, 140),
                    new SpotPosition(-1831.2952f, -1266.3378f, 8.618274f, 140),
                    new SpotPosition(-1830.335f, -1267.1709f, 8.618274f, 140),
                    new SpotPosition(-1828.7919f, -1268.4381f, 8.618274f, 140),
                    new SpotPosition(-1827.9838f, -1269.1157f, 8.618251f, 140),
                    new SpotPosition(-1827.009f, -1269.9331f, 8.618272f, 140),
                    new SpotPosition(-1827.9617f, -1269.1345f, 8.618268f, 140),
                    new SpotPosition(-1827.3387f, -1269.7012f, 8.618282f, 140),

                },
                new List<ItemId>() { ItemId.Sterlad, ItemId.Losos, ItemId.Osetr }
            ),
                        
            new FishSpot("Pier 2", 50, new Vector3(-3419.671, 966.8805, 28.743376),
                new List<SpotPosition>()
                {
                    new SpotPosition(-3428.3315f, 951.9686f, 8.3466835f, 140),
                    new SpotPosition(-3428.3433f, 952.92993f, 8.3466835f, 140),
                    new SpotPosition(-3428.3438f, 953.72f, 8.3466835f, 140),
                    new SpotPosition(-3428.3433f, 955.444f, 8.3466835f, 140),
                    new SpotPosition(-3428.3438f, 956.6405f, 8.3466835f, 140),
                    new SpotPosition(-3428.3433f, 957.1138f, 8.3466835f, 140),
                    new SpotPosition(-3428.3433f, 958.53094f, 8.3466835f, 140),
                    new SpotPosition(-3428.3438f, 959.6215f, 8.346685f, 140),
                    new SpotPosition(-3428.3428f, 960.7024f, 8.346685f, 140),
                    new SpotPosition(-3428.3438f, 961.95044f, 8.346685f, 140),
                    new SpotPosition(-3428.3433f, 962.892f, 8.346685f, 140),
                    new SpotPosition(-3428.3438f, 964.1763f, 8.346685f, 140),
                    new SpotPosition(-3428.3438f, 965.2599f, 8.346685f, 140),
                    new SpotPosition(-3428.3438f, 966.442f, 8.346685f, 140),
                    new SpotPosition(-3428.3433f, 967.6742f, 8.346685f, 140),
                    new SpotPosition(-3428.3413f, 969.14636f, 8.346685f, 140),
                    new SpotPosition(-3428.3438f, 970.0774f, 8.346685f, 140),
                    new SpotPosition(-3428.3438f, 970.99146f, 8.346685f, 140),
                    new SpotPosition(-3428.3438f, 971.9968f, 8.346685f, 140),
                    new SpotPosition(-3428.3433f, 972.9954f, 8.346685f, 140),
                    new SpotPosition(-3428.3525f, 973.63495f, 8.346685f, 140),
                    new SpotPosition(-3428.3433f, 974.4141f, 8.346685f, 140),
                    new SpotPosition(-3428.3433f, 975.5531f, 8.346685f, 140),
                    new SpotPosition(-3428.3438f, 976.8069f, 8.346685f, 140),
                    new SpotPosition(-3428.3433f, 977.94617f, 8.346685f, 140),
                    new SpotPosition(-3428.343f, 978.7399f, 8.346685f, 140),
                    new SpotPosition(-3428.3433f, 979.6995f, 8.346685f, 140),
                    new SpotPosition(-3428.375f, 977.8761f, 8.346694f, 140),
                    new SpotPosition(-3428.3438f, 978.91f, 8.346694f, 140),
                    new SpotPosition(-3428.357f, 979.43f, 8.346694f, 140),
                    new SpotPosition(-3428.3438f, 977.8292f, 8.346693f, 140),
                    new SpotPosition(-3428.3433f, 976.4689f, 8.346693f, 140),
                    new SpotPosition(-3428.3435f, 975.23645f, 8.346693f, 140),
                    new SpotPosition(-3428.343f, 973.4885f, 8.346693f, 140),
                    new SpotPosition(-3428.343f, 972.1487f, 8.346693f, 140),
                    new SpotPosition(-3428.343f, 970.6266f, 8.346693f, 140),
                    new SpotPosition(-3428.3435f, 969.1365f, 8.346693f, 140),
                    new SpotPosition(-3428.3428f, 967.8612f, 8.346693f, 140),
                    new SpotPosition(-3428.3428f, 966.2846f, 8.346693f, 140),
                    new SpotPosition(-3428.3435f, 963.3353f, 8.346693f, 140),
                    new SpotPosition(-3428.3435f, 962.10614f, 8.346693f, 140),
                    new SpotPosition(-3428.3433f, 960.6044f, 8.346693f, 140),
                    new SpotPosition(-3428.346f, 958.9783f, 8.346693f, 140),
                    new SpotPosition(-3428.343f, 957.32825f, 8.346693f, 140),
                    new SpotPosition(-3428.2522f, 955.60474f, 8.346693f, 140),
                    new SpotPosition(-3428.3423f, 954.67975f, 8.346693f, 140),
                    new SpotPosition(-3428.3433f, 952.02673f, 8.346693f, 140),

                },
                new List<ItemId>() { ItemId.Sterlad, ItemId.Losos, ItemId.Osetr, ItemId.BlackAmur }
            ),
                        new FishSpot("Pier 3", 50, new Vector3(-1616.9741, 5274.4077, 10.972498),
                new List<SpotPosition>()
                {
                    new SpotPosition(-1604.9476f, 5256.7915f, 2.0756962f, 140),
                    new SpotPosition(-1604.8181f, 5257.609f, 2.0792918f, 140),
                    new SpotPosition(-1604.7915f, 5257.905f, 2.08064f, 140),
                    new SpotPosition(-1605.4221f, 5258.9897f, 2.0871708f, 140),
                    new SpotPosition(-1605.7577f, 5259.5435f, 2.0905383f, 140),
                    new SpotPosition(-1605.642f, 5261.0767f, 2.1213171f, 140),
                    new SpotPosition(-1607.3083f, 5264.1113f, 3.974134f, 140),
                    new SpotPosition(-1608.2015f, 5264.612f, 3.9741046f, 140),
                    new SpotPosition(-1607.6589f, 5264.8643f, 3.9741046f, 140),
                    new SpotPosition(-1608.7045f, 5264.3784f, 3.9741046f, 140),
                    new SpotPosition(-1609.3888f, 5264.0728f, 3.9741013f, 140),
                    new SpotPosition(-1610.0175f, 5263.7764f, 3.9741013f, 140),
                    new SpotPosition(-1610.1675f, 5263.708f, 3.9741013f, 140),
                    new SpotPosition(-1611.3745f, 5263.1475f, 3.9741013f, 140),
                    new SpotPosition(-1612.2397f, 5262.753f, 3.9741013f, 140),
                    new SpotPosition(-1613.1971f, 5262.3115f, 3.9741013f, 140),
                    new SpotPosition(-1612.4946f, 5262.631f, 3.9741013f, 140),
                    new SpotPosition(-1613.6145f, 5262.12f, 3.9741013f, 140),
                    new SpotPosition(-1614.325f, 5261.793f, 3.9741008f, 140),
                    new SpotPosition(-1615.0485f, 5261.0894f, 3.9741006f, 140),
                    new SpotPosition(-1615.7272f, 5261.1484f, 3.9741006f, 140),
                    new SpotPosition(-1614.4996f, 5261.713f, 3.9741006f, 140),
                    new SpotPosition(-1608.7949f, 5261.7437f, 3.9741013f, 140),
                    new SpotPosition(-1608.4094f, 5260.906f, 3.9741013f, 140),
                    new SpotPosition(-1608.1445f, 5260.3306f, 3.9741018f, 140),
                    new SpotPosition(-1607.8434f, 5259.614f, 3.9741013f, 140),
                    new SpotPosition(-1607.54f, 5259.0186f, 3.9741013f, 140),
                    new SpotPosition(-1606.9935f, 5257.8315f, 3.9741013f, 140),
                    new SpotPosition(-1612.0464f, 5252.9883f, 3.9741006f, 140),
                    new SpotPosition(-1612.412f, 5253.784f, 3.9741006f, 140),
                    new SpotPosition(-1612.8389f, 5254.712f, 3.9741006f, 140),
                    new SpotPosition(-1613.1853f, 5255.4663f, 3.9741006f, 140),
                    new SpotPosition(-1613.444f, 5256.0273f, 3.9741006f, 140),
                    new SpotPosition(-1613.8588f, 5256.9287f, 3.9741006f, 140),
                    new SpotPosition(-1614.6675f, 5258.435f, 4.002166f, 140),
                    new SpotPosition(-1615.5693f, 5259.791f, 4.1740203f, 140),
                    new SpotPosition(-1615.5154f, 5261.2485f, 3.9743004f, 140),
                    new SpotPosition(-1614.8488f, 5258.997f, 3.974101f, 140),
                    new SpotPosition(-1615.4347f, 5261.1973f, 3.9743326f, 140),
                    new SpotPosition(-1608.8591f, 5261.8833f, 3.974104f, 140),
                    new SpotPosition(-1607.6603f, 5264.8594f, 3.974102f, 140),
                    new SpotPosition(-1608.4282f, 5264.5107f, 3.974102f, 140),
                    new SpotPosition(-1609.3802f, 5264.069f, 3.974102f, 140),
                    new SpotPosition(-1610.4866f, 5263.5615f, 3.974102f, 140),
                    new SpotPosition(-1611.4941f, 5263.0967f, 3.974102f, 140),
                    new SpotPosition(-1611.9677f, 5262.883f, 3.974102f, 140),
                    new SpotPosition(-1612.9517f, 5262.426f, 3.9741015f, 140),
                    new SpotPosition(-1614.642f, 5261.648f, 3.9741015f, 140),
                    new SpotPosition(-1615.4143f, 5261.1733f, 3.9741015f, 140),
                    new SpotPosition(-1612.8555f, 5262.4644f, 3.9741015f, 140),


                },
                new List<ItemId>() { ItemId.Sterlad, ItemId.Losos, ItemId.Osetr, ItemId.BlackAmur, ItemId.Skat }
            ),
                   new FishSpot("Озеро", 1000, new Vector3(1164.3871, 3955.7603, 30.678583),
                new List<SpotPosition>()
                {
                    new SpotPosition(1217.2395f, 4015.7893f, 30.478092f, 140, radius: 250),
                    new SpotPosition(1253.2441f, 3910.0664f, 29.710773f, 140, radius: 250),
                    new SpotPosition(1120.598f, 3877.2476f, 30.427776f, 140, radius: 250),
                    new SpotPosition(1063.2623f, 3958.283f, 29.849545f, 140, radius: 250),
                    new SpotPosition(1107.8787f, 3937.2542f, 30.911469f, 140, radius: 130),
                    new SpotPosition(1185.2009f, 3965.3193f, 30.153933f, 140, radius: 130),
                    new SpotPosition(1164.3871f, 3955.7603f, 30.678583f, 140, radius: 250),
                },
                new List<ItemId>() { ItemId.Sterlad, ItemId.Losos, ItemId.Osetr, ItemId.BlackAmur, ItemId.Skat, ItemId.Tunec, ItemId.Malma, ItemId.Fugu }
            ),
        };








        // Список для продажи в магазине рыболовства
        public static readonly Dictionary<ItemId, int> FISHING_STORE_ITEMS = new Dictionary<ItemId, int>()
        {
            { ItemId.Rod, 1000 },
            { ItemId.RodUpgraded, 25000 },
            { ItemId.RodMk2, 40000 },
            { ItemId.Bait, 10 },
        };

        // Список о лвлах
        public static readonly Dictionary<int, int> EXP_LVL_DATA = new Dictionary<int, int>()
        {
            { 1, 200 },     // 200 - количетсво рыб, чтобы подняться с 1 уровная до 2
            { 2, 200 },     // 250 - количетсво рыб, чтобы подняться с 2 уровная до 3
            { 3, 200 },     // 250 - количетсво рыб, чтобы подняться с 3 уровная до 4
            { 4, 200 },     // 250 - количетсво рыб, чтобы подняться с 4 уровная до 5
            { 5, 200 },     // 250 - количетсво рыб, чтобы подняться с 5 уровная до 6
        };

        public static List<StorePlace> STORES = new List<StorePlace>()
        {
            new StorePlace("Рыболовный магазин", position: new Vector3(-1265.475, -1461.9497, 4.381602), heading: -55.07229f, blipSprite: 780, blipColor: 3, (uint)PedHash.Bevhills01AMM, 
                new Dictionary<string, List<StoreItem>>()
                {
                    { "fishingCategoryRod", new List<StoreItem>() {
                        new StoreItem("Удочка", ItemId.Rod, minPrice: 1000000, maxPrice: 1000000, value: 1),
                        new StoreItem("Удочка улучш.", ItemId.RodUpgraded, minPrice: 3500000, maxPrice: 3500000, value: 1),
                        new StoreItem("Удочка Mk2", ItemId.RodMk2, minPrice: 9000000, maxPrice: 9000000, value: 1),
                    }},
                    { "fishingCategoryBait", new List<StoreItem>() {
                        new StoreItem("Наживка", ItemId.Bait, 35000, 35000, 1),
                    }},
                }
            ),

          /*  new StorePlace("Скупщик рыбы", position: new Vector3(-1267.1138, -1458.4384, 4.4521503), heading: -58.72203f, blipSprite: 371, blipColor: 3, (uint)PedHash.Barry, new Dictionary<string, List<StoreItem>>()
            {
                { "fishingCategoryFish", new List<StoreItem>() {
                    new StoreItem(Chars.Repository.ItemsInfo[FISH_ITEMS_DATA[0].ItemId].Name, FISH_ITEMS_DATA[0].ItemId, FISH_ITEMS_DATA[0].MinPrice, FISH_ITEMS_DATA[0].MaxPrice, 1, true, true, FISH_ITEMS_DATA[0].IsDonate),
                    new StoreItem(Chars.Repository.ItemsInfo[FISH_ITEMS_DATA[1].ItemId].Name, FISH_ITEMS_DATA[1].ItemId, FISH_ITEMS_DATA[1].MinPrice, FISH_ITEMS_DATA[1].MaxPrice, 1, true, true, FISH_ITEMS_DATA[1].IsDonate),
                    new StoreItem(Chars.Repository.ItemsInfo[FISH_ITEMS_DATA[2].ItemId].Name, FISH_ITEMS_DATA[2].ItemId, FISH_ITEMS_DATA[2].MinPrice, FISH_ITEMS_DATA[2].MaxPrice, 1, true, true, FISH_ITEMS_DATA[2].IsDonate),
                    new StoreItem(Chars.Repository.ItemsInfo[FISH_ITEMS_DATA[3].ItemId].Name, FISH_ITEMS_DATA[3].ItemId, FISH_ITEMS_DATA[3].MinPrice, FISH_ITEMS_DATA[3].MaxPrice, 1, true, true, FISH_ITEMS_DATA[3].IsDonate),
                    new StoreItem(Chars.Repository.ItemsInfo[FISH_ITEMS_DATA[4].ItemId].Name, FISH_ITEMS_DATA[4].ItemId, FISH_ITEMS_DATA[4].MinPrice, FISH_ITEMS_DATA[4].MaxPrice, 1, true, true, FISH_ITEMS_DATA[4].IsDonate),
                    new StoreItem(Chars.Repository.ItemsInfo[FISH_ITEMS_DATA[5].ItemId].Name, FISH_ITEMS_DATA[5].ItemId, FISH_ITEMS_DATA[5].MinPrice, FISH_ITEMS_DATA[5].MaxPrice, 1, true, true, FISH_ITEMS_DATA[5].IsDonate),
                    new StoreItem(Chars.Repository.ItemsInfo[FISH_ITEMS_DATA[6].ItemId].Name, FISH_ITEMS_DATA[6].ItemId, FISH_ITEMS_DATA[6].MinPrice, FISH_ITEMS_DATA[6].MaxPrice, 1, true, true, FISH_ITEMS_DATA[6].IsDonate),
                    new StoreItem(Chars.Repository.ItemsInfo[FISH_ITEMS_DATA[7].ItemId].Name, FISH_ITEMS_DATA[7].ItemId, FISH_ITEMS_DATA[7].MinPrice, FISH_ITEMS_DATA[7].MaxPrice, 1, true, true, FISH_ITEMS_DATA[7].IsDonate),
                }},
            })*/
        };
    }
}
