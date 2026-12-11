# APJ-CSharp

Traduction C# (.NET 8) du framework APJ : `apj-core-sources` et `apj-core2-sources`.

La logique Java est conservée à l'identique : mêmes classes, mêmes méthodes, mêmes noms (`getX` / `setX`, minuscules), mêmes algorithmes. On compte **un fichier `.cs` par fichier `.java`**, rangé dans le même dossier ; le *package* Java devient le *namespace* C#.

| Dossier | Contenu |
|---|---|
| `apj-core/` | traduction de `apj-core-sources` (affichage, bean, chatbot, constante, historique, utilitaire) |
| `apj-core2/` | traduction de `apj-core2-sources` (reporting, web, importUtils, menu, notification, qrcode, ...) |
| `apj-core/META-INF/WebFragment.cs` | traduction de `META-INF/web-fragment.xml` |
| `external/user/` | `UserEJB` / `UserEJBBean`, absents des sources mais utilisés par le framework (voir plus bas) |
| `JavaCompat/` | couche de compatibilité : API Java utilisées par le code, implémentées en .NET |

Compilation : `dotnet build` (projet `APJ.csproj`, bibliothèque `APJ.dll`). Elle aboutit avec 0 erreur.

## Couche de compatibilité `JavaCompat`

Le code traduit appelle les mêmes API que le Java. Elles sont fournies sous forme de méthodes d'extension ou de classes portant les noms Java :

- **Chaînes et nombres** : `equalsIgnoreCase`, `split` (avec la sémantique regex Java), `JString.valueOf`, qui produit les formats Java (`true`, `1.0`, `null`), `Integer`, `Double`, `NumberFormat`, `String.format`.
- **Collections** : `size`, `get`, `put`, `add`, `contains`, `Iterator`, `Collections`, `Arrays` (les `List` / `Map` Java deviennent `List<T>` / `Dictionary<K,V>`).
- **Dates** : `java.util.Date` / `java.sql.Date` (`Date`, `JDate`), `Calendar`, `SimpleDateFormat`, `Timestamp`, `LocalDate`, `LocalDateTime`.
- **JDBC** : `Connection`, `PreparedStatement`, `ResultSet`, `DriverManager`, sur Npgsql (PostgreSQL) et Oracle.ManagedDataAccess. Les URL `jdbc:postgresql://...` et `jdbc:oracle:thin:@...` sont converties en chaînes de connexion .NET.
- **Servlets** : `HttpServlet`, `HttpServletRequest` / `Response`, `HttpSession`, `Filter`, `RequestDispatcher`, `Part`, adaptés à ASP.NET Core.
- **E/S** : `File`, `FileInputStream`, `BufferedReader`, `PrintWriter`, `Files`, `Paths`, `Properties`, `ResourceBundle`.
- **Bibliothèques tierces** :

  | Bibliothèque Java | Équivalent .NET |
  |---|---|
  | Gson, org.json | implémentation interne (`JGson`, `JOrgJson`) |
  | Apache POI | NPOI |
  | ZXing | ZXing.Net |
  | jsoup | HtmlAgilityPack |
  | iText | iTextSharp.LGPLv2.Core |
  | JavaMail | client SMTP interne `JMail` (SSL implicite sur le port 465, STARTTLS sinon) |

Les méthodes Java sont toutes `virtual` en C#, comme en Java. Une redéfinition dans une sous-classe est marquée `override`, ce qui conserve le polymorphisme d'origine. Le projet traite en erreur tout masquage involontaire (CS0114 / CS0108).

## Configuration de l'application hôte

### 1. `apj.properties`

`PropertiesLoader` et `CynthiaConf` lisent `apj.properties` via `getResourceAsStream`. Le fichier est cherché, dans l'ordre :

1. dans le répertoire de l'application (`AppContext.BaseDirectory`) ;
2. dans le répertoire courant ;
3. dans les ressources incorporées des assemblies chargées.

Le plus simple est de le copier dans la sortie du projet :

```xml
<None Include="apj.properties" CopyToOutputDirectory="PreserveNewest" />
```

Les clés lues sont les mêmes qu'en Java : `apj.datasource`, `apj.connection.driver`, `apj.connection.url`, `apj.connection.user`, `apj.connection.password`, `apj.upload.path`, `apj.debug`, `carte.impl`, `cdnUri`, `cdnReadUri`, `cdnDeleteUri`, `cdnPDF`, `cdnQrCode`, ...

### 2. Connexion à la base (`UtilDB.GetConn`)

Comme en Java, deux cas se présentent :

- **`apj.datasource` est vide** : connexion directe avec `apj.connection.url`, `user` et `password` (pilote Oracle par défaut, ou celui de `apj.connection.driver`).
- **`apj.datasource` est renseigné** : recherche JNDI de `java:/<datasource>`. JNDI n'existe pas en .NET : l'application enregistre la `DataSource` au démarrage. Le constructeur `UtilDB(user, password)` cherche quant à lui `java:VVFinances`.

```csharp
InitialContext.bindStatic("java:/MaBase",
    new JdbcDataSource("jdbc:postgresql://localhost:5432/cinema", "postgres", "secret"));
```

Les préfixes `java:`, `java:/` et `java:comp/env/` sont ignorés lors de la recherche.

### 3. Propriétés système de la JVM (`-D...`)

Certaines constantes viennent de propriétés JVM : par exemple `ConstanteCR.BASE_DIR` vient de `jboss.server.base.dir`. Elles se définissent avant le premier usage :

```csharp
JSystem.setProperty("jboss.server.base.dir", @"D:\serveur");
```

