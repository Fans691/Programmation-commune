using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;


namespace reporting.utilitaire
{
    /// <summary>
    /// Traduction de ExportJarClassesToJson.
    /// Java : parcourt les entrees ".class" du jar "teamTask-ejb.jar" (localise via le CodeSource de cette classe)
    /// et charge chaque classe par Class.forName.
    /// C# : l'equivalent du jar est l'assembly du projet (par defaut l'assembly d'entree de l'application,
    /// modifiable via <see cref="assemblyProjet"/>) ; ses types sont enumeres par reflexion.
    /// Le JSON est ecrit avec Gson (pretty printing) au lieu de Jackson (ObjectMapper).
    /// </summary>
    public class ExportJarClassesToJson
    {
        /// <summary>Equivalent de "teamTask-ejb.jar" : l'assembly dont on exporte les classes.</summary>
        public static Assembly assemblyProjet = Assembly.GetEntryAssembly() ?? typeof(ExportJarClassesToJson).Assembly;

        public string[] classNames;

        public virtual string[] getClassNames()
        {
            return this.classNames;
        }

        public virtual void setClassNames(string[] classNames)
        {
            this.classNames = classNames;
        }

        public virtual List<string> exportProjectEjbClasses()
        {
            List<string> classes = new List<string>();
            try
            {
                Assembly src = assemblyProjet;
                if (src == null)
                {
                    throw new RuntimeException("Impossible de localiser le code source pour obtenir le chemin du JAR.");
                }
                Type[] entries;
                try
                {
                    entries = src.GetTypes();
                }
                catch (ReflectionTypeLoadException rtle)
                {
                    // equivalent des classes non chargeables : on garde celles qui le sont
                    foreach (Exception le in rtle.LoaderExceptions)
                    {
                        if (le != null) Console.WriteLine("Impossible de charger : " + le.Message);
                    }
                    entries = rtle.Types.Where(t => t != null).ToArray();
                }
                List<Dictionary<string, object>> classesInfo = new List<Dictionary<string, object>>();
                foreach (Type entry in entries)
                {
                    string className = entry.FullName;
                    try
                    {
                        Dictionary<string, object> classInfo = new Dictionary<string, object>();
                        Type cls = entry;
                        classInfo.put("className", cls.FullName);
                        classInfo.put("package", (cls.Namespace != null) ? cls.Namespace : "");
                        classes.add((string)classInfo.get("className"));
                        mapAttributes(classInfo, cls);
                        classesInfo.add(classInfo);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Impossible de charger : " + className + " --> " + ex.Message);
                    }
                }
                Gson mapper = new GsonBuilder().setPrettyPrinting().create();
                string dir = ConstanteCR.BASE_DIR + "/" + "TeamTask.war" + "/Json/";
                UtilitaireCR.createDirectory(dir);
                dir = dir + "all_classes.json";
                File.WriteAllText(dir, mapper.toJson(classesInfo), new UTF8Encoding(false));
            }
            catch (Exception e)
            {
                e.printStackTrace();
            }
            return classes;
        }

        /// <summary>
        /// Champs declares de la classe puis de ses classes meres tant qu'elles appartiennent a l'assembly du projet
        /// (Java : tant que la classe mere vient de "teamTask-ejb.jar").
        /// Meme logique que le Java : si la classe mere n'a pas d'emplacement, ou si elle est absente (interface),
        /// la boucle ne progresse pas (comportement d'origine conserve).
        /// </summary>
        public virtual void mapAttributes(Dictionary<string, object> classInfo, Type cls)
        {
            List<string> attributes = new List<string>();
            Type currentClass = cls;
            while (currentClass != null && currentClass != typeof(object))
            {
                foreach (FieldInfo field in currentClass.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
                {
                    if (!attributes.contains(field.Name))
                    {
                        attributes.add(field.Name);
                    }
                }
                try
                {
                    Assembly parentSrc = currentClass.BaseType.Assembly;
                    if (parentSrc != null)
                    {
                        string url = parentSrc.Location;
                        if (url == null || url.Length == 0)
                        {
                            break;
                        }
                        string location = url.Replace('\\', '/');
                        string[] licationSplitted = location.split("/");
                        string jarName = licationSplitted[licationSplitted.Length - 1];
                        string nomProjet = Path.GetFileName(assemblyProjet.Location);
                        if (!jarName.equals(nomProjet))
                        {
                            break;
                        }
                        currentClass = currentClass.BaseType;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Erreur: " + e.Message);
                }
            }
            classInfo.put("attributes", attributes);
        }

        public virtual string castJsonToString()
        {
            string dir = ConstanteCR.BASE_DIR + "/" + "TeamTask.war" + "/Json/";
            dir = dir + "all_classes.json";
            string jsonPath = dir;
            string jsonContent = JString.newString(Files.readAllBytes(Paths.get(jsonPath, new string[0])), StandardCharsets.UTF_8);
            JSONArray jsonArray = new JSONArray(jsonContent);
            List<string> classNames = new List<string>();
            StringBuilder jsMap = new StringBuilder();
            jsMap.append("classesMap = {\n");
            for (int i = 0; i < jsonArray.length(); i++)
            {
                JSONObject obj = jsonArray.getJSONObject(i);
                string str = obj.getString("className");
                JSONArray attrs = obj.getJSONArray("attributes");
                classNames.add(str);
                jsMap.append("\"").append(str).append("\": [");
                for (int j = 0; j < attrs.length(); j++)
                {
                    jsMap.append("\"").append(attrs.getString(j).replace("\"", "\\\"")).append("\"");
                    if (j < attrs.length() - 1) jsMap.append(", ");
                }
                jsMap.append("]");
                if (i < jsonArray.length() - 1) jsMap.append(",\n");
            }
            jsMap.append("\n};");
            string[] className = classNames.ToArray();
            setClassNames(className);
            return jsMap.toString();
        }
    }
}
