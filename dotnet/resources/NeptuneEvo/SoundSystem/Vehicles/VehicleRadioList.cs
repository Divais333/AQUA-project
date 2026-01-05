using NeptuneEvo.Handles;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.SoundSystem.Vehicles
{
    public class VehicleRadioList
    {
        public static List<VehicleRadioItem> List = new List<VehicleRadioItem>()
        {
            new VehicleRadioItem(1, "Я на AQUA - AQUA PROJECT", "MEDSON", "http://cdngta5aqua.b-cdn.net/sound/spotify/aquabymedson.mp3", "01:06"),
            new VehicleRadioItem(2, "Это 2 Сервер - AQUA PROJECT", "MEDSON", "http://cdngta5aqua.b-cdn.net/sound/spotify/aquareborns.mp3", "02:29"),
            new VehicleRadioItem(3, "ПОСЛЕДНЯЯ AQUA", "MEDSON", "http://cdnx.aquapro.fun/cloud/sound/spotify/lastaqua.mp3", "02:42"),
            new VehicleRadioItem(4, "Bad Boys", "Inner Circle", "https://gta5ghost.eu/cdn/cdn/cloud/cloud/sound/bedboys.mp3", "03:52"),
            new VehicleRadioItem(5, "BRODYAGA FUNK", "Inner Circle", "http://cdngta5aqua.b-cdn.net/sound/spotify/EternxlkzBrodyagaFunk.mp3", "01:57"),
            new VehicleRadioItem(6, "Дымок", "Inner Circle", "http://cdngta5aqua.b-cdn.net/sound/spotify/Dimok.mp3", "02:19"),
            new VehicleRadioItem(7, "Acalari Bomba", "Aiaaiai", "http://cdngta5aqua.b-cdn.net/sound/spotify/acalaribombaarabian.mp3", "03:33"),
            new VehicleRadioItem(8, "Kaito Shoma", "Disco Stu", "http://cdngta5aqua.b-cdn.net/sound/spotify/Kaito.mp3", "02:21"),
            new VehicleRadioItem(9, "Apillsinjuice", "Freetato", "http://cdngta5aqua.b-cdn.net/sound/spotify/apillsinjuice-freetato-mp3.mp3", "01:49"),
            new VehicleRadioItem(10, "Нефертити", "Игорь цыба", "http://cdngta5aqua.b-cdn.net/sound/spotify/Icyk_Cyper_Igor_cyba_Nefertiti.mp3", "02:09"),
            new VehicleRadioItem(11, "Муси-Пуси", "Игорь цыба", "http://cdngta5aqua.b-cdn.net/sound/spotify/mysipysi.mp3", "03:12"),
            new VehicleRadioItem(12, "Басы долбят", "SOSKA 69", "http://cdngta5aqua.b-cdn.net/sound/spotify/soska-69-basy-dolbyat-mp3.mp3", "02:24"),
            new VehicleRadioItem(13, "Ты заставлял меня...", "Daryana", "http://cdngta5aqua.b-cdn.net/sound/spotify/Daryana_Ty_zastavlyal_menya_sosat_polnaya.mp3", "02:10"),
            new VehicleRadioItem(14, "Синий трактор", "BLUE TRAKTARIST", "http://cdngta5aqua.b-cdn.net/sound/spotify/edet-traktor-po-polyam.mp3", "08:31"),
            new VehicleRadioItem(15, "Я Плачу", "A.V.G", "https://cdngta5aqua.b-cdn.net/sound/spotify/A.V.G%20-%20%D0%AF%20%D0%9F%D0%BB%D0%B0%D1%87%D1%83.mp3", "01:54"),
            new VehicleRadioItem(16, "ЗА ДЕНЬГИ ДА", "INSTASAMKA", "http://cdngta5aqua.b-cdn.net/sound/spotify/instasamka-za-dengi-da-mp3.mp3", "01:59"),
            new VehicleRadioItem(17, "Водила чувствует мой вайб он начинает", "BUSHIDO ZHO", "http://cdngta5aqua.b-cdn.net/sound/spotify/vodila-chuvstvuet-moj-vajb-on-nachinaet-bushido-zho.mp3", "01:50"),
            new VehicleRadioItem(18, "Кракен это современный...", "KRAKEN", "http://cdngta5aqua.b-cdn.net/sound/spotify/kraken.mp3", "00:57"),


        };

        public static void Init(ExtPlayer player) => Trigger.ClientEvent(player, "client.vehicleAudio.init", JsonConvert.SerializeObject(List));
    }

    public class VehicleRadioItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string Duration { get; set; }

        public VehicleRadioItem(int id, string name, string description, string url, string duration)
        {
            Id = id;
            Name = name;
            Description = description;
            Url = url;
            Duration = duration;
        }
    }
}