À défaut, une variable d'environnement du même nom est utilisée.

### 4. Servlets et filtres (`web-fragment.xml`)

Dans le `Program.cs` de l'application ASP.NET Core :

```csharp
var app = builder.Build();
app.UseApjServlets();            // web-fragment.xml + annotations [WebServlet]/[WebFilter]
app.MapServlet<MonServlet>("/monUrl");   // servlets propres à l'application
app.Run();
```

- `UseApjServlets` enregistre `EncodingFilter` sur `/*`, puis les 12 servlets du XML avec les mêmes URL : `/Deroulante`, `/download`, `/ImportUtilServlet`, `/autocomplete`, `/upload_excel`, `/kanban/update`, `/kanban/duplique`, `/kanban/remove`, `/ai-evaluation`, `/calendrier-data`, `/calendrier`, `/DeletePj`.
- Elle ajoute ensuite les classes annotées `[WebServlet]` qui ne sont pas couvertes par le XML : `/pdfInline` (`ServletInline`) et `/Notification` (`NotificationServlet`).
- Une URL déjà associée n'est pas remplacée. Ainsi, `/ImportUtilServlet` reste servi par `web.importController.ImportUtilServlet`, comme le déclare le XML, et non par la copie `importController.ImportUtilServlet`.

## Écarts inévitables avec Java (connus)

| Sujet | Java | C# |
|---|---|---|
| Concaténation d'une chaîne `null` | `"a" + null` → `"anull"` | `"a" + null` → `"a"`. Les endroits passant par `JString.valueOf` gardent `"null"`. |
| Ordre d'itération de `HashMap` | ordre de hachage Java | ordre d'insertion de `Dictionary` |
| **JasperReports** | moteur Jasper | pas d'équivalent .NET. `JasperFillManager` / les exporteurs passent par `IJasperEngine` ; par défaut ils lèvent `NotSupportedException`, choix « le plus sûr » : aucun rendu faux en silence. Enregistrer un moteur avec `JasperEngine.setEngine(...)`. |
| `PdfRendererBuilder` (openhtmltopdf) | moteur HTML/CSS complet | rendu par iTextSharp `HtmlWorker` (CSS avancé non pris en charge) |
| `SystemTray` / `TrayIcon` | AWT | serveur *headless* : `getSystemTray()` lève `UnsupportedOperationException` |
| `ExportJarClassesToJson` | parcourt les `.class` de `teamTask-ejb.jar` | parcourt les types de l'assembly du projet (`ExportJarClassesToJson.assemblyProjet`, par défaut l'assembly d'entrée). JSON écrit avec Gson au lieu de Jackson. |
| `HttpURLConnection` | `java.net` | `HttpClient` |

**Note sur `ExportJarClassesToJson.mapAttributes`.** La boucle Java ne progresse pas quand la classe mère est absente, par exemple pour une interface (`getSuperclass()` vaut `null`, l'exception est capturée et la boucle recommence). Ce comportement est conservé tel quel, comme demandé : aucune logique n'est modifiée.

## `UserEJB` / `UserEJBBean` (reconstruits)

`user.UserEJB` et `user.UserEJBBean` sont utilisés par le framework (`XlsImport`, `historique`, `affichage`, ...). Ils n'appartiennent cependant pas aux sources fournies : ils viennent de l'EJB de l'application.

- Ils sont reconstruits dans `external/user/` d'après les appels du framework.
- Les méthodes de données (`getData*`, `getDataPage*`, `getDataPageGroupe*`) délèguent à `bean.CGenUtil`.
- Toutes les méthodes sont `virtual` : l'application peut dériver `UserEJBBean` pour y remettre ses règles métier.

## Artefacts du décompilateur corrigés

Les sources sont issues de JD-GUI. Quelques erreurs de décompilation ont été rétablies selon le sens évident du bytecode :

- **`reporting.ReportingCdn`** : les étiquettes des `switch` sur les enums (`$SwitchMap`) pointaient sur le mauvais enum. Sont rétablis :
  - `getExtension` : `PDF` → `.pdf`, `XLSX` → `.xlsx`, `XLS` → `.xls` ;
  - `cheminFonct` : cas `Fonctionnalite.*` ;
  - `exportFile` : `XLSX` retombe sur `PDF`.
- **`reporting.ReportingUtils.exportReport`** : la variable d'exporteur était éclatée en une variable par type d'exporteur. Elle est réunifiée : chaque cas affecte `jRExporter`, puis `setExporterInput` / `setExporterOutput` / `exportReport` sont appelés une seule fois.
- **Conflits d'imports** `java.sql.Date` / `java.util.Date` : résolus fichier par fichier.
- **`switch` sans `break`** (retombée Java) : traduits en `goto case` vers le cas suivant, par exemple dans `UtilitaireImpression.imprimerFichier`, pour garder exactement la même exécution.
- **Accents mal encodés (corrigés)** : le jar d'origine contenait des textes UTF-8 relus en Windows-1252 au moment de la compilation (`Ã©` au lieu de `é`, `Ã ` au lieu de `à`, etc.), visibles à l'écran en Java.
  - Les 418 occurrences ont été rétablies.
  - Les caractères déjà perdus (`ï¿½`) ont été remplacés d'après le contexte : « Impossible à annuler », « Bloquée », « Objet déjà attribué », « Imagery © Mapbox »...
  - Les remplacements qui reposent sur ces caractères (`Mail` : `é` → `&eacute;`, `UtilitaireExcelMa.caractereSpeciaux` : `°`, `¨`) visent désormais les vrais caractères.
