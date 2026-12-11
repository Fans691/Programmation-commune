using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace chatbot
{
    public class TwilioSender
    {
  public static void sendSms(string ACCOUNT_SID, string AUTH_TOKEN, string to, string body) {
    string urlStr = "https://api.twilio.com/2010-04-01/Accounts/" + ACCOUNT_SID + "/Messages.json";
    URL url = new URL(urlStr);
    string authStr = ACCOUNT_SID + ":" + AUTH_TOKEN;
    string base64Auth = Base64.getEncoder().encodeToString(authStr.getBytes(StandardCharsets.UTF_8));
    HttpURLConnection conn = (HttpURLConnection)url.openConnection();
    conn.setDoOutput(true);
    conn.setRequestMethod("POST");
    conn.setRequestProperty("Authorization", "Basic " + base64Auth);
    conn.setRequestProperty("Content-Type", "application/x-www-form-urlencoded");
    string data = "To=" + URLEncoder.encode("whatsapp:+261340530020", "UTF-8") + "&From=" + URLEncoder.encode("whatsapp:+14155238886", "UTF-8") + "&Body=" + URLEncoder.encode(body, "UTF-8");
    { using Stream os = conn.getOutputStream();
      os.write(data.getBytes(StandardCharsets.UTF_8));
    }
    int responseCode = conn.getResponseCode();
    Console.WriteLine("Twilio API Response Code: " + responseCode);
    if (responseCode >= 200 && responseCode < 300) {
      Console.WriteLine("Message sent successfully!");
    } else {
      Console.WriteLine("Error response from Twilio API.");
    }
  }
    }
}
