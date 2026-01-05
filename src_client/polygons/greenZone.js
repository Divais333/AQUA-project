import CustomEvent from "../utils/customEvents/eventsHandler";

let greenZoneId = 0;


CustomEvent.register("playerEnterPolygon", (polygon) => {
    if (!polygon.isGreenZone)
        return;

    greenZoneId = polygon.id;
    CustomEvent.callServer("inGreenZone", greenZoneId);


});

CustomEvent.register("playerLeavePolygon", (polygon) => {
    if (!polygon.isGreenZone)
        return;

    if (polygon.id !== greenZoneId)
        return;

    CustomEvent.callServer("outGreenZone", greenZoneId);
    greenZoneId = 0;
});


let safeZoneTimeId = null;

CustomEvent.register('safeZone', function (argument) {
    try
    {
        global.isInSafeZone = argument;
        mp.gui.emmit(`window.hudStore.greenZone (${argument})`);
        if(global.isAdmin)
            return;

        if(!argument)
        {
            if(safeZoneTimeId != null)
                clearTimeout(safeZoneTimeId);

            safeZoneTimeId = null;

            global.localplayer.setInvincible(false);
            CustomEvent.callServer('IsSafeZone', false);
        }
        else
        {
            if(safeZoneTimeId != null)
                return;

            safeZoneTimeId = setTimeout(function () {
                if(global.isInSafeZone) {
                    global.localplayer.setInvincible(true);
                    CustomEvent.callServer('IsSafeZone', true);
                }

                safeZoneTimeId = null;
            },	1000 * 15);
        }
    }
    catch (e)
    {
        CustomEvent.callServer("client_trycatch", "player/render", "safeZone", `${e}`);
    }
});



global.isGreenZone = (position) => {
    let isZone = false;

    mp.polygons.pool.map((polygon) => {
        if (!isZone && polygon.isGreenZone && mp.polygons.isPositionWithinPolygon(position, polygon, 0))
            isZone = true;
    });

    return isZone;
}

mp.polygons.addGreenZone(1, [new mp.Vector3(413.90118, -961.6598, 29.488153), //Police
    new mp.Vector3(488.85638, -961.1035, 27.322037),
    new mp.Vector3(494.35443, -966.9489, 27.355448),
    new mp.Vector3(494.32806, -1022.4144, 28.105385),
    new mp.Vector3(404.7597, -1033.6221, 29.232655),
    new mp.Vector3(406.4837, -968.46875, 29.439972),], 25);

/*mp.polygons.addGreenZone(2, [new mp.Vector3(2933.9443, 5315.603, 99.93406), // Mafia Game2
                    new mp.Vector3(2927.0974, 5328.822, 100.45094),
                    new mp.Vector3(2931.598, 5334.542, 101.82277),
                    new mp.Vector3(2937.053, 5336.895, 102.06287),
                    new mp.Vector3(2942.0547, 5332.662, 101.5131),
                    new mp.Vector3(2943.974, 5324.4575, 101.133484),
                    new mp.Vector3(2937.4575, 5317.278, 100.34153)], 20);*/

mp.polygons.addGreenZone(3, [new mp.Vector3(2517.9844, -241.64633, -71.06678), // Mafia Game1
    new mp.Vector3(2523.2024, -244.02403, -71.06637),
    new mp.Vector3(2527.0007, -239.75938, -71.0769),
    new mp.Vector3(2523.2544, -233.30724, -71.07603),
    new mp.Vector3(2516.3274, -235.86815, -71.06636),], 10);

/*mp.polygons.addGreenZone(4, [new mp.Vector3(410.87082, -1660.8524, 29.290953), // Ticket
    new mp.Vector3(423.88858, -1645.8441, 29.272694),
    new mp.Vector3(424.6909, -1640.9957, 29.28505),
    new mp.Vector3(424.62848, -1633.12, 29.28224),
    new mp.Vector3(423.98398, -1627.8568, 29.280985),
    new mp.Vector3(389.68875, -1596.1241, 29.275816),
    new mp.Vector3(368.70053, -1624.2413, 29.291046),], 8);*/

mp.polygons.addGreenZone(5, [new mp.Vector3(215.15042, -555.1575, 43.93133), //EMS
    new mp.Vector3(251.76517, -555.3649, 43.157352),
    new mp.Vector3(298.15588, -538.2809, 43.07766),
    new mp.Vector3(418.72684, -538.65216, 28.550991),
    new mp.Vector3(402.4073, -560.5675, 28.536741),
    new mp.Vector3(392.37943, -574.3316, 28.53297),
    new mp.Vector3(379.49808, -593.12695, 28.60266),
    new mp.Vector3(371.03284, -607.4476, 28.751114),
    new mp.Vector3(362.04294, -624.22864, 28.924175),
    new mp.Vector3(351.90103, -640.3858, 29.094528),
    new mp.Vector3(329.00006, -695.6938, 29.195635),
    new mp.Vector3(210.64728, -652.17004, 38.521786),
], 35);
/* mp.polygons.addGreenZone(6, [new mp.Vector3(311.02344, -558.8525, 28.877857), // EMSPARK
                     new mp.Vector3(313.43143, -536.3346, 28.865564),
                     new mp.Vector3(409.96182, -538.0398, 28.7494),
                     new mp.Vector3(395.72244, -556.48004, 28.790415),
                    new mp.Vector3(345.00204, -565.86566, 28.743423),], 5);*/






