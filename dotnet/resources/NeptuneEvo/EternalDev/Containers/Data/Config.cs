using GTANetworkAPI;
using System;
using System.Collections.Generic;
using NeptuneEvo.EternalDev.Containers.Classes;
using NeptuneEvo.EternalDev.Containers.Enums;
using Newtonsoft.Json;

namespace NeptuneEvo.EternalDev.Containers.Data
{
    public class Config
    {
        /// <summary>
        /// Название команды для старта аукциона
        /// </summary>
        [JsonProperty("command_start")]
        public const string COMMAND_START = "startcont";

        /// <summary>
        /// Минимальный уровень администратора для использования команд связанных с системой контейнеров
        /// </summary>
        [JsonProperty("admin_lvl")]
        public static readonly int ADMIN_LVL = 7;

        /// <summary>
        /// Название блипа
        /// </summary>
        [JsonProperty("blip_name")]
        public static readonly string BLIP_NAME = "Аукцион контейнеров";

        /// <summary>
        /// Спрайт блипа на карте
        /// Все спрайты и цвета - https://wiki.rage.mp/index.php?title=Blips
        /// </summary>
        [JsonProperty("blip_sprite")]
        public static readonly short BLIP_SPRITE = 842;

        /// <summary>
        /// Цвет блипа на карте, когда аукцион не проводится
        /// Все спрайты и цвета - https://wiki.rage.mp/index.php?title=Blips
        /// </summary>
        [JsonProperty("blip_inactive_color")]
        public static readonly byte BLIP_INACTIVE_COLOR = 4;

        /// <summary>
        /// Цвет блипа на карте, когда аукцион проводится
        /// Все спрайты и цвета - https://wiki.rage.mp/index.php?title=Blips
        /// </summary>
        [JsonProperty("blip_active_color")]
        public static readonly byte BLIP_ACTIVE_COLOR = 2;

        /// <summary>
        /// Зона проведения аукциона
        /// </summary>
        [JsonProperty("location")]
        public static readonly Vector3 LOCATION = new Vector3(884.9928, -2938.086, 5.900781);

        /// <summary>
        /// Продолжительность аукциона в минутах
        /// </summary>
        [JsonProperty("container_auction_duration")]
        public static readonly int CONTAINER_AUCTION_DURATION = 10; //                    40

        /// <summary>
        /// Время в минутах, в течении которого, победитель может забрать приз
        /// </summary>
        [JsonProperty("time_to_claim_prize")]
        public static readonly int TIME_TO_CLAIM_PRIZE = 1;

        /// <summary>
        /// Время в секундах, когда при ставках время будет увеличиваться
        /// </summary>
        [JsonProperty("time_rule_to_add_by_bet")]
        public static readonly int TIME_RULE_TO_ADD_BY_BET = 60;

        /// <summary>
        /// Время в секундах, когда при ставке увлечивается конец на текущее значение
        /// </summary>
        [JsonProperty("time_add_auction_by_bet")]
        public static readonly int TIME_ADD_AUCTION_BY_BET = 30;

        /// <summary>
        /// Расписание проведения аукциона контейнеров
        /// </summary>
        [JsonProperty("auction_time")]
        public static readonly Dictionary<DayOfWeek, int[]> AUCTION_TIME = new Dictionary<DayOfWeek, int[]>()
        {
            { DayOfWeek.Monday, new int[] { 18 } },
            { DayOfWeek.Tuesday, new int[] { 18 } },
            { DayOfWeek.Wednesday, new int[] { 18 } },
            { DayOfWeek.Thursday, new int[] { 18 } },
            { DayOfWeek.Friday, new int[] { 18 } },
            { DayOfWeek.Saturday, new int[] { 18 } },
            { DayOfWeek.Sunday, new int[] { 18 } },
        };

