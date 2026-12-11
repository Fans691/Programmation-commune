using System;
using Microsoft.AspNetCore.Builder;
using JavaCompat;

namespace APJ
{
    /// <summary>
    /// Traduction de META-INF/web-fragment.xml (name = "apjconfig") du jar apj-core.
    /// Usage dans le Program.cs de l'application :
    /// <code>
    /// var app = builder.Build();
    /// app.UseApjServlets();
    /// app.Run();
    /// </code>
    /// Les servlets et filtres declares dans web-fragment.xml sont enregistres en premier (meme ordre que le XML),
    /// puis les classes annotees [WebServlet] / [WebFilter] non couvertes par le XML (scan des annotations du conteneur).
    /// </summary>
    public static class WebFragment
    {
        public const string NAME = "apjconfig";

        public static WebApplication UseApjServlets(this WebApplication app)
        {
            // <filter> EncodingFilter -> <filter-mapping> /*
            app.UseServletFilter(new web.servlet.EncodingFilter());

            // <servlet> + <servlet-mapping>
            app.MapServlet<web.servlet.Deroulante>("/Deroulante");
            app.MapServlet<web.servlet.ServletDownload>("/download");
            app.MapServlet<web.importController.ImportUtilServlet>("/ImportUtilServlet");
            app.MapServlet<web.servlet.AutoComplete>("/autocomplete");
            app.MapServlet<web.upload.UploadFile>("/upload_excel");
            app.MapServlet<web.servlet.KanbanUpdateServlet>("/kanban/update");
            app.MapServlet<web.servlet.KanbanDupliqueCardServlet>("/kanban/duplique");
            app.MapServlet<web.servlet.KanbanRemoveServlet>("/kanban/remove");
            app.MapServlet<web.servlet.AiEvaluationServlet>("/ai-evaluation");
            app.MapServlet<web.servlet.CalendrierDataServlet>("/calendrier-data");
            app.MapServlet<web.servlet.CalendrierServlet>("/calendrier");
            app.MapServlet<web.servlet.DeletePj>("/DeletePj");

            // annotations @WebServlet / @WebFilter du framework (ex. /pdfInline, /Notification)
            app.UseAnnotatedFilters(typeof(WebFragment).Assembly);
            app.MapAnnotatedServlets(typeof(WebFragment).Assembly);
            return app;
        }
    }
}