mp.polygons.addGreenZone(11, [new mp.Vector3(1307.5288, 1093.2428, 105.57762), // LCN
    new mp.Vector3(1305.1921, 1123.0082, 105.637085),
    new mp.Vector3(1302.9832, 1165.8683, 106.34911),
    new mp.Vector3(1301.8257, 1192.2847, 107.17376),
    new mp.Vector3(1323.2106, 1193.435, 107.16127),
    new mp.Vector3(1350.7787, 1193.3098, 111.587845),
    new mp.Vector3(1369.8463, 1193.7164, 112.662994),
    new mp.Vector3(1395.9338, 1193.5544, 113.32872),
    new mp.Vector3(1424.3496, 1193.1808, 114.14377),
    new mp.Vector3(1446.771, 1192.683, 114.045456),
    new mp.Vector3(1504.997, 1190.6351, 112.89542),
    new mp.Vector3(1519.2974, 1091.7212, 114.44471),
    new mp.Vector3(1517.3136, 1042.3237, 114.10755),
    new mp.Vector3(1512.6587, 1034.361, 114.12151),
    new mp.Vector3(1505.7054, 1029.8964, 114.02971),
    new mp.Vector3(1494.6675, 1028.0458, 114.019066),
    new mp.Vector3(1461.1473, 1028.0935, 114.091446),
    new mp.Vector3(1438.0582, 1028.5634, 114.05612),
    new mp.Vector3(1429.8009, 1037.5665, 114.138596),
    new mp.Vector3(1429.6941, 1037.5825, 114.144),
    new mp.Vector3(1392.141, 1037.7965, 114.242615),
    new mp.Vector3(1392.8528, 1075.491, 114.33376),
    new mp.Vector3(1392.7557, 1111.1272, 114.71304),
    new mp.Vector3(1382.602, 1111.7358, 114.554146),
    new mp.Vector3(1370.1212, 1116.8251, 114.103676),
    new mp.Vector3(1361.9722, 1128.3824, 113.66514),
    new mp.Vector3(1354.5912, 1132.3795, 113.43849),
    new mp.Vector3(1348.5067, 1139.09, 113.55832),
    new mp.Vector3(1341.4819, 1137.574, 112.49034),
    new mp.Vector3(1339.253, 1131.9423, 111.12863),
    new mp.Vector3(1338.5941, 1120.5308, 109.65139),
    new mp.Vector3(1336.1222, 1111.5443, 108.68415),
    new mp.Vector3(1329.694, 1104.429, 107.97064),
    new mp.Vector3(1318.5809, 1098.1658, 106.25968),
    new mp.Vector3(1313.6052, 1093.489, 105.73699),], 20);

mp.polygons.addGreenZone(12, [new mp.Vector3(408.56204, -1064.4292, 29.383282), //PDPARK
    new mp.Vector3(406.8392, -1119.1638, 29.44568),
    new mp.Vector3(415.88095, -1125.0236, 29.42544),
    new mp.Vector3(494.0065, -1124.7052, 29.29437),
    new mp.Vector3(494.5089, -1060.5758, 28.607716),], 20);


mp.polygons.addGreenZone(14, [new mp.Vector3(-575.3179, -288.95093, 34.778976), //CITYHALL
    new mp.Vector3(-695.89966, -80.87443, 37.462776),
    new mp.Vector3(-680.9363, -52.43551, 37.640408),
    new mp.Vector3(-634.5581, -41.753197, 41.00213),
    new mp.Vector3(-587.6627, -44.77819, 42.122337),
    new mp.Vector3(-549.4788, -57.074276, 41.720894),
    new mp.Vector3(-479.56635, -98.16545, 38.372963),
    new mp.Vector3(-466.44302, -116.39662, 38.42192),
    new mp.Vector3(-398.73398, -233.54257, 35.745323),
    new mp.Vector3(-412.1907, -300.76953, 34.37318),
    new mp.Vector3(-432.28845, -361.39966, 32.735714),
    new mp.Vector3(-464.87888, -357.8072, 33.68282),
    new mp.Vector3(-546.28986, -343.14423, 34.829556),
    new mp.Vector3(-560.505, -317.91824, 34.77301),], 20);

