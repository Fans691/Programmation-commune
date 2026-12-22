using System;
using System.IO;
using APJ;
using JavaCompat;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.Hosting;

// Gestion de commune sur le framework APJ-CSharp.
// Moteur d'affichage : pages ecrites en TypeScript (dossier CommuneWeb, compilees dans wwwroot/app), servies sous /app/.
// Back-end : servlets JSON du projet (Web/Api, /api/...) qui appellent le framework et les classes metier (Metier/).
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// racine web (ServletContext.getRealPath) et repertoire serveur (System.getProperty("jboss.server.base.dir"))
ServletContext.WebRoot = app.Environment.WebRootPath ?? app.Environment.ContentRootPath;
if (JSystem.getProperty("jboss.server.base.dir") == null)
{
    string serveur = Path.Combine(app.Environment.ContentRootPath, "serveur");
    Directory.CreateDirectory(serveur);
    JSystem.setProperty("jboss.server.base.dir", serveur.Replace('\\', '/'));
}

// anciennes adresses JSP -> pages du moteur d'affichage : /index.jsp, /pages/module.jsp?but=commune/commune-liste.jsp&id=... -> /app/commune/commune-liste?id=...
app.Use(async (ctx, next) =>
{
    string chemin = ctx.Request.Path.Value ?? "";
    if (chemin == "/" || chemin == "/app" || chemin.Equals("/index.jsp", StringComparison.OrdinalIgnoreCase)
        || chemin.Equals("/pages/testLogin.jsp", StringComparison.OrdinalIgnoreCase)
        || chemin.Equals("/pages/deconnexion.jsp", StringComparison.OrdinalIgnoreCase))
    {
        ctx.Response.Redirect("/app/");
        return;
    }
    if (chemin.Equals("/pages/module.jsp", StringComparison.OrdinalIgnoreCase))
    {
        string but = ctx.Request.Query["but"].ToString();
        if (but.EndsWith(".jsp", StringComparison.OrdinalIgnoreCase)) but = but.Substring(0, but.Length - 4);
        var reste = new QueryBuilder();
        foreach (var p in ctx.Request.Query)
        {
            if (p.Key == "but" || p.Key == "currentMenu") continue;
            foreach (string v in p.Value) reste.Add(p.Key, v);
        }
        ctx.Response.Redirect("/app/" + but.TrimStart('/') + reste);
        return;
    }
    await next();
});

// fichiers du gabarit (CSS, images...) et du moteur d'affichage ; index.html de l'application jamais en cache
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = f =>
    {
        if (f.Context.Request.Path.StartsWithSegments("/app")) f.Context.Response.Headers["Cache-Control"] = "no-cache";
    }
});

// routage apres les fichiers statiques : /app/main.js est servi tel quel, pas par la route de repli de l'application
app.UseRouting();

// servlets et filtres du framework APJ (web-fragment.xml : EncodingFilter, /download, /autocomplete, ...)
app.UseApjServlets();

// servlets JSON du projet (Web/Api : /api/...) lues par le moteur d'affichage TypeScript
app.MapAnnotatedServlets(typeof(Program).Assembly);

// pages de l'application (/app/commune/commune-liste...) : toujours index.html, le moteur TypeScript affiche la page de l'adresse
app.MapFallbackToFile("/app/{**chemin}", "app/index.html", new StaticFileOptions
{
    OnPrepareResponse = f => f.Context.Response.Headers["Cache-Control"] = "no-cache"
});

app.Run();

