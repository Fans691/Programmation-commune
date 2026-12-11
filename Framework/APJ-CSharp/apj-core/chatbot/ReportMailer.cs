using System;
using System.Collections.Generic;
using System.Linq;
using JavaCompat;

namespace chatbot
{
    public class ReportMailer
    {
        public static void sendReportEmail(string from, string password, string to, string iaResp, string chartConfig)
        {
            string host = "smtp.gmail.com";
            Properties props = new Properties();
            props.put("mail.smtp.auth", "true");
            props.put("mail.smtp.starttls.enable", "true");
            props.put("mail.smtp.host", host);
            props.put("mail.smtp.port", "587");
            string chartUrl = "https://quickchart.io/chart?c=" + URLEncoder.encode(chartConfig, "UTF-8");
            string htmlContent = "<p>" + iaResp + "</p><p><b>Chart:</b></p><img src='" + chartUrl + "' alt='Chart'/>";
            // InternetAddress.parse(to) : liste d'adresses separees par des virgules
            List<string> destinataires = to.split(",").Select(x => x.trim()).Where(x => x.Length > 0).ToList();
            JMail.send(props, from, password, from, destinataires, null, "Async Reports", htmlContent, null);
        }
    }
}
