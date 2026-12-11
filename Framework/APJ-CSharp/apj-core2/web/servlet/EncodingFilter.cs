using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace web.servlet
{
    [WebFilter("/*")]
    public class EncodingFilter : Filter
    {
  public virtual void init(FilterConfig filterConfig) {}
  public virtual void doFilter(HttpServletRequest request, HttpServletResponse response, FilterChain chain) {
    request.setCharacterEncoding("UTF-8");
    response.setCharacterEncoding("UTF-8");
    chain.doFilter(request, response);
  }
  public virtual void destroy() {}
    }
}
