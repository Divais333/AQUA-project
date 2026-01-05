using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.Utils.Mailer.Classes
{
    public class MailMessageData
    {
        public string Mail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public bool IsSended { get; set; } = false;

        public MailMessageData(string mail, string sub, string body)
        {
            Mail = mail; Subject = sub; Body = body; IsSended = false;
        }
    }
}
