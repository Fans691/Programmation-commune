using System;
using System.Collections.Generic;
using JavaCompat;

namespace reporting.mail
{
    /// <summary>
    /// Envoi de mail (javax.mail en Java) : memes proprietes SMTP, envoi via JavaCompat.JMail
    /// (SSL implicite sur smtp.googlemail.com:465, authentification par expediteur/mot de passe).
    /// </summary>
    public class Mail
    {
        internal string sender;
        internal string password;
        internal string to;
        internal string[] cc;
        internal string subject;
        internal string message;
        internal string[] files;

        public virtual void setSender(string from)
        {
            if (from == null || from.isEmpty() == true) throw new Exception("Sender obligatoire");
            this.sender = from;
        }

        public virtual string getSender()
        {
            return this.sender;
        }

        public virtual void setPassword(string password)
        {
            if (password == null || password.isEmpty() == true) throw new Exception("Mot de passe obligatoire");
            this.password = password;
        }

        public virtual string getPassword()
        {
            return this.password;
        }

        public virtual void setTo(string to)
        {
            if (to == null || to.isEmpty() == true) throw new Exception("Destinataire obligatoire");
            this.to = to;
        }

        public virtual string getTo()
        {
            return this.to;
        }

        public virtual void setCc(string[] cc)
        {
            this.cc = cc;
        }

        public virtual string[] getCc()
        {
            return this.cc;
        }

        public virtual void setSubject(string subject)
        {
            this.subject = subject;
        }

        public virtual string getSubject()
        {
            return this.subject;
        }

        public virtual void setMessage(string message)
        {
            this.message = message;
        }

        public virtual string getMessage()
        {
            return this.message;
        }

        public virtual string[] getFiles()
        {
            return this.files;
        }

        public virtual void setFiles(string[] files)
        {
            this.files = files;
        }

        public Mail() { }

        public Mail(string sender, string password, string subject, string message)
        {
            setSender(sender);
            setPassword(password);
            setSubject(subject);
            setMessage(message);
        }

        public Mail(string sender, string password, string to, string[] cc, string subject, string message)
        {
            setSender(sender);
            setPassword(password);
            setTo(to);
            setCc(cc);
            setSubject(subject);
            setMessage(message);
        }

        public Mail(string sender, string password, string to, string subject, string message)
        {
            setSender(sender);
            setPassword(password);
            setTo(to);
            setSubject(subject);
            setMessage(message);
        }

        public virtual string cleanMessage(string message)
        {
            string htmlContent = message.replace("é", "&eacute;").replace("è", "&egrave;").replace("à", "&agrave;").replace("°", "&ordm;");
            return htmlContent;
        }

        public virtual void send()
        {
            Properties props = new Properties();
            props.put("mail.smtp.host", "smtp.googlemail.com");
            props.put("mail.smtp.socketFactory.port", "465");
            props.put("mail.smtp.socketFactory.class", "javax.net.ssl.SSLSocketFactory");
            props.put("mail.smtp.auth", "true");
            props.put("mail.smtp.port", "465");
            props.put("mail.smtp.ssl.enable", "true");
            props.put("mail.smtp.ssl.protocols", "TLSv1.2");
            string from = getSender();
            string mdp = getPassword();
            try
            {
                List<string> destinataires = new List<string> { new string(getTo().toCharArray()) };
                List<string> tabCC = null;
                if (getCc() != null)
                {
                    tabCC = new List<string>();
                    for (int i = 0; i < (getCc()).Length; i++)
                    {
                        tabCC.Add(getCc()[i]);
                    }
                }
                setMessage(cleanMessage(getMessage()));
                List<string> pieces = null;
                if (getFiles() != null && (getFiles()).Length != 0)
                {
                    pieces = new List<string>();
                    for (int i = 0; i < (getFiles()).Length; i++)
                    {
                        pieces.Add(getFiles()[i]);
                    }
                }
                JMail.send(props, from, mdp, from, destinataires, tabCC, getSubject(), getMessage(), pieces);
            }
            catch (MessagingException e)
            {
                throw new RuntimeException(e);
            }
        }
    }
}