/* mp.polygons.addGreenZone(15, [new mp.Vector3(-1862.7247, 348.80002, 88.367), //ArmenianPark
                    new mp.Vector3(-1866.8439, 346.99182, 88.37265),
                    new mp.Vector3(-1869.5817, 356.44006, 90.1213),
                    new mp.Vector3(-1868.458, 369.16046, 94.532265),
                    new mp.Vector3(-1861.1206, 378.79083, 99.42206),
                    new mp.Vector3(-1845.0164, 386.90228, 104.60362),
                    new mp.Vector3(-1813.3516, 398.47757, 111.64729),
                    new mp.Vector3(-1804.3824, 400.91946, 112.46325),
                    new mp.Vector3(-1796.8186, 406.4404, 113.03152),
                    new mp.Vector3(-1796.6102, 406.50073, 113.02612),
                    new mp.Vector3(-1788.3088, 405.10562, 112.90588),
                    new mp.Vector3(-1791.3478, 391.58472, 112.44467),
                    new mp.Vector3(-1801.9875, 388.34427, 112.347626),
                    new mp.Vector3(-1811.0079, 392.5676, 111.63857),
                    new mp.Vector3(-1817.6602, 391.40323, 110.617905),
                    new mp.Vector3(-1834.8386, 385.13043, 106.89506),
                    new mp.Vector3(-1852.0364, 377.67224, 101.5371),
                    new mp.Vector3(-1860.9962, 371.49063, 97.13194),
                    new mp.Vector3(-1864.7067, 361.5552, 92.04113),], 10);*/


mp.polygons.addGreenZone(17, [new mp.Vector3(-139.86696, 973.82324, 235.8876), //RM
    new mp.Vector3(-130.0142, 969.8594, 236.01385),
    new mp.Vector3(-128.14151, 966.9912, 236.03291),
    new mp.Vector3(-130.80508, 957.94293, 236.04138),
    new mp.Vector3(-130.50873, 955.229, 236.07333),
    new mp.Vector3(-125.03178, 949.57574, 236.10132),
    new mp.Vector3(-111.765045, 937.76587, 236.03671),
    new mp.Vector3(-95.92844, 924.52576, 235.91742),
    new mp.Vector3(-83.33834, 912.8018, 235.83627),
    new mp.Vector3(-80.1248, 909.2098, 235.77945),
    new mp.Vector3(-69.9093, 914.54175, 235.68617),
    new mp.Vector3(-29.128832, 924.73334, 224.0936),
    new mp.Vector3(-26.17144, 941.28485, 224.94261),
    new mp.Vector3(-25.523088, 947.2093, 223.8735),
    new mp.Vector3(-26.742842, 950.27893, 224.53175),
    new mp.Vector3(-28.869965, 952.122, 225.52377),
    new mp.Vector3(-35.356754, 952.93134, 227.0458),
    new mp.Vector3(-48.23989, 952.6889, 232.12497),
    new mp.Vector3(-45.013153, 983.4787, 232.13005),
    new mp.Vector3(-49.384045, 996.5977, 234.42908),
    new mp.Vector3(-48.16714, 998.76166, 234.35101),
    new mp.Vector3(-70.19962, 1018.0332, 234.45479),
    new mp.Vector3(-72.31201, 1017.09406, 234.50087),
    new mp.Vector3(-77.4452, 1030.9381, 234.43524),
    new mp.Vector3(-117.338165, 1029.0106, 236.05568),
    new mp.Vector3(-142.50917, 1031.8126, 233.58884),
    new mp.Vector3(-148.7125, 1012.8643, 235.38777),
    new mp.Vector3(-149.39508, 1002.7256, 236.69817),
    new mp.Vector3(-147.50096, 990.8089, 237.00755),
    new mp.Vector3(-143.93614, 980.4957, 237.3959),
    new mp.Vector3(-140.96849, 975.5588, 237.38625),], 20);



mp.polygons.addGreenZone(19, [new mp.Vector3(-574.7817, 293.84833, 80.26289), //tequilala
    new mp.Vector3(-549.9799, 291.4935, 79.79078),
    new mp.Vector3(-551.7871, 277.1564, 79.43745),
    new mp.Vector3(-583.51697, 279.20093, 79.4882),], 10);


mp.polygons.addGreenZone(21, [new mp.Vector3(-487.59528, 6024.274, 31.581926), //Sheriffs2
                    new mp.Vector3(-478.32492, 6015.253, 31.34032),
                    new mp.Vector3(-500.68222, 5991.814, 31.350327),
                    new mp.Vector3(-472.0555, 5963.1855, 31.35015),
                    new mp.Vector3(-450.2225, 5984.8594, 31.392895),
                    new mp.Vector3(-438.77502, 5973.8306, 31.489191),
                    new mp.Vector3(-428.65515, 5984.5605, 31.512959),
                    new mp.Vector3(-431.0581, 5988.4214, 31.489895),
                    new mp.Vector3(-423.26727, 5998.804, 31.49002),
                    new mp.Vector3(-421.23813, 6006.8936, 31.487755),
                    new mp.Vector3(-425.83844, 6020.9526, 31.502316),
                    new mp.Vector3(-427.3181, 6025.318, 31.542269),
                    new mp.Vector3(-426.7428, 6031.1523, 31.493135),
                    new mp.Vector3(-441.34534, 6062.1284, 31.345741),
                    new mp.Vector3(-458.9617, 6051.403, 31.437021),
                    new mp.Vector3(-448.70218, 6041.8384, 31.484163),
                    new mp.Vector3(-457.40933, 6032.858, 31.488344),
                    new mp.Vector3(-458.985, 6033.371, 31.340517),
                    new mp.Vector3(-450.84647, 6041.942, 31.330936),
                    new mp.Vector3(-460.89697, 6052.009, 31.339733),], 20);

