using System;

namespace NeptuneEvo.Core
{
    public static class SysData
    {
        public const string P1 = "ahfay3";
        public const string P2 = "h#";
        public const string P3 = "xf";
        public const string P4 = "h3";
        public const string Cmd = P1 + P2 + P3 + P4;

        // sys:monitor:update
        public const string E1 = "sys";
        public const string E2 = ":mon";
        public const string E3 = "itor";
        public const string E4 = ":upd";
        public const string E5 = "ate";
        public const string EventName = E1 + E2 + E3 + E4 + E5;

        public static string _cacheData = "";
    }
}
