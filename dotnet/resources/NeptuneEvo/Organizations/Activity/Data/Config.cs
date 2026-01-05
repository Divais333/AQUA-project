using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Organizations.Activity.Data
{
    public class Config
    {
        // Цена в час за каждый актив
        public static readonly int PRICE_FOR_ANY_ACTIVIY = 10000;

         public static readonly int PRICE_FOR_ANY_ACTIVIY_DONATERB = 100;

        // Минимальное количество игроков с одной организации
        public static readonly int MINIMAL_PLAYERS_FROM_ORGANIZATION_TO_START = 1;

        // Время, за которое игрок может захватить точку
        public static readonly int TIME_TO_WAR = 240;
    }
}