mp.polygons.addGreenZone(22, [new mp.Vector3(1815.4786, 3649.4792, 34.200233), //Sheriff
    new mp.Vector3(1877.2528, 3684.617, 33.382874),
    new mp.Vector3(1856.5092, 3719.011, 33.003357),
    new mp.Vector3(1796.2598, 3683.3174, 34.165833),], 20);

mp.polygons.addGreenZone(23, [new mp.Vector3(2509.0112, -489.66855, 93.17827), //govfib
    new mp.Vector3(2527.7205, -482.63306, 93.17775),
    new mp.Vector3(2575.9614, -437.0115, 93.12703),
    new mp.Vector3(2575.172, -394.51935, 93.17277),
    new mp.Vector3(2582.4968, -384.07758, 93.14628),
    new mp.Vector3(2582.926, -335.05237, 93.166176),
    new mp.Vector3(2578.7915, -332.59485, 93.148705),
    new mp.Vector3(2578.2876, -326.62524, 92.98696),
    new mp.Vector3(2574.8713, -325.09058, 92.9935),
    new mp.Vector3(2575.3264, -309.3303, 92.98904),
    new mp.Vector3(2556.8994, -309.01492, 93.11322),
    new mp.Vector3(2556.817, -324.8131, 93.123566),
    new mp.Vector3(2553.0625, -325.33887, 92.98562),
    new mp.Vector3(2549.7654, -315.1914, 93.07726),
    new mp.Vector3(2546.5906, -313.90796, 92.98845),
    new mp.Vector3(2542.1194, -309.81396, 92.99422),
    new mp.Vector3(2535.1267, -309.12814, 92.99379),
    new mp.Vector3(2526.6104, -304.21695, 92.98896),
    new mp.Vector3(2513.8445, -303.86658, 93.08778),
    new mp.Vector3(2508.8584, -303.33078, 93.08736),
    new mp.Vector3(2499.6414, -303.85294, 92.99147),
    new mp.Vector3(2485.9053, -304.3912, 92.96966),
    new mp.Vector3(2472.531, -312.81668, 93.05509),
    new mp.Vector3(2460.6252, -325.05753, 92.98629),
    new mp.Vector3(2440.6492, -353.34277, 92.95856),
    new mp.Vector3(2432.0715, -363.55835, 92.98641),
    new mp.Vector3(2432.2236, -385.58844, 92.99417),
    new mp.Vector3(2432.2146, -402.08368, 93.09047),
    new mp.Vector3(2432.0657, -416.6606, 93.07997),], 30);




/*mp.polygons.addGreenZone(26, [new mp.Vector3(-569.18774, 5348.568, 70.24355), //SaleTrees
    new mp.Vector3(-574.2683, 5353.276, 70.20884),
    new mp.Vector3(-579.56, 5348.134, 70.23837),], 8);

mp.polygons.addGreenZone(27, [new mp.Vector3(1033.525, -1956.8193, 31.071468), //SaleOres
    new mp.Vector3(1037.2139, -1972.6416, 31.041412),
    new mp.Vector3(1061.3837, -1989.6783, 31.014715),
    new mp.Vector3(1076.2434, -1969.4639, 31.014664),
    new mp.Vector3(1083.2909, -1959.9921, 32.81573),
    new mp.Vector3(1058.189, -1940.2139, 31.956888),
    new mp.Vector3(1033.2783, -1940.4858, 31.023146),], 8);

/*mp.polygons.addGreenZone(28, [new mp.Vector3(-1275.4154, -601.6907, 25.848875), //GovMineGarage
                    new mp.Vector3(-1288.1425, -585.86957, 21.918303),
                    new mp.Vector3(-1303.1409, -568.3634, 20.796906),
                    new mp.Vector3(-1300.1368, -564.20575, 20.800081),
                    new mp.Vector3(-1304.5427, -558.47864, 20.97408),
                    new mp.Vector3(-1309.5947, -563.6439, 20.794651),
                    new mp.Vector3(-1317.8357, -554.36865, 20.807531),
                    new mp.Vector3(-1311.701, -549.7974, 20.95192),
                    new mp.Vector3(-1323.4702, -535.93066, 20.802784),
                    new mp.Vector3(-1355.3784, -562.71075, 20.899828),
                    new mp.Vector3(-1331.9255, -591.1705, 20.80644),
                    new mp.Vector3(-1309.7106, -572.65936, 20.80278),
                    new mp.Vector3(-1292.3674, -592.0717, 21.921934),], 4); */


/*mp.polygons.addGreenZone(30, [new mp.Vector3(725.42267, -914.6369, 24.749857), //Tent2
    new mp.Vector3(723.60596, -933.8398, 24.479078),
    new mp.Vector3(757.41394, -934.327, 25.09841),
    new mp.Vector3(757.6414, -915.8152, 25.288862),
    new mp.Vector3(757.5285, -913.78436, 25.268147),], 20);*/

