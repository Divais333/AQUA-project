using Redage.SDK;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using NeptuneEvo.Utils.Mailer.Classes;
using NeptuneEvo.Utils.Mailer.Data;
using System.Linq;

namespace NeptuneEvo.Utils.Mailer
{
    public class MailerManager
    {
        private static readonly nLog Log = new nLog("Mailer");
        private static List<MailMessageData> _messages = new List<MailMessageData>();

        public static void AddMailMessage(string email, string subject, string body)
        {
            var msg = new MailMessageData(email, subject, body);
            msg.IsSended = false;
            _messages.Add(msg);
        }

        public static void Initialize()
        {
            var thread = new Thread(new ParameterizedThreadStart(Worker));
            thread.IsBackground = true;
            thread.Start();
        }

        private static void Worker(object obj)
        {
            try
            {
                while (true)
                {
                    Thread.Sleep(1000);
                    foreach (var msg in _messages.ToList())
                    {
                        if (!msg.IsSended)
                        {
                            var sender = new MailAddress(Config.MAIL);
                            var recipient = new MailAddress(msg.Mail);

                            var message = new MailMessage(sender, recipient)
                            {
                                Subject = msg.Subject,
                                Body = msg.Body,
                                IsBodyHtml = true
                            };

                            var smtpClient = new SmtpClient
                            {
                                Host = Config.HOST,
                                Port = Config.PORT,
                                EnableSsl = true,
                                DeliveryMethod = SmtpDeliveryMethod.Network,
                                UseDefaultCredentials = false,
                                Credentials = new NetworkCredential(sender.Address, Config.PASSWORD)
                            };

                            try
                            {
                                smtpClient.Send(message);
                                msg.IsSended = true;
                                Log.Write($"Сообщение с успешно отправлено на {msg.Mail}!", nLog.Type.Success);
                            }
                            catch (Exception ex) { Log.Write("Отправка почтового сообщения: \n" + ex.ToString(), nLog.Type.Error); msg.IsSended = true; }
                        }
                    }
                }
            }
            catch (Exception ex) { Log.Write("Worker: \n" + ex.Message); }
        }
    }
}
