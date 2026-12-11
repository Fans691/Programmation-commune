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
    public class UtilChatbot
    {
  public static FieldInfo getDeclaredFieldIgnoreCase(Type clazz, string fieldName) {
    while (clazz != null) {
      foreach (FieldInfo field in clazz.getDeclaredFields()) {
        if (field.getName().equalsIgnoreCase(fieldName)) {
          field.setAccessible(true);
          return field;
        }
      }
      clazz = clazz.getSuperclass();
    }
    return null;
  }
  public static int estimateTokens(string text) {
    if (text == null) return 0;
    return (int)Math.Ceiling(text.length() / 4.0D);
  }
  public static string escapeQuotes(string input) {
    if (input == null) return null;
    return input.replace("\"", "\\\"");
  }
    }
}
