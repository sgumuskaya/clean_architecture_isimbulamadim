using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net.Security;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Core.Entities
{
    public class Methods
    {
        public string HtmlToPlainText(string html)
        {
            if (string.IsNullOrEmpty(html)) return string.Empty;

            // tüm HTML taglarını sil
            var text = Regex.Replace(html, "<.*?>", string.Empty);

            // HTML entity’lerini decode et (&nbsp; → boşluk, &amp; → & vs.)
            return System.Net.WebUtility.HtmlDecode(text);
        }
        public bool IsValidEmail(string strIn)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(strIn);
                return addr.Address == strIn;
            }
            catch
            {
                return false;
            }

        }
        //public string sha256(string randomString)
        //{
        //    var crypt = new SHA256Managed();
        //    string hash = String.Empty;
        //    byte[] crypto = crypt.ComputeHash(Encoding.ASCII.GetBytes(randomString));
        //    foreach (byte theByte in crypto)
        //    {
        //        hash += theByte.ToString("x2");
        //    }
        //    return hash;
        //}
        public string sha256(string input)
        {
            if (input is null) throw new ArgumentNullException(nameof(input));

            var bytes = Encoding.UTF8.GetBytes(input);
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(bytes);
                return ToHex(hash);
            }
        }
        private static string ToHex(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        public static string getHtmlFromUrlStatic(string url)
        {
            string html = "";
            //Methods.sendMail("serdargumuskaya@gmail.com", "aaa", url);
            System.Net.HttpWebRequest request = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);

            System.Net.HttpWebResponse response = (System.Net.HttpWebResponse)request.GetResponse();
            // get the response stream.
            //Stream responseStream = response.GetResponseStream();
            // use a stream reader that understands UTF8
            System.IO.StreamReader reader = new System.IO.StreamReader(response.GetResponseStream(), System.Text.Encoding.UTF8);
            html = reader.ReadToEnd();
            // close the reader
            reader.Close();
            response.Close();
            return html;//return content html
        }
        public string GenerateUrl(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";

            // 1. Küçük harfe çevir (Kültür bağımsız)
            text = text.ToLowerInvariant();

            // 2. Türkçe karakter dönüşümü
            text = text.Replace('ç', 'c')
                       .Replace('ğ', 'g')
                       .Replace('ı', 'i')
                       .Replace('ö', 'o')
                       .Replace('ş', 's')
                       .Replace('ü', 'u');

            // 3. Alfanümerik olmayan (harf ve sayı dışındaki) tüm karakterleri boşlukla değiştir
            // Bu adım; ?, !, @, #, $, %, ^, *, (, ), +, . gibi tüm karakterleri temizler
            text = Regex.Replace(text, @"[^a-z0-9\s-]", "");

            // 4. Birden fazla boşluğu tek bir boşluğa indir ve boşlukları tireye çevir
            text = Regex.Replace(text, @"\s+", "-").Trim();

            // 5. Birden fazla tire oluşmuşsa (yan yana) bunları teke indir
            text = Regex.Replace(text, @"-+", "-");

            // 6. Başta veya sonda tire kaldıysa temizle
            return text.Trim('-');
        }
        public string convertTurkishToEnglishCharacters(string turkishWord, int maxSize)
        {
            if (maxSize == 0)
                maxSize = turkishWord.Length;
            turkishWord = turkishWord.Trim();
            turkishWord = turkishWord.Replace("Ü", "U");
            turkishWord = turkishWord.Replace("ü", "u");
            turkishWord = turkishWord.Replace("Ö", "O");
            turkishWord = turkishWord.Replace("ö", "o");
            turkishWord = turkishWord.Replace("İ", "i");
            turkishWord = turkishWord.Replace("I", "i");
            turkishWord = turkishWord.Replace("ı", "i");
            turkishWord = turkishWord.Replace("Ş", "S");
            turkishWord = turkishWord.Replace("ş", "s");
            turkishWord = turkishWord.Replace("Ğ", "G");
            turkishWord = turkishWord.Replace("ğ", "g");
            turkishWord = turkishWord.Replace("Ç", "C");
            turkishWord = turkishWord.Replace("ç", "c");
            turkishWord = turkishWord.Replace("â", "a");
            turkishWord = turkishWord.Replace("û", "u");
            turkishWord = turkishWord.Replace(",", "");
            turkishWord = turkishWord.Replace(".", "");
            turkishWord = turkishWord.Replace("'", "");
            turkishWord = turkishWord.Replace("’", "");
            turkishWord = turkishWord.Replace("´", "");
            turkishWord = turkishWord.Replace("`", "");

            turkishWord = turkishWord.Replace(" ", "-");
            turkishWord = turkishWord.Replace("_", "-");
            turkishWord = turkishWord.Replace("/", "-");
            turkishWord = turkishWord.Replace("?", "");
            turkishWord = turkishWord.Replace(":", "");
            turkishWord = turkishWord.Replace(")", "");
            turkishWord = turkishWord.Replace("(", "");
            turkishWord = turkishWord.Replace("”", "");
            turkishWord = turkishWord.Replace("“", "");
            turkishWord = turkishWord.Replace("&", "");
            turkishWord = turkishWord.Replace("*", "");

            turkishWord = turkishWord.ToLower();

            turkishWord = getStringSummary2(turkishWord, maxSize);

            return turkishWord;
        }
        public string getStringSummary2(string input, int width)
        {
            string output = "";
            input = Regex.Replace(input, @"<(.|\n)*?>", "");
            if (input.Length > width)
            {
                output = HtmlRemoval.StripTagsRegex(killHackedCharacters(input.Substring(0, width)));
            }
            else
            {
                output = HtmlRemoval.StripTagsRegex(killHackedCharacters(input));
            }
            return output;
        }
        public string killHackedCharacters(string strInput)
        {
            if (strInput == null || strInput == "" || strInput.Length == 0)
            {
                return "";
            }
            else
            {
                string[] array1 = new string[10];
                string str;

                str = strInput.Trim();
                //str = str.Replace("<", "");
                //str = str.Replace("%", "-");
                //str = str.Replace(">", "");
                //str = str.Replace("<", "");
                str = str.Replace("'", "`");
                str = str.Replace("sCrIpT", "scrpt");
                str = str.Replace("script", "scrpt");
                str = str.Replace("src", "sr");
                str = str.Replace("sRc", "sr");
                str = str.Replace("&#60;", ".");
                str = str.Replace("<!--\">", "");
                return str;
            }
        }
        public static string sendMail(
            string mailTo,
            string mailSubject,
            string mailBody,
            string attachmentPath,
            string replyTo, 
            IConfiguration _config
            )
        {
            string returnMessage = "";
            string username = "";
            string password = "";
            username = _config.GetValue<string>("mail_from");// System.Configuration.ConfigurationManager.AppSettings["mail_username"];
            password = _config.GetValue<string>("mail_password");// System.Configuration.ConfigurationManager.AppSettings["mail_password"];

            try
            {
                if (mailTo == null || mailTo == "")
                    mailTo = "serdargumuskaya@gmail.com";

                MailMessage mail = new MailMessage();
                //SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
                SmtpClient SmtpServer = new SmtpClient(_config.GetValue<string>("mail_smtp"));

                //mail.From = new MailAddress("bilgi@isimbulamadim.com", "isimbulamadim?com");
                mail.From = new MailAddress(username
                    , _config.GetValue<string>("mail_from_name"));


                //Mail To
                string mailTosStr = mailTo;
                if (mailTosStr != null
                    && mailTosStr != "")
                {
                    string[] mailTos = mailTosStr.Split(',');
                    if (mailTos.Length > 0)
                    {
                        for (int i = 0; i < mailTos.Length; i++)
                        {
                            MailAddress to = new MailAddress(mailTos[i]);
                            mail.To.Add(to);
                        }
                    }
                }
                //mail.To.Add(mailTo);
                //Mail To

                //Mail CC

                mail.Subject = mailSubject;
                mail.Body = mailBody;


                if (replyTo != null
                    && replyTo != "")
                {
                    MailAddress mailReplyTo = new MailAddress(replyTo);
                    mail.ReplyTo = mailReplyTo;
                }


                mail.IsBodyHtml = true;

                //SmtpServer.Port = 587;
                //SmtpServer.Port = Convert.ToInt16(System.Configuration.ConfigurationManager.AppSettings["mail_smtp_port"]);
                SmtpServer.Port = 587;
                //SmtpServer.Credentials = new System.Net.NetworkCredential(username, password);
                SmtpServer.EnableSsl = true;




                SmtpServer.UseDefaultCredentials = false;
                SmtpServer.Credentials = new NetworkCredential(username, password);
                SmtpServer.EnableSsl = Convert.ToBoolean(true);


                //NEVER_EAT_POISON_Disable_CertificateValidation();
                //if (Methods.IsValidEmail(mailTo))//Geçerli bir email adresiyse !!!mailTo birden fazla mail içerebilir
                SmtpServer.Send(mail);
                //MessageBox.Show("mail Send");
                returnMessage = "OK";
            }
            catch (Exception ex)
            {
                returnMessage = "Hata: " + ex.ToString();
            }
            return returnMessage;
        }

        public static string sendMailYandex(string mailTo, string mailBcc, string mailSubject, string mailBody, string replyTo, IConfiguration _config)
        {
            string returnMessage = "";



            var emailListString = "serdar@gumuskaya.net";

            string username = "";
            string password = "";
            //username = System.Configuration.ConfigurationManager.AppSettings["mail_username"];
            //password = System.Configuration.ConfigurationManager.AppSettings["mail_password"];
            username = _config.GetValue<string>("mail_username");
            password = _config.GetValue<string>("mail_password");

            if (mailTo == null || mailTo == "")
                mailTo = "serdargumuskaya@gmail.com";

            // Configure the client:
            using (var client = new System.Net.Mail.SmtpClient(_config.GetValue<string>("mail_smtp"))
            {
                DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network
            })
            {
                // client.Port = 465; // Gives timeout error
                client.Port = Convert.ToInt32(_config.GetValue<string>("mail_smtp_port"));
                client.UseDefaultCredentials = Convert.ToBoolean(_config.GetValue<string>("mail_use_default_credentials"));
                client.EnableSsl = Convert.ToBoolean(_config.GetValue<string>("mail_enable_ssl"));

                // Create the credentials:
                var credentials = new System.Net.NetworkCredential(username, password);

                client.Credentials = credentials;
                try
                {
                    // Create the message:
                    var mail = new System.Net.Mail.MailMessage(_config.GetValue<string>("mail_from"), mailTo)
                    {
                        Subject = mailSubject,
                        Body = mailBody,
                        IsBodyHtml = true
                    };
                    if (mailBcc != null
                        && mailBcc != "")
                    {
                        mail.Bcc.Add(new System.Net.Mail.MailAddress(mailBcc));
                    }


                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    returnMessage = "Error: " + ex.ToString() + "#" + ex.StackTrace + "#" + ex.Source + "#" + ex.InnerException;

                    //log insert

                    //log insert
                }

                return returnMessage;
                //Console.ReadKey();
            }
        }
     
        static void NEVER_EAT_POISON_Disable_CertificateValidation()
        {
            // Disabling certificate validation can expose you to a man-in-the-middle attack
            // which may allow your encrypted message to be read by an attacker
            // https://stackoverflow.com/a/14907718/740639
            ServicePointManager.ServerCertificateValidationCallback =
                delegate (
                    object s,
                    X509Certificate certificate,
                    X509Chain chain,
                    SslPolicyErrors sslPolicyErrors
                ) {
                    return true;
                };
        }
    }
}