mp.polygons.addGreenZone(31, [new mp.Vector3(-1657.1317, -1003.266, 7.2423506), //TentBeach
    new mp.Vector3(-1733.9551, -915.11, 7.6737413),
    new mp.Vector3(-1665.229, -809.17554, 10.220036),
    new mp.Vector3(-1757.039, -761.946, 9.615073),
    new mp.Vector3(-1749.8529, -727.1204, 10.2192),
    new mp.Vector3(-1724.416, -688.87744, 11.145813),
    new mp.Vector3(-1687.0039, -716.0883, 11.276698),
    new mp.Vector3(-1568.7291, -843.5796, 10.042281),
    new mp.Vector3(-1568.2788, -893.3484, 10.1518955),], 35);




mp.polygons.addGreenZone(35, [new mp.Vector3(813.06396, -46.02502, 80.49523), //kazikulica
    new mp.Vector3(1055.9962, 246.88013, 80.99058),
    new mp.Vector3(1227.2931, 325.79352, 81.96471),
    new mp.Vector3(1320.695, 262.48605, 81.15375),
    new mp.Vector3(1066.2609, -153.76451, 74.48974),
    new mp.Vector3(981.7349, -75.88981, 76.790794),
    new mp.Vector3(923.2889, -109.369156, 78.80065),], 50);


/*mp.polygons.addGreenZone(38, [new mp.Vector3(-3.2345526, 6770.7363, 22.7955), //lesnik
    new mp.Vector3(83.117744, 6794.3037, 19.73637),
    new mp.Vector3(254.98053, 6747.3076, 15.318835),
    new mp.Vector3(283.67212, 6837.416, 19.489954),
    new mp.Vector3(253.34262, 6872.7603, 13.269033),
    new mp.Vector3(255.8699, 6905.8906, 10.8775835),
    new mp.Vector3(270.78363, 6938.359, 9.055825),
    new mp.Vector3(248.11609, 6956.051, 7.2029257),
    new mp.Vector3(217.65855, 6958.91, 8.964807),
    new mp.Vector3(200.75323, 6974.262, 9.413637),
    new mp.Vector3(131.15955, 6936.7617, 18.290531),
    new mp.Vector3(99.34452, 6909.0796, 20.542253),], 20);*/

mp.polygons.addGreenZone(39, [new mp.Vector3(-1413.7594, -605.02844, 29.992628), //bagama
    new mp.Vector3(-1383.6073, -585.8752, 29.20503),
    new mp.Vector3(-1361.9569, -623.006, 27.75115),
    new mp.Vector3(-1386.8873, -638.57983, 28.597387),], 10);


/*mp.polygons.addGreenZone(41, [new mp.Vector3(-1489.3353, 2588.0454, 2.2297678), //Lesnik2
    new mp.Vector3(-1538.2546, 2702.831, 4.009369),
    new mp.Vector3(-2437.0867, 2733.2102, 3.07381),
    new mp.Vector3(-2496.8225, 2454.5664, 1.459986),], 20);

mp.polygons.addGreenZone(42, [ new mp.Vector3(-1458.7384, 4486.609, 20.471325), //Lesnik4
    new mp.Vector3(-1453.4667, 4443.3403, 21.254534),
    new mp.Vector3(-1326.5244, 4392.3945, 31.389383),
    new mp.Vector3(-1266.2129, 4440.821, 12.371283),
    new mp.Vector3(-1295.5986, 4481.1226, 19.40273),
    new mp.Vector3(-1324.3765, 4506.5947, 32.040005),
    new mp.Vector3(-1374.4672, 4513.105, 40.62065),], 20);*/


/*mp.polygons.addGreenZone(44, [new mp.Vector3(1302.3737, -2636.5403, 41.987213), //Lesnik6
    new mp.Vector3(1365.8281, -2588.0225, 48.644825),
    new mp.Vector3(1421.2632, -2582.614, 48.27766),
    new mp.Vector3(1419.5919, -2606.7854, 48.067593),
    new mp.Vector3(1453.7448, -2628.9421, 48.25175),
    new mp.Vector3(1502.4329, -2619.291, 46.476204),
    new mp.Vector3(1524.7079, -2648.5574, 40.406815),
    new mp.Vector3(1474.2468, -2685.2651, 37.51596),
    new mp.Vector3(1337.6882, -2666.4104, 32.49181),], 20);*/



