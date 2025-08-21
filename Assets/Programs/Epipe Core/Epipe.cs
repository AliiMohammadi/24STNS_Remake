using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using OpenPop.Mime;
using OpenPop.Pop3;
using System.Configuration;
using System.Diagnostics;

namespace EpipeCore
{
    /// <summary>
    /// کلاس ای پایپ یک هسته برای برقرای ارتباط بین چند سیستم با استفاده از ترفند ایمل بازی است
    /// </summary>
    public class Epipe
    {
        public PipeInfo Pipeinfo;

        SmtpClient client;

        Pop3Client pop = new Pop3Client();

        /// <summary>
        /// تعداد پیام های دریافتی
        /// </summary>
        public int MessagesCount
        {
            get
            {
                return pop.GetMessageCount();
            }
        }

        public Epipe(string Inductoremail,string emailPassword,string Headname)
        {
            Pipeinfo = new PipeInfo();

            Pipeinfo.InductorEmail = new MailAddress(Inductoremail);
            Pipeinfo.EmailPass = emailPassword;
            Pipeinfo.HeadName = Headname;

            Initilize();
        }
        public Epipe(PipeInfo pipeInfo)
        {
            Pipeinfo = pipeInfo;
            Initilize();

        }
        void Initilize()
        {
            try
            {
                client = new SmtpClient("smtp.gmail.com", 587);
                client.UseDefaultCredentials = false;
                client.EnableSsl = true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Connection failed: {ex.Message}");
            }
        }

        /// <summary>
        /// ارسال ایمیل به لوله
        /// </summary>
        /// <param name="Message"></param>
        /// <param name="Title"></param>
        /// <param name="TargetHead"></param>
        /// <exception cref="Exception"></exception>
        public void SendMessage(string Message,string Title,string TargetHead)
        {
            try
            {
                client.Credentials = new NetworkCredential(Pipeinfo.InductorEmail.Address, Pipeinfo.EmailPass);

                MailAddress from = new MailAddress(Pipeinfo.InductorEmail.Address);
                MailAddress to = new MailAddress(Pipeinfo.InductorEmail.Address);
                MailMessage message = new MailMessage(from, to);

                message.Body = Message;
                message.BodyEncoding = Encoding.UTF8;
                message.Subject = Pipeinfo.HeadName + "_" + Title + "_" + TargetHead;
                message.SubjectEncoding = Encoding.UTF8;

                client.Send(message);

                message.Dispose();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// دریافت پیام های مخصوص دستگاه خودمون
        /// </summary>
        /// <returns></returns>
        public List<Message> GetHeadMessages()
        {
            return GetAllMessages().Where(x=> x.Headers.Subject.EndsWith(Pipeinfo.HeadName)).ToList();
        }

        /// <summary>
        /// دریافت تمامی پیام های لوله
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public List<Message> GetAllMessages()
        {
            try
            {
                using (pop = new Pop3Client())
                {

                    pop.Connect("pop.gmail.com", 995, true);
                    pop.Authenticate(Pipeinfo.InductorEmail.Address, Pipeinfo.EmailPass, AuthenticationMethod.UsernameAndPassword);

                    List<Message> lis = new List<Message>();
                    
                    for (int number = pop.GetMessageCount(); number > 0; number--)
                        if (pop.GetMessage(number).MessagePart.Body != null)
                            lis.Add(pop.GetMessage(number));

                    return lis;
                }
            }
            catch (Exception ex)
            {

                throw new Exception($"Failed to get messages: {ex.Message}");
            }
        }
    }
}
