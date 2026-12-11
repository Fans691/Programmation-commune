using System;
using JavaCompat;

namespace affichage
{
    public class Servlet1 : HttpServlet
    {
        private const string CONTENT_TYPE = "text/html";

        protected override void doGet(HttpServletRequest request, HttpServletResponse response)
        {
            response.setContentType("text/html");
            PrintWriter @out = response.getWriter();
            @out.println("<html>");
            @out.println("<head><title>Servlet1</title></head>");
            @out.println("<body>");
            @out.println("<p>The servlet has received a GET. This is the reply.</p>");
            @out.println("</body></html>");
        }

        public override void init() { }

        public override void destroy() { }

        protected internal virtual void processRequest(HttpServletRequest request, HttpServletResponse response)
        {
            response.setContentType("text/html;charset=UTF-8");
            PrintWriter @out = response.getWriter();
            @out.println("oidzhodhazoihd " + request.getParameter("num1"));
        }
    }
}
