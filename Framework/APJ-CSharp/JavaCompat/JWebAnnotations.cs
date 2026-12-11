using System;

namespace JavaCompat
{
    /// <summary>@WebServlet(name=..., urlPatterns={...}) : lu par ServletRegistry.MapAnnotatedServlets.</summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class WebServletAttribute : Attribute
    {
        public string name { get; set; }
        public string[] urlPatterns { get; set; }
        public string[] value { get; set; }
        public WebServletAttribute() { }
        public WebServletAttribute(params string[] value) { this.value = value; }
    }

    /// <summary>@MultipartConfig</summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class MultipartConfigAttribute : Attribute
    {
        public string location { get; set; }
        public long maxFileSize { get; set; } = -1L;
        public long maxRequestSize { get; set; } = -1L;
        public int fileSizeThreshold { get; set; }
    }

    /// <summary>@WebFilter</summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class WebFilterAttribute : Attribute
    {
        public string filterName { get; set; }
        public string[] urlPatterns { get; set; }
        public string[] value { get; set; }
        public WebFilterAttribute() { }
        public WebFilterAttribute(params string[] value) { this.value = value; }
    }
}