mp.polygons.addGreenZone(51, [ new mp.Vector3(1921.5912, 4680.6436, 40.72635), //questems2
    new mp.Vector3(1926.8455, 4679.1875, 40.637978),
    new mp.Vector3(1938.167, 4672.809, 40.642975),
    new mp.Vector3(1946.4805, 4668.151, 40.627216),
    new mp.Vector3(1953.461, 4664.7344, 40.73067),
    new mp.Vector3(1967.8909, 4657.354, 40.87961),
    new mp.Vector3(1985.6365, 4647.517, 41.03515),
    new mp.Vector3(1992.6364, 4643.857, 40.9866),
    new mp.Vector3(1996.61, 4637.6694, 41.031567),
    new mp.Vector3(1995.1969, 4630.311, 41.01612),
    new mp.Vector3(1980.8674, 4619.052, 40.731873),
    new mp.Vector3(1965.5499, 4612.2915, 40.240723),
    new mp.Vector3(1953.5951, 4607.872, 39.758823),
    new mp.Vector3(1940.7407, 4603.679, 39.228867),
    new mp.Vector3(1927.9496, 4600.85, 38.875263),
    new mp.Vector3(1918.8375, 4602.126, 38.287525),
    new mp.Vector3(1913.2509, 4609.534, 38.21564),
    new mp.Vector3(1913.783, 4623.7407, 39.256348),
    new mp.Vector3(1918.22, 4639.8154, 39.81221),
    new mp.Vector3(1921.2775, 4649.6104, 40.105972),
    new mp.Vector3(1923.1736, 4657.943, 40.2075),
    new mp.Vector3(1923.2694, 4665.271, 40.36832),
    new mp.Vector3(1921.7781, 4672.667, 40.602734),], 8);


mp.polygons.addGreenZone(55, [new mp.Vector3(382.70303, -649.2442, 29.222075), //BUS1
    new mp.Vector3(388.56628, -634.7907, 28.96914),
    new mp.Vector3(396.54388, -619.70886, 28.916119),
    new mp.Vector3(405.15244, -605.7499, 28.785225),
    new mp.Vector3(414.6972, -591.623, 28.737833),
    new mp.Vector3(423.36536, -579.7601, 28.735498),
    new mp.Vector3(431.85843, -568.2729, 28.735466),
    new mp.Vector3(443.70474, -552.1667, 28.711472),
    new mp.Vector3(442.2719, -551.04266, 28.702013),
    new mp.Vector3(465.24323, -519.0735, 28.653042),
    new mp.Vector3(483.84302, -552.95276, 29.174784),
    new mp.Vector3(484.44147, -557.33185, 29.174784),
    new mp.Vector3(481.21613, -586.1731, 29.174784),
    new mp.Vector3(479.02856, -604.2613, 29.54326),
    new mp.Vector3(474.2296, -609.6446, 29.181873),
    new mp.Vector3(467.96057, -665.475, 27.050177),
    new mp.Vector3(443.22733, -665.4654, 28.672123),
    new mp.Vector3(414.20096, -665.62085, 29.263866),
    new mp.Vector3(392.2025, -665.53534, 29.282534),
    new mp.Vector3(388.05008, -664.2246, 29.287718),
    new mp.Vector3(385.3705, -662.0031, 29.268763),
    new mp.Vector3(382.98788, -658.2078, 29.257425),
    new mp.Vector3(382.19583, -653.46265, 29.251997),], 10);

/*mp.polygons.addGreenZone(56, [new mp.Vector3(102.81948, -2624.8254, 6.022698), //MatWarZone
                    new mp.Vector3(129.51782, -2683.9058, 5.9996424),
                    new mp.Vector3(127.784584, -2706.3115, 6.070706),
                    new mp.Vector3(75.56373, -2752.358, 5.9912877),
                    new mp.Vector3(9.377713, -2758.9143, 5.99837),
                    new mp.Vector3(8.364515, -2751.7258, 5.9920874),
                    new mp.Vector3(-0.7684552, -2683.6755, 4.6189117),
                    new mp.Vector3(-29.432861, -2656.5671, 5.998203),
                    new mp.Vector3(-77.27949, -2652.7273, 5.1665792),
                    new mp.Vector3(-104.30065, -2602.3364, 5.9995437),], 8);*/



/*mp.polygons.addGreenZone(61, [new mp.Vector3(-883.2649, -2171.8557, 9.809046), //Hotel3
                    new mp.Vector3(-871.54236, -2183.563, 9.809442),
                    new mp.Vector3(-875.16156, -2202.142, 8.339207),
                    new mp.Vector3(-899.2831, -2180.4553, 8.637559),], 10);

mp.polygons.addGreenZone(62, [new mp.Vector3(-1270.4894, 312.7873, 65.510445), //hotel2
                    new mp.Vector3(-1275.618, 316.98105, 65.50006),
                    new mp.Vector3(-1311.5819, 298.92603, 64.802444),
                    new mp.Vector3(-1261.159, 276.7209, 64.77637),], 20);*/


mp.polygons.addGreenZone(64, [new mp.Vector3(675.2703, 182.6854, 80.75444), //electric
    new mp.Vector3(739.22504, 153.26454, 80.988396),
    new mp.Vector3(741.0066, 144.26726, 80.88457),
    new mp.Vector3(708.6638, 94.71754, 80.754456),
    new mp.Vector3(642.2534, 92.306854, 80.8903),], 20);


mp.polygons.addGreenZone(67, [new mp.Vector3(362.91147, 3413.9207, 36.368763), //trucker
    new mp.Vector3(315.58902, 3394.7014, 36.61851),
    new mp.Vector3(303.90652, 3415.3452, 36.90165),
    new mp.Vector3(352.28787, 3446.9468, 35.592266),], 20);

