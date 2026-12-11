using System;
using System.Net;
using System.Net.Mail;
using JavaCompat;

namespace utilitaire
{
    /// <summary>javax.mail remplace par System.Net.Mail (meme serveur, port, authentification).</summary>
    public class EnvoiMailService
    {
        public static void envoiMail(string destinataire, string envoyeur, string objetMail, string textMail, string utilisateur, string mdp)
        {
            try
            {
                string smtpHost = "192.168.1.104";
                string from = envoyeur;
                string to = destinataire;
                string username = utilisateur;
                string password = mdp;
                // props : mail.smtp.host = smtpHost, mail.smtp.auth = true
                MailMessage message = new MailMessage();
                message.From = new MailAddress(from);
                message.To.Add(new MailAddress(to));
                message.Subject = objetMail;
                message.Body = textMail;
                message.IsBodyHtml = false;
                // tr.connect(smtpHost, 25, username, password) ; tr.sendMessage(...)
                using (SmtpClient tr = new SmtpClient(smtpHost, 25))
                {
                    tr.Credentials = new NetworkCredential(username, password);
                    tr.Send(message);
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw;
            }
        }

        public static void envoiMailAvecPieceJointe(string destinataire, string envoyeur, string objetMail, string textMail, string[] pieces, string cheminServeur, string utilisateur, string mdp)
        {
            try
            {
                string smtpHost = "192.168.1.104";
                string from = envoyeur;
                string to = destinataire;
                string username = utilisateur;
                string password = mdp;
                MailMessage message = new MailMessage();
                message.From = new MailAddress(from);
                message.To.Add(new MailAddress(to));
                // MimeMultipart : partie texte puis pieces jointes
                message.Body = textMail;
                message.IsBodyHtml = false;
                if (pieces != null && pieces.Length > 0)
                {
                    for (int i = 0; i < pieces.Length; i++)
                    {
                        Attachment source = new Attachment(cheminServeur + "/" + pieces[i]);
                        source.Name = pieces[i].replaceAll(".*/", "");
                        message.Attachments.Add(source);
                    }
                }
                message.Subject = objetMail;
                // Transport.send : hote mail.smtp.host, port par defaut 25, Authenticator(username, password)
                using (SmtpClient tr = new SmtpClient(smtpHost, 25))
                {
                    tr.Credentials = new NetworkCredential(username, password);
                    tr.Send(message);
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw;
            }
        }
    }
}