        /// <summary>
        /// Настройка всех типов контейнеров
        /// </summary>
        [JsonProperty("container_settings")]
        public static readonly Dictionary<ContainerType, ContainerSettingsData> CONTAINER_SETTINGS = new Dictionary<ContainerType, ContainerSettingsData>()
        {
            { ContainerType.Low, new ContainerSettingsData(name: "Низкий класс", prizes: new List<PrizeData>()
                {
                    new PrizeData("fordgt", chance: 40, rarity: Rarity.Red, price: 12000),
                    new PrizeData("panamera17turbo", chance: 40, rarity: Rarity.Purple, price: 12000),
                    new PrizeData("Comet2", chance: 30, rarity: Rarity.Blue),
                    new PrizeData("Banshee2", chance: 40, rarity: Rarity.Blue),
                    new PrizeData("x6m", chance: 40, rarity: Rarity.Blue, price: 12000),
                    new PrizeData("x5me70", chance: 40, rarity: Rarity.Blue, price: 12000),
                    new PrizeData("urus", chance: 40, rarity: Rarity.Blue, price: 12000),
                    new PrizeData("octavia18", chance: 40, rarity: Rarity.Blue, price: 12000),
                    new PrizeData("rs7", chance: 40, rarity: Rarity.Blue, price: 12000),


                    //x6m x5me70 urus octavia18 fordgt purple rs7 panamera17turbo
                }, isDonate: false, containerModel: "prop_container_02a", leftDoorModel: "prop_cntrdoor_ld_l", rightDoorModel: "prop_cntrdoor_ld_r")
            },
            { ContainerType.Medium, new ContainerSettingsData(name: "Средний класс", prizes: new List<PrizeData>()
                {
                    new PrizeData("ghost", chance: 1, rarity: Rarity.Gold),
                    new PrizeData("ram2", chance: 8, rarity: Rarity.Red),
                    new PrizeData("matiz", chance: 8, rarity: Rarity.Red),
                    new PrizeData("vclass", chance: 30, rarity: Rarity.Purple),
                    new PrizeData("asvj", chance: 30, rarity: Rarity.Purple),
                    new PrizeData("g63", chance: 30, rarity: Rarity.Purple),
                    new PrizeData("s600", chance: 30, rarity: Rarity.Purple),
                    new PrizeData("priora", chance: 30, rarity: Rarity.Purple),
                    new PrizeData("urban", chance: 30, rarity: Rarity.Purple),
                    new PrizeData("Comet2", chance: 30, rarity: Rarity.Purple),
                    new PrizeData("Banshee2", chance: 40, rarity: Rarity.Blue),
                    new PrizeData("Blazer", chance: 40, rarity: Rarity.Gray, price: 12000),
                }, isDonate: false, containerModel: "prop_container_02a", leftDoorModel: "prop_cntrdoor_ld_l", rightDoorModel: "prop_cntrdoor_ld_r")
            },
            { ContainerType.Premium, new ContainerSettingsData(name: "Премиум класс", prizes: new List<PrizeData>()
                {
                    new PrizeData("cyber", chance: 1, rarity: Rarity.Gold),
                    new PrizeData("m5cs", chance: 1, rarity: Rarity.Gold),
                    new PrizeData("sian", chance: 1, rarity: Rarity.Gold),
                    new PrizeData("bdivo", chance: 8, rarity: Rarity.Red),
                    new PrizeData("regera", chance: 8, rarity: Rarity.Red),
                    new PrizeData("v4sp", chance: 8, rarity: Rarity.Red),
                    new PrizeData("jesko20", chance: 8, rarity: Rarity.Red),
                    new PrizeData("vclass", chance: 15, rarity: Rarity.Purple),
                    new PrizeData("asvj", chance: 15, rarity: Rarity.Purple),
                    new PrizeData("g63", chance: 30, rarity: Rarity.Purple),
                    new PrizeData("s600", chance: 30, rarity: Rarity.Purple),
                    new PrizeData("priora", chance: 30, rarity: Rarity.Purple),
                    new PrizeData("urban", chance: 30, rarity: Rarity.Purple),
                    new PrizeData("m5e60", chance: 30, rarity: Rarity.Blue),
                    new PrizeData("viper", chance: 30, rarity: Rarity.Blue),
                    new PrizeData("supragr", chance: 30, rarity: Rarity.Blue),
                    new PrizeData("subwrx", chance: 30, rarity: Rarity.Blue),
                    new PrizeData("skyline", chance: 30, rarity: Rarity.Blue),
                    new PrizeData("Blazer", chance: 40, rarity: Rarity.Gray, price: 12000),
                }, isDonate: false, containerModel: "prop_container_02a", leftDoorModel: "prop_cntrdoor_ld_l", rightDoorModel: "prop_cntrdoor_ld_r")
            },
        };
    }
}
