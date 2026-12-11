using System;
using JavaCompat;

namespace affichage
{
    [WebServlet(name = "ServletInline", urlPatterns = new[] { "/pdfInline" })]
    public class ServletInline : HttpServlet
    {
        protected override void doPost(HttpServletRequest arg0, HttpServletResponse arg1)
        {
            ServletOutputStream servletOutputStream = arg1.getOutputStream();
            try
            {
                string id = arg0.getParameter("id");
                string str1 = arg0.getParameter("classe");
            }
            catch (Exception e)
            {
                e.printStackTrace();
            }
            finally
            {
                servletOutputStream.close();
            }
        }

        protected override void doGet(HttpServletRequest arg0, HttpServletResponse arg1) { }
    }
}
