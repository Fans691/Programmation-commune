using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;

namespace JavaCompat
{
    /// <summary>
    /// Envoi SMTP equivalent a javax.mail (Session + Transport.send) a partir des memes proprietes :
    /// mail.smtp.host, mail.smtp.port, mail.smtp.auth, mail.smtp.ssl.enable (SSL implicite, ex. port 465)
    /// et mail.smtp.starttls.enable (STARTTLS, ex. port 587). System.Net.Mail.SmtpClient ne gere pas le
    /// SSL implicite : ce client minimal (EHLO, STARTTLS, AUTH LOGIN, MAIL/RCPT/DATA, MIME) le remplace.
    /// </summary>
    public static class JMail
    {
        public static void send(Properties props, string user, string password, string from,
            IList<string> to, IList<string> cc, string subject, string html, IList<string> fichiers)
        {
            string host = props.getProperty("mail.smtp.host");
            int port = Integer.parseInt(props.getProperty("mail.smtp.port") ?? "25");
            bool sslImplicite = "true".Equals(props.getProperty("mail.smtp.ssl.enable"), StringComparison.OrdinalIgnoreCase);
            bool starttls = "true".Equals(props.getProperty("mail.smtp.starttls.enable"), StringComparison.OrdinalIgnoreCase);
            bool auth = "true".Equals(props.getProperty("mail.smtp.auth"), StringComparison.OrdinalIgnoreCase);
            if (from == null) from = user;
            var destinataires = new List<string>();
            if (to != null) destinataires.AddRange(to.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));
            if (cc != null) destinataires.AddRange(cc.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));
            if (destinataires.Count == 0) throw new MessagingException("No recipient addresses");

            using (var tcp = new TcpClient())
            {
                tcp.Connect(host, port);
                Stream flux = tcp.GetStream();
                if (sslImplicite)
                {
                    var ssl = new SslStream(flux, false);
                    ssl.AuthenticateAsClient(host);
                    flux = ssl;
                }
                var lecteur = new StreamReader(flux, Encoding.ASCII);
                Attendre(lecteur, 220);
                Commande(flux, lecteur, "EHLO " + System.Net.Dns.GetHostName(), 250);
                if (starttls && !sslImplicite)
                {
                    Commande(flux, lecteur, "STARTTLS", 220);
                    var ssl = new SslStream(flux, false);
                    ssl.AuthenticateAsClient(host);
                    flux = ssl;
                    lecteur = new StreamReader(flux, Encoding.ASCII);
                    Commande(flux, lecteur, "EHLO " + System.Net.Dns.GetHostName(), 250);
                }
                if (auth && user != null)
                {
                    Commande(flux, lecteur, "AUTH LOGIN", 334);
                    Commande(flux, lecteur, Convert.ToBase64String(Encoding.UTF8.GetBytes(user)), 334);
                    Commande(flux, lecteur, Convert.ToBase64String(Encoding.UTF8.GetBytes(password ?? "")), 235);
                }
                Commande(flux, lecteur, "MAIL FROM:<" + from + ">", 250);
                foreach (string d in destinataires) Commande(flux, lecteur, "RCPT TO:<" + d + ">", 250, 251);
                Commande(flux, lecteur, "DATA", 354);
                string corps = ConstruireMime(from, to, cc, subject, html, fichiers);
                Ecrire(flux, corps.Replace("\r\n.", "\r\n..") + "\r\n.");
                Attendre(lecteur, 250);
                try { Commande(flux, lecteur, "QUIT", 221); } catch (Exception) { }
            }
        }

        private static string ConstruireMime(string from, IList<string> to, IList<string> cc, string subject, string html, IList<string> fichiers)
        {
            string frontiere = "----=_Part_" + Guid.NewGuid().ToString("N");
            var sb = new StringBuilder();
            sb.Append("From: ").Append(from).Append("\r\n");
            if (to != null && to.Count > 0) sb.Append("To: ").Append(string.Join(", ", to)).Append("\r\n");
            if (cc != null && cc.Count > 0) sb.Append("Cc: ").Append(string.Join(", ", cc)).Append("\r\n");
            sb.Append("Subject: =?UTF-8?B?").Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(subject ?? ""))).Append("?=\r\n");
            sb.Append("Date: ").Append(DateTime.Now.ToString("ddd, dd MMM yyyy HH:mm:ss zzz", System.Globalization.CultureInfo.InvariantCulture).Remove(29, 1)).Append("\r\n");
            sb.Append("MIME-Version: 1.0\r\n");
            sb.Append("Content-Type: multipart/mixed; boundary=\"").Append(frontiere).Append("\"\r\n\r\n");
            sb.Append("--").Append(frontiere).Append("\r\n");
            sb.Append("Content-Type: text/html; charset=UTF-8\r\n");
            sb.Append("Content-Transfer-Encoding: base64\r\n\r\n");
            sb.Append(Base64Lignes(Encoding.UTF8.GetBytes(html ?? ""))).Append("\r\n");
            if (fichiers != null)
            {
                foreach (string f in fichiers)
                {
                    string nom = Path.GetFileName(f);
                    sb.Append("--").Append(frontiere).Append("\r\n");
                    sb.Append("Content-Type: application/octet-stream; name=\"").Append(nom).Append("\"\r\n");
                    sb.Append("Content-Transfer-Encoding: base64\r\n");
                    sb.Append("Content-Disposition: attachment; filename=\"").Append(nom).Append("\"\r\n\r\n");
                    sb.Append(Base64Lignes(File.ReadAllBytes(f))).Append("\r\n");
                }
            }
            sb.Append("--").Append(frontiere).Append("--\r\n");
            return sb.ToString();
        }

        private static string Base64Lignes(byte[] donnees)
        {
            string b = Convert.ToBase64String(donnees);
            var sb = new StringBuilder();
            for (int i = 0; i < b.Length; i += 76) sb.Append(b, i, Math.Min(76, b.Length - i)).Append("\r\n");
            return sb.ToString();
        }

        private static void Ecrire(Stream flux, string ligne)
        {
            byte[] o = Encoding.UTF8.GetBytes(ligne + "\r\n");
            flux.Write(o, 0, o.Length);
            flux.Flush();
        }

        private static void Commande(Stream flux, StreamReader lecteur, string cmd, params int[] attendus)
        {
            Ecrire(flux, cmd);
            Attendre(lecteur, attendus);
        }

        private static void Attendre(StreamReader lecteur, params int[] attendus)
        {
            string ligne;
            do
            {
                ligne = lecteur.ReadLine();
                if (ligne == null) throw new MessagingException("Connexion SMTP fermee");
            }
            while (ligne.Length > 3 && ligne[3] == '-');
            int code = int.Parse(ligne.Substring(0, 3));
            if (Array.IndexOf(attendus, code) < 0) throw new MessagingException(ligne);
        }
    }
}