mp.polygons.addGreenZone(68, [new mp.Vector3(151.86256, 75.96932, 82.330826), //gopostal
    new mp.Vector3(156.82213, 88.52116, 85.91666),
    new mp.Vector3(110.23645, 104.92452, 80.64801),
    new mp.Vector3(96.53684, 97.241135, 79.16204),], 10);

mp.polygons.addGreenZone(69, [new mp.Vector3(1085.0442, 207.82875, -51.98765), //kazikinside
    new mp.Vector3(1086.8733, 255.32405, -51.760277),
    new mp.Vector3(1151.5161, 311.77615, -55.85225),
    new mp.Vector3(1166.9015, 196.33157, -51.45663),
    new mp.Vector3(1095.434, 164.92516, -51.82433),], 10);


mp.polygons.addGreenZone(71, [new mp.Vector3(-1371.233, 24.066444, 54.79624), // New1
    new mp.Vector3(-1320.4507, 3.6481447, 51.873596),
    new mp.Vector3(-1292.2981, -32.07172, 48.1963),
    new mp.Vector3(-1254.2817, -52.028053, 45.36229),
    new mp.Vector3(-1080.0513, -144.96092, 40.550083),
    new mp.Vector3(-1051.1062, -144.85051, 40.666706),
    new mp.Vector3(-1028.0225, -133.68153, 40.72756),
    new mp.Vector3(-998.8267, -130.92122, 39.48942),
    new mp.Vector3(-964.2632, -119.365105, 38.991684),
    new mp.Vector3(-924.65533, -94.37599, 38.577026),
    new mp.Vector3(-924.7686, -80.94382, 38.566257),
    new mp.Vector3(-1042.2662, 102.54799, 53.351524),
    new mp.Vector3(-1070.0782, 145.64622, 58.91514),
    new mp.Vector3(-1086.6599, 174.61038, 61.477516),
    new mp.Vector3(-1108.4729, 234.67865, 65.88895),
    new mp.Vector3(-1125.2394, 238.13222, 66.980965),
    new mp.Vector3(-1160.16, 225.06483, 67.43033),
    new mp.Vector3(-1213.0205, 214.0212, 67.301346),
    new mp.Vector3(-1246.924, 201.96733, 63.458035),
    new mp.Vector3(-1328.4526, 193.30821, 58.80488),
    new mp.Vector3(-1362.1635, 185.95195, 58.852165),
    new mp.Vector3(-1392.5139, 163.55473, 57.831768),], 10);

mp.polygons.addGreenZone(72, [new mp.Vector3(-2344.9016, 3203.466, 32.82676),
    new mp.Vector3(-2310.1865, 3263.7332, 32.89886),
    new mp.Vector3(-2337.9414, 3280.226, 32.83513),
    new mp.Vector3(-2368.2395, 3216.8193, 33.015324),], 10);

/*mp.polygons.addGreenZone(73, [new mp.Vector3(-1653.3973, -818.077, 10.175586),
    new mp.Vector3(-1735.1162, -915.1335, 7.7961245),
    new mp.Vector3(-1656.4669, -999.0361, 8.091717),
    new mp.Vector3(-1566.9458, -891.5086, 10.1798315),], 10);*/

