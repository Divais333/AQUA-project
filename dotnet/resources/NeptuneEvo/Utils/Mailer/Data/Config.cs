using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Utils.Mailer.Data
{
    public class Config
    {
        /// <summary>
        /// Адрес почты, откуда будет приходить сообщение
        /// </summary>
        public static readonly string MAIL = "gta5aqua@outlook.com";

        /// <summary>
        /// Пароль от адреса электронной почты
        /// </summary>
        public static readonly string PASSWORD = "VnPf=ohtB";

        /// <summary>
        /// Хост smtp для почты
        /// </summary>
        public static readonly string HOST = "smtp.office365.com";

        /// <summary>
        /// Порт
        /// </summary>
        public static readonly int PORT = 587;
    }
}
