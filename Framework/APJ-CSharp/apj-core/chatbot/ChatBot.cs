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
    public class ChatBot
    {
  private string value;
  public ChatBot(string value, string url) {
    setValue(value);
    setUrl(url);
  }
  private string url;
  public virtual string getValue() {
    return this.value;
  }
  public virtual void setValue(string value) {
    this.value = value;
  }
  public virtual string getUrl() {
    return this.url;
  }
  public virtual void setUrl(string url) {
    this.url = url;
  }
  private static string extractRelevantResponseChatGPT(string jsonResponse) {
    int index = jsonResponse.indexOf("\"content\":");
    if (index != -1) {
      int start = jsonResponse.indexOf("\"", index + 10) + 1;
      int end = jsonResponse.indexOf("\"", start);
      return jsonResponse.substring(start, end);
    }
    return jsonResponse;
  }
  public static string removeAllDoubleQuotes(string json) {
    return json.replace("\"", "");
  }
  public static void triggerSessionEndpoint(string apiUrl) {
    string urlStr = apiUrl + "/apps/asyncAgent/users/u_123/sessions/s_123";
    URL url = new URL(urlStr);
    HttpURLConnection conn = (HttpURLConnection)url.openConnection();
    conn.setRequestMethod("POST");
    conn.setRequestProperty("Content-Type", "application/json");
    conn.setDoOutput(false);
    int responseCode = conn.getResponseCode();
    Console.WriteLine("POST request sent. Response code: " + responseCode);
    conn.disconnect();
  } public static void sendMessage(string apiUrl, string message, string phone) {
    BufferedReader br;
    URL url = new URL(apiUrl);
    Console.WriteLine("eto 1 " + apiUrl);
    HttpURLConnection conn = (HttpURLConnection)url.openConnection();
    Console.WriteLine("eto 2 " + apiUrl);
    conn.setRequestMethod("POST");
    conn.setRequestProperty("Content-Type", "application/json");
    conn.setDoOutput(true);
    JSONObject json = new JSONObject();
    json.put("message", message);
    json.put("phone", phone);
    string jsonBody = json.toString();
    Console.WriteLine("eto 3 " + apiUrl);
    { using Stream os = conn.getOutputStream();
      byte[] input = jsonBody.getBytes("utf-8");
      os.write(input, 0, input.Length);
    }
    Console.WriteLine("eto 4 " + apiUrl);
    int responseCode = conn.getResponseCode();
    Console.WriteLine("POST request sent. Response code: " + responseCode);
    if (responseCode >= 200 && responseCode < 300) {
      br = new BufferedReader(new InputStreamReader(conn.getInputStream(), "utf-8"));
    } else {
      br = new BufferedReader(new InputStreamReader(conn.getErrorStream(), "utf-8"));
    }
    StringBuilder response = new StringBuilder();
    string responseLine;
    while ((responseLine = br.readLine()) != null) {
      response.append(responseLine.trim());
    }
    Console.WriteLine("Response: " + response.toString());
    conn.disconnect();
  }
  public static string sendMessageWithFile(string prompt, JFile file, string apiUrl) {
    string base64Data = encodeFileToBase64(file);
    string requestBody = JString.format("{\n  \"app_name\": \"asyncAgent\",\n  \"user_id\": \"u_123\",\n  \"session_id\": \"s_123\",\n  \"new_message\": {\n    \"role\": \"user\",\n    \"parts\": [\n      {\"text\": \"%s\"},\n      {\n        \"inline_data\": {\n          \"mime_type\": \"image/png\",\n          \"data\": \"%s\"\n        }\n      }\n    ]\n  }\n}", new object[] {
          escapeJson(prompt), base64Data
        });
    URL url = new URL(apiUrl);
    HttpURLConnection connection = (HttpURLConnection)url.openConnection();
    connection.setRequestMethod("POST");
    connection.setRequestProperty("Content-Type", "application/json");
    connection.setDoOutput(true);
    { using Stream os = connection.getOutputStream();
      byte[] input = requestBody.getBytes(StandardCharsets.UTF_8);
      os.write(input, 0, input.Length);
    }
    int responseCode = connection.getResponseCode();
    Console.WriteLine("Response Code: " + responseCode);
    try { using (BufferedReader br = new BufferedReader(new InputStreamReader((responseCode >= 200 && responseCode < 300) ? connection
            .getInputStream() : connection
            .getErrorStream(), StandardCharsets.UTF_8))) {
      StringBuilder response = new StringBuilder();
      string responseLine;
      while ((responseLine = br.readLine()) != null) {
        response.append(responseLine.trim());
      }
      string jsonResponse = response.toString();
      Console.WriteLine("Raw Response: " + jsonResponse);
      return jsonResponse;
    } } finally {
      connection.disconnect();
    }
  }
  private static string encodeFileToBase64(JFile file) {
    ByteArrayOutputStream buffer = new ByteArrayOutputStream();
    { using Stream @is = new FileInputStream(file);
      byte[] data = new byte[8192];
      int nRead;
      while ((nRead = @is.read(data, 0, data.Length)) != -1) {
        buffer.write(data, 0, nRead);
      }
    }
    byte[] fileBytes = buffer.toByteArray();
    return Base64.getEncoder().encodeToString(fileBytes);
  }
  private static string escapeJson(string text) {
    return text.replace("\"", "\\\"").replace("\n", "\\n").replace("\r", "\\r");
  }
  public static string callGenerativeAI(string prompt, string apiUrl, string apiKey) {
    URL url = new URL(apiUrl);
    HttpURLConnection connection = (HttpURLConnection)url.openConnection();
    connection.setRequestMethod("POST");
    connection.setRequestProperty("Content-Type", "application/json");
    connection.setRequestProperty("X-goog-api-key", apiKey);
    connection.setDoOutput(true);
    string requestBody = JString.format("{\n  \"contents\": [{\n    \"parts\":[{\"text\": \"%s\" }]\n  }]\n}", new object[] { prompt });
    Console.WriteLine("ay " + requestBody);
    try { using Stream os = connection.getOutputStream();
      byte[] input = requestBody.getBytes(StandardCharsets.UTF_8);
      os.write(input, 0, input.Length);
      int responseCode = connection.getResponseCode();
      Console.WriteLine("Response Code: " + responseCode);
      if (responseCode == 200) {
        using (BufferedReader br = new BufferedReader(new InputStreamReader(connection
                .getInputStream(), StandardCharsets.UTF_8))) {
          StringBuilder response = new StringBuilder();
          string responseLine;
          while ((responseLine = br.readLine()) != null) {
            response.append(responseLine.trim());
          }
          string jsonResponse = response.toString();
          return extractRelevantResponse(jsonResponse);
        }
      }
      Console.WriteLine("Error: " + connection.getResponseMessage());
      using (BufferedReader br = new BufferedReader(new InputStreamReader(connection
              .getErrorStream(), StandardCharsets.UTF_8))) {
        string errorLine;
        while ((errorLine = br.readLine()) != null) {
          Console.Error.WriteLine("Error Details: " + errorLine);
        }
      }
    } finally {
      connection.disconnect();
    }
    return null;
  }
  public static string callGenerativeAI(string prompt, string apiUrl) {
    URL url = new URL(apiUrl);
    HttpURLConnection connection = (HttpURLConnection)url.openConnection();
    connection.setRequestMethod("POST");
    connection.setRequestProperty("Content-Type", "application/json");
    connection.setDoOutput(true);
    string requestBody = JString.format("{\n  \"contents\": [{\n    \"parts\":[{\"text\": \"%s\" }]\n  }]\n}", new object[] { prompt });
    Console.WriteLine("ay " + requestBody);
    try { using Stream os = connection.getOutputStream();
      byte[] input = requestBody.getBytes(StandardCharsets.UTF_8);
      os.write(input, 0, input.Length);
      int responseCode = connection.getResponseCode();
      Console.WriteLine("Response Code: " + responseCode);
      if (responseCode == 200) {
        using (BufferedReader br = new BufferedReader(new InputStreamReader(connection
                .getInputStream(), StandardCharsets.UTF_8))) {
          StringBuilder response = new StringBuilder();
          string responseLine;
          while ((responseLine = br.readLine()) != null) {
            response.append(responseLine.trim());
          }
          string jsonResponse = response.toString();
          return extractRelevantResponse(jsonResponse);
        }
      }
      Console.WriteLine("Error: " + connection.getResponseMessage());
      using (BufferedReader br = new BufferedReader(new InputStreamReader(connection
              .getErrorStream(), StandardCharsets.UTF_8))) {
        string errorLine;
        while ((errorLine = br.readLine()) != null) {
          Console.Error.WriteLine("Error Details: " + errorLine);
        }
      }
    } finally {
      connection.disconnect();
    }
    return null;
  }
  public static string callGenerativeAILocal(string prompt, string apiUrl) {
    string ollamaUrl = "http://localhost:11434/api/generate";
    try {
      HttpURLConnection con = (HttpURLConnection)(new URL(ollamaUrl)).openConnection();
      con.setRequestMethod("POST");
      con.setRequestProperty("Content-Type", "application/json");
      con.setDoOutput(true);
      string jsonInput = "{\"model\": \"phi3:3.8b\", \"prompt\": \"" + escapeJson(prompt) + "\", \"stream\": false}";
      { using Stream os = con.getOutputStream();
        os.write(jsonInput.getBytes(StandardCharsets.UTF_8));
      }
      int responseCode = con.getResponseCode();
      if (responseCode == 200) {
        { using BufferedReader br = new BufferedReader(new InputStreamReader(con.getInputStream(), StandardCharsets.UTF_8));
          StringBuilder response = new StringBuilder();
          string line;
          while ((line = br.readLine()) != null) {
            response.append(line.trim());
          }
          return extractRelevantResponse(response.toString());
        }
      }
      Console.WriteLine("Ollama error: " + responseCode);
      throw new Exception("Ollama failed");
    }
    catch (Exception e) {
      Console.WriteLine("Fallback to Gemini: " + e.getMessage());
      URL url = new URL(apiUrl);
      HttpURLConnection connection = (HttpURLConnection)url.openConnection();
      connection.setRequestMethod("POST");
      connection.setRequestProperty("Content-Type", "application/json");
      connection.setDoOutput(true);
      string requestBody = JString.format("{\"contents\": [{\"parts\": [{\"text\": \"%s\"}]}]}", new object[] { escapeJson(prompt) });
      { using Stream os = connection.getOutputStream();
        os.write(requestBody.getBytes(StandardCharsets.UTF_8));
      }
      int responseCode = connection.getResponseCode();
      if (responseCode == 200) {
        { using BufferedReader br = new BufferedReader(new InputStreamReader(connection.getInputStream(), StandardCharsets.UTF_8));
          StringBuilder response = new StringBuilder();
          string line;
          while ((line = br.readLine()) != null) {
            response.append(line.trim());
          }
          return extractRelevantResponse(response.toString());
        }
      }
      throw new Exception("Gemini error: " + responseCode);
    }
  }
  private static string extractRelevantResponse(string jsonResponse) {
    try {
      JsonParser parser = new JsonParser();
      JsonObject jsonObject = parser.parse(jsonResponse).getAsJsonObject();
      JsonArray candidates = jsonObject.getAsJsonArray("candidates");
      if (candidates != null && candidates.size() > 0) {
        JsonObject firstCandidate = candidates.get(0).getAsJsonObject();
        JsonObject content = firstCandidate.getAsJsonObject("content");
        JsonArray parts = content.getAsJsonArray("parts");
        if (parts != null && parts.size() > 0) {
          string text = parts.get(0).getAsJsonObject().get("text").getAsString();
          string cleanedJson2 = text.replaceAll("```json", "").replaceAll("```", "").trim();
          string cleanedJson = cleanedJson2.replaceAll("dictionnaire = ", "").trim();
          cleanedJson = cleanedJson.replaceAll("'(\\w+)':", "\"$1\":");
          cleanedJson = cleanedJson.replaceAll(": '(.*?)'", ": \"$1\"");
          return cleanedJson;
        }
      }
    } catch (Exception e) {
      Console.Error.WriteLine("Error parsing response JSON: " + e.getMessage());
    }
    return null;
  }
    }
}