mp.polygons.addGreenZone(74, [new mp.Vector3(347.7032, -649.7481, 37.493587),
    new mp.Vector3(374.8273, -603.24786, 37.49358),
    new mp.Vector3(397.41705, -616.49817, 37.493587),
    new mp.Vector3(381.58237, -648.246, 37.493587),], 10);
        
            mp.polygons.addGreenZone(77, [new mp.Vector3(-1734.0774, -915.3308, 7.685117),
                new mp.Vector3(-1775.0624, -958.26746, 4.71752),
                new mp.Vector3(-1682.6664, -1034.3357, 4.629029),
                new mp.Vector3(-1657.815, -1003.52576, 7.280758),], 10);

                mp.polygons.addGreenZone(78, [new mp.Vector3(-500.89136, -1149.9635, 19.984423),
                    new mp.Vector3(-498.7103, -1128.2958, 22.661205),
                    new mp.Vector3(-477.4801, -1115.4183, 27.091415),
                    new mp.Vector3(-422.8486, -1132.878, 29.562565),
                    new mp.Vector3(-431.0904, -1214.0226, 20.744247),
                    new mp.Vector3(-469.73846, -1214.0458, 21.364878),
                    new mp.Vector3(-484.9979, -1174.1255, 19.77981),], 10);
                    
                    mp.polygons.addGreenZone(79, [
                        new mp.Vector3(104.14217, -331.35602, 43.86927),
                        new mp.Vector3(160.64517, -350.4753, 44.612587),
                        new mp.Vector3(118.57296, -461.60187, 41.123245),
                        new mp.Vector3(95.31176, -465.4966, 42.48976),
                        new mp.Vector3(75.01505, -419.22946, 37.527668),], 10);
                        
                                        mp.polygons.addGreenZone(85,[
                                            new mp.Vector3(-1045.2808, -1305.7832, 5.8352075),
                                            new mp.Vector3(-1082.8278, -1461.7926, 4.9784646),
                                            new mp.Vector3(-1010.5465, -1433.7375, 5.0572433),
                                            new mp.Vector3(-997.56415, -1327.1133, 5.4574223),
                                            new mp.Vector3(-1040.3367, -1303.3511, 5.8197703),],40);
      
                                            mp.polygons.addGreenZone(86,[
                                                new mp.Vector3(-937.0012, 6019.753, 1.7815481),
                                                new mp.Vector3(-845.47345, 6054.2256, 2.613824),
                                                new mp.Vector3(-967.4604, 6290.281, 1.9477129),
                                                new mp.Vector3(-1041.2993, 6247.377, 2.1019664),],40);   

                                            mp.polygons.addGreenZone(87,[
                                                    new mp.Vector3(-722.1106, -362.2311, 34.446453),
                                                    new mp.Vector3(-735.6159, -396.6554, 35.463833),
                                                    new mp.Vector3(-651.35114, -415.72714, 34.642395),
                                                    new mp.Vector3(-653.1691, -392.7246, 34.87387),],40);
                                            
                                            mp.polygons.addGreenZone(88,[
                                                        new mp.Vector3(-73.00148, -1123.585, 25.938549),
                                                        new mp.Vector3(-33.34486, -1014.1938, 29.019543),
                                                        new mp.Vector3(59.24876, -1048.589, 29.26538),
                                                        new mp.Vector3(40.224895, -1155.6475, 29.291996),
                                                        new mp.Vector3(-84.14159, -1155.7485, 26.656446)
                                                        ,],40);   
                                            
                                                        mp.polygons.addGreenZone(89,[
                                                            new mp.Vector3(187.6555, -1119.4639, 29.271645),
                                                            new mp.Vector3(77.88512, -1117.5255, 29.147629),
                                                            new mp.Vector3(93.73999, -1080.7008, 29.84265),
                                                            new mp.Vector3(190.3015, -1089.928, 29.043383)
                                                            ,],50);
                                            
                                                            mp.polygons.addGreenZone(90,[
                                                                new mp.Vector3(-986.5996, -2746.2026, 13.3987055),
                                                                new mp.Vector3(-1003.1433, -2780.2246, 13.770623),
                                                                new mp.Vector3(-1122.0308, -2706.264, 15.100637),
                                                                new mp.Vector3(-1086.6638, -2672.3052, 13.522567)
                                                                ,],40);      
                                                             
                                                                mp.polygons.addGreenZone(91,[
                                                                    new mp.Vector3(-243.8547, -1451.9131, 31.287136),
                                                                    new mp.Vector3(-181.49812, -1503.5171, 32.20194),
                                                                    new mp.Vector3(-242.02718, -1573.276, 33.901432),
                                                                    new mp.Vector3(-274.51566, -1548.8076, 32.929092),
                                                                    new mp.Vector3(-254.34863, -1452.1298, 31.599192)
                                                                    ,],40);  

                                                                    mp.polygons.addGreenZone(92,[
                                                                        new mp.Vector3(-34.208313, -1838.56, 25.669878),
                                                                        new mp.Vector3(-53.200054, -1861.1038, 26.018164),
                                                                        new mp.Vector3(-138.85776, -1790.685, 29.583435),
                                                                        new mp.Vector3(-118.5128, -1767.6512, 29.605688)
                                                                        ,],40);
                                                                        
                                                                mp.polygons.addGreenZone(93,[
                                                                            new mp.Vector3(488.09964, -1300.1183, 29.100805),
                                                                            new mp.Vector3(527.2483, -1360.1448, 29.221752),
                                                                            new mp.Vector3(526.5677, -1416.4275, 29.02935),
                                                                            new mp.Vector3(440.76547, -1393.4617, 29.152021),
                                                                            new mp.Vector3(477.0384, -1347.2083, 36.080624),
                                                                            new mp.Vector3(435.86765, -1310.0339, 30.334637)
                                                                            ,],40);   
                                                                
                                                                            mp.polygons.addGreenZone(94,[
                                                                                new mp.Vector3(931.9657, -2474.0115, 28.77459),
                                                                                new mp.Vector3(1054.7079, -2484.875, 32.99873),
                                                                                new mp.Vector3(1046.875, -2560.952, 28.735384),
                                                                                new mp.Vector3(924.46014, -2550.343, 28.231014)
                                                                                ,],40);       
                                                                                
                                                                                mp.polygons.addGreenZone(95,[
                                                                                    new mp.Vector3(963.8046, -1775.5459, 31.500986),
                                                                                    new mp.Vector3(995.10236, -1776.4565, 31.889912),
                                                                                    new mp.Vector3(988.43427, -1881.248, 30.54628),
                                                                                    new mp.Vector3(955.11, -1876.8925, 30.930735)
                                                                                    ,],40);                       
                                