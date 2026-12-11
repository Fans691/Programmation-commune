using System.IO;
using APJ;
using JavaCompat;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Application web du projet-standard (module cinema) sur le framework APJ-CSharp.
// Les pages JSP du projet Java sont des vues Razor aux memes chemins :
//   /index.jsp (connexion), /pages/testLogin.jsp, /pages/module.jsp?but=<page>.jsp, /pages/deconnexion.jsp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages()
    .AddRazorPagesOptions(o =>
    {
        // les formulaires des pages (generes par le framework) n'ont pas de jeton anti-falsification, comme en JSP
        o.Conventions.ConfigureFilter(new IgnoreAntiforgeryTokenAttribute());
        o.Conventions.AddPageRoute("/index", "");
    });

var app = builder.Build();

// racine web (ServletContext.getRealPath) et repertoire serveur (System.getProperty("jboss.server.base.dir"))
ServletContext.WebRoot = app.Environment.WebRootPath ?? app.Environment.ContentRootPath;
if (JSystem.getProperty("jboss.server.base.dir") == null)
{
    string serveur = Path.Combine(app.Environment.ContentRootPath, "serveur");
    Directory.CreateDirectory(serveur);
    JSystem.setProperty("jboss.server.base.dir", serveur.Replace('\\', '/'));
}

app.UseStaticFiles();

// servlets et filtres du framework APJ (web-fragment.xml : EncodingFilter, /download, /autocomplete, ...)
app.UseApjServlets();

app.MapRazorPages();
app.Run();
