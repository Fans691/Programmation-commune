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
    public class PromptLoader
    {
  private static Dictionary<string, string> cache = new Dictionary<string, string>();
  public static string load(string name) {
    if (cache.containsKey(name)) {
      return cache.get(name);
    }
    try {
      string content, resourcePath = "/src/resources/prompts/" + name + ".txt";
      Stream @in = typeof(PromptLoader).getResourceAsStream(resourcePath);
      if (@in == null) {
        throw new RuntimeException("Prompt file not found in classpath: " + resourcePath);
      }
      { using BufferedReader reader = new BufferedReader(new InputStreamReader(@in));
        content = reader.lines().joining("\n");
      }
      cache.put(name, content);
      return content;
    } catch (IOException e) {
      throw new RuntimeException("Prompt file not found: " + name, e);
    }
  }
  public static string format(string name, Dictionary<string, string> @params) {
    string template = load(name);
    if (@params != null) {
      foreach (KeyValuePair<string, string> entry in @params.entrySet()) {
        template = template.replace("{" + (string)entry.getKey() + "}", entry.getValue());
      }
    }
    return template;
  }
    }
}
