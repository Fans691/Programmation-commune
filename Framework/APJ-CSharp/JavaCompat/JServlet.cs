using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace JavaCompat
{
    /// <summary>java.io.PrintWriter (ecriture texte avec print/println a la Java).</summary>
    public class PrintWriter : IDisposable
    {
        protected TextWriter @out;
        private readonly bool autoFlush;

        public PrintWriter(TextWriter w) : this(w, false) { }
        public PrintWriter(TextWriter w, bool autoFlush) { @out = w; this.autoFlush = autoFlush; }
        public PrintWriter(Stream s) : this(new StreamWriter(s, new UTF8Encoding(false)), false) { }
        public PrintWriter(Stream s, bool autoFlush) : this(new StreamWriter(s, new UTF8Encoding(false)), autoFlush) { }
        public PrintWriter(string fileName) : this(new StreamWriter(fileName, false, new UTF8Encoding(false)), false) { }
        public PrintWriter(string fileName, string charset) : this(new StreamWriter(fileName, false, JCharset.forName(charset)), false) { }
        public PrintWriter(JFile f) : this(f.getPath()) { }
        public PrintWriter(JFile f, string charset) : this(f.getPath(), charset) { }
        public PrintWriter(Writer w) : this(w.Interne(), false) { }
        public PrintWriter(Writer w, bool autoFlush) : this(w.Interne(), autoFlush) { }

        public TextWriter Writer => @out;

        public virtual void print(object o) { @out.Write(JString.valueOf(o)); }
        public virtual void print(string s) { @out.Write(s ?? "null"); }
        public virtual void print(char c) { @out.Write(c); }
        public virtual void print(int i) { @out.Write(JString.valueOf(i)); }
        public virtual void print(long l) { @out.Write(JString.valueOf(l)); }
        public virtual void print(double d) { @out.Write(JString.valueOf(d)); }
        public virtual void print(bool b) { @out.Write(JString.valueOf(b)); }
        public virtual void print(char[] c) { @out.Write(c); }
        public virtual void println() { @out.Write("\n"); if (autoFlush) flush(); }
        public virtual void println(object o) { print(o); println(); }
        public virtual void println(string s) { print(s); println(); }
        public virtual void println(int i) { print(i); println(); }
        public virtual void println(double d) { print(d); println(); }
        public virtual void println(bool b) { print(b); println(); }
        public virtual void write(string s) { @out.Write(s); }
        public virtual void write(int c) { @out.Write((char)c); }
        public virtual void write(char[] buf) { @out.Write(buf); }
        public virtual void write(char[] buf, int off, int len) { @out.Write(buf, off, len); }
        public virtual void write(string s, int off, int len) { @out.Write(s.Substring(off, len)); }
        public virtual PrintWriter append(string s) { @out.Write(s ?? "null"); return this; }
        public virtual PrintWriter append(char c) { @out.Write(c); return this; }
        public virtual PrintWriter printf(string fmt, params object[] args) { @out.Write(JFormatter.format(fmt, args)); return this; }
        public virtual PrintWriter format(string fmt, params object[] args) { return printf(fmt, args); }
        public virtual void flush() { @out.Flush(); }
        public virtual void close() { @out.Flush(); @out.Dispose(); }
        public bool checkError() { return false; }
        public void Dispose() { close(); }
    }

    /// <summary>javax.servlet.ServletOutputStream</summary>
    public class ServletOutputStream : Stream
    {
        private readonly Stream inner;
        public ServletOutputStream(Stream inner) { this.inner = inner; }
        public void write(byte[] b) { inner.Write(b, 0, b.Length); }
        public void write(byte[] b, int off, int len) { inner.Write(b, off, len); }
        public void write(int b) { inner.WriteByte((byte)b); }
        public void print(string s) { var b = Encoding.UTF8.GetBytes(s ?? "null"); inner.Write(b, 0, b.Length); }
        public void println(string s) { print((s ?? "null") + "\n"); }
        public void println() { print("\n"); }
        public void flush() { inner.Flush(); }
        public void close() { inner.Flush(); }
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { inner.Flush(); }
        public override int Read(byte[] buffer, int offset, int count) { throw new NotSupportedException(); }
        public override long Seek(long offset, SeekOrigin origin) { throw new NotSupportedException(); }
        public override void SetLength(long value) { throw new NotSupportedException(); }
        public override void Write(byte[] buffer, int offset, int count) { inner.Write(buffer, offset, count); }
    }

    /// <summary>javax.servlet.http.Cookie</summary>
    public class Cookie
    {
        private readonly string name;
        private string value;
        private int maxAge = -1;
        private string path;
        public Cookie(string name, string value) { this.name = name; this.value = value; }
        public string getName() { return name; }
        public string getValue() { return value; }
        public void setValue(string v) { value = v; }
        public void setMaxAge(int s) { maxAge = s; }
        public int getMaxAge() { return maxAge; }
        public void setPath(string p) { path = p; }
        public string getPath() { return path; }
    }

    /// <summary>javax.servlet.ServletContext</summary>
    public class ServletContext
    {
        private static readonly ConcurrentDictionary<string, object> attributes = new ConcurrentDictionary<string, object>();
        public static string WebRoot = Directory.GetCurrentDirectory();
        public static string ContextPath = "";

        public string getRealPath(string path)
        {
            string p = (path ?? "").TrimStart('/', '\\');
            return Path.Combine(WebRoot, p.Replace('/', Path.DirectorySeparatorChar));
        }
        public string getContextPath() { return ContextPath; }
        public object getAttribute(string name) { attributes.TryGetValue(name, out object o); return o; }
        public void setAttribute(string name, object o) { attributes[name] = o; }
        public void removeAttribute(string name) { attributes.TryRemove(name, out _); }
        public string getInitParameter(string name) { return null; }
        public Stream getResourceAsStream(string path) { var p = getRealPath(path); return File.Exists(p) ? File.OpenRead(p) : null; }
        public string getMimeType(string file)
        {
            string ext = Path.GetExtension(file ?? "").ToLowerInvariant();
            switch (ext)
            {
                case ".pdf": return "application/pdf";
                case ".xls": return "application/vnd.ms-excel";
                case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".doc": return "application/msword";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".png": return "image/png";
                case ".jpg": case ".jpeg": return "image/jpeg";
                case ".gif": return "image/gif";
                case ".txt": return "text/plain";
                case ".csv": return "text/csv";
                case ".html": case ".htm": return "text/html";
                case ".json": return "application/json";
                case ".zip": return "application/zip";
                default: return null;
            }
        }
        public void log(string msg) { Console.WriteLine(msg); }
    }

    /// <summary>
    /// javax.servlet.http.HttpSession : stockage d'objets en memoire (comme Tomcat),
    /// identifie par le cookie JSESSIONID.
    /// </summary>
    public class HttpSession
    {
        private static readonly ConcurrentDictionary<string, HttpSession> sessions = new ConcurrentDictionary<string, HttpSession>();
        private readonly ConcurrentDictionary<string, object> attributes = new ConcurrentDictionary<string, object>();
        private readonly string id;
        private readonly long creationTime;
        private long lastAccessed;
        private int maxInactiveInterval = 1800;
        private bool invalid;

        private HttpSession(string id)
        {
            this.id = id;
            creationTime = JSystem.currentTimeMillis();
            lastAccessed = creationTime;
        }

        internal static HttpSession Find(string id)
        {
            if (id == null) return null;
            if (sessions.TryGetValue(id, out HttpSession s))
            {
                long now = JSystem.currentTimeMillis();
                if (s.invalid || (s.maxInactiveInterval > 0 && now - s.lastAccessed > s.maxInactiveInterval * 1000L))
                {
                    sessions.TryRemove(id, out _);
                    return null;
                }
                s.lastAccessed = now;
                return s;
            }
            return null;
        }

        internal static HttpSession Create()
        {
            var s = new HttpSession(Guid.NewGuid().ToString("N").ToUpperInvariant());
            sessions[s.id] = s;
            return s;
        }

        public string getId() { return id; }
        public object getAttribute(string name) { if (name == null) return null; attributes.TryGetValue(name, out object o); return o; }
        /// <summary>HttpSession.getValue (deprecie en Java) : equivalent a getAttribute.</summary>
        public object getValue(string name) { return getAttribute(name); }
        public void setAttribute(string name, object value)
        {
            if (value == null) { removeAttribute(name); return; }
            attributes[name] = value;
        }
        public void removeAttribute(string name) { attributes.TryRemove(name, out _); }
        public ICollection<string> getAttributeNames() { return attributes.Keys.ToList(); }
        public void invalidate() { invalid = true; attributes.Clear(); sessions.TryRemove(id, out _); }
        public void setMaxInactiveInterval(int s) { maxInactiveInterval = s; }
        public int getMaxInactiveInterval() { return maxInactiveInterval; }
        public long getCreationTime() { return creationTime; }
        public long getLastAccessedTime() { return lastAccessed; }
        public bool isNew() { return creationTime == lastAccessed; }
        public ServletContext getServletContext() { return new ServletContext(); }
    }

    /// <summary>javax.servlet.http.Part (partie d'un formulaire multipart).</summary>
    public class Part
    {
        private readonly IFormFile file;
        private readonly string fieldName;
        private readonly string fieldValue;

        internal Part(IFormFile file) { this.file = file; fieldName = file.Name; }
        internal Part(string name, string value) { fieldName = name; fieldValue = value; }

        public string getName() { return fieldName; }
        public string getSubmittedFileName() { return file?.FileName; }
        public long getSize() { return file != null ? file.Length : Encoding.UTF8.GetByteCount(fieldValue ?? ""); }
        public string getContentType() { return file?.ContentType; }

        /// <summary>Stream entierement charge en memoire (available() Java = Length).</summary>
        public Stream getInputStream()
        {
            if (file == null) return new MemoryStream(Encoding.UTF8.GetBytes(fieldValue ?? ""));
            var ms = new MemoryStream();
            using (var s = file.OpenReadStream()) s.CopyTo(ms);
            ms.Position = 0;
            return ms;
        }

        public string getHeader(string name)
        {
            if (name == null) return null;
            if (name.Equals("content-disposition", StringComparison.OrdinalIgnoreCase))
            {
                if (file != null)
                {
                    if (file.Headers != null && file.Headers.TryGetValue("Content-Disposition", out var cd)) return cd.ToString();
                    return "form-data; name=\"" + fieldName + "\"; filename=\"" + file.FileName + "\"";
                }
                return "form-data; name=\"" + fieldName + "\"";
            }
            if (name.Equals("content-type", StringComparison.OrdinalIgnoreCase)) return file?.ContentType;
            if (file?.Headers != null && file.Headers.TryGetValue(name, out var v)) return v.ToString();
            return null;
        }

        public void write(string fileName)
        {
            using (var fs = File.Create(fileName))
            using (var s = getInputStream()) s.CopyTo(fs);
        }
        public void delete() { }
    }

    /// <summary>javax.servlet.RequestDispatcher (forward / include vers un autre servlet enregistre).</summary>
    public class RequestDispatcher
    {
        private readonly string path;
        internal RequestDispatcher(string path) { this.path = path; }
        public void forward(HttpServletRequest req, HttpServletResponse resp)
        {
            var servlet = ServletRegistry.Resolve(path);
            if (servlet == null) throw new ServletException("Ressource introuvable pour forward : " + path);
            servlet.Service(req, resp);
        }
        public void include(HttpServletRequest req, HttpServletResponse resp) { forward(req, resp); }
    }

    /// <summary>javax.servlet.http.HttpServletRequest sur HttpContext ASP.NET Core.</summary>
    public class HttpServletRequest
    {
        private readonly HttpContext ctx;
        private HttpSession session;
        private string characterEncoding = "UTF-8";
        private Dictionary<string, string[]> parameters;

        public HttpServletRequest(HttpContext ctx) { this.ctx = ctx; }
        public HttpContext HttpContext => ctx;

        private Dictionary<string, string[]> Params()
        {
            if (parameters != null) return parameters;
            var p = new Dictionary<string, string[]>(StringComparer.Ordinal);
            foreach (var kv in ctx.Request.Query) p[kv.Key] = kv.Value.ToArray();
            if (ctx.Request.HasFormContentType)
            {
                try
                {
                    var form = ctx.Request.ReadFormAsync().GetAwaiter().GetResult();
                    foreach (var kv in form)
                    {
                        if (p.TryGetValue(kv.Key, out string[] existing)) p[kv.Key] = existing.Concat(kv.Value.ToArray()).ToArray();
                        else p[kv.Key] = kv.Value.ToArray();
                    }
                }
                catch (Exception) { }
            }
            parameters = p;
            return p;
        }

        public string getParameter(string name)
        {
            if (name == null) return null;
            return Params().TryGetValue(name, out string[] v) && v.Length > 0 ? v[0] : null;
        }
        public string[] getParameterValues(string name)
        {
            if (name == null) return null;
            return Params().TryGetValue(name, out string[] v) ? v : null;
        }
        /// <summary>
        /// &lt;jsp:include&gt; avec &lt;jsp:param&gt; : les parametres ajoutes passent avant les valeurs existantes
        /// pendant l'inclusion, puis la requete retrouve ses parametres d'origine (Dispose).
        /// </summary>
        public IDisposable inclureParametres(params string[] nomsValeurs)
        {
            var avant = new Dictionary<string, string[]>(Params(), StringComparer.Ordinal);
            for (int i = 0; i + 1 < nomsValeurs.Length; i += 2)
            {
                string n = nomsValeurs[i], v = nomsValeurs[i + 1];
                if (n == null) continue;
                parameters[n] = avant.TryGetValue(n, out string[] ex) ? new[] { v }.Concat(ex).ToArray() : new[] { v };
            }
            return new Restauration(() => { parameters = avant; });
        }

        private sealed class Restauration : IDisposable
        {
            private readonly Action a;
            public Restauration(Action a) { this.a = a; }
            public void Dispose() { a(); }
        }

        public Dictionary<string, string[]> getParameterMap() { return new Dictionary<string, string[]>(Params()); }
        public ICollection<string> getParameterNames() { return Params().Keys.ToList(); }

        public HttpSession getSession() { return getSession(true); }
        public HttpSession getSession(bool create)
        {
            if (session != null) return session;
            ctx.Request.Cookies.TryGetValue("JSESSIONID", out string sid);
            session = HttpSession.Find(sid);
            if (session == null && create)
            {
                session = HttpSession.Create();
                if (!ctx.Response.HasStarted)
                    ctx.Response.Cookies.Append("JSESSIONID", session.getId(), new CookieOptions { HttpOnly = true, Path = string.IsNullOrEmpty(getContextPath()) ? "/" : getContextPath() });
            }
            return session;
        }

        public object getAttribute(string name) { return ctx.Items.TryGetValue(name, out object o) ? o : null; }
        public void setAttribute(string name, object o) { ctx.Items[name] = o; }
        public void removeAttribute(string name) { ctx.Items.Remove(name); }

        public string getContextPath() { return ctx.Request.PathBase.Value ?? ""; }
        public string getServletPath() { return ctx.Request.Path.Value ?? ""; }
        public string getPathInfo() { return null; }
        public string getRequestURI() { return (ctx.Request.PathBase.Value ?? "") + (ctx.Request.Path.Value ?? ""); }
        public StringBuilder getRequestURL()
        {
            return new StringBuilder(ctx.Request.Scheme + "://" + ctx.Request.Host + getRequestURI());
        }
        public string getQueryString()
        {
            var q = ctx.Request.QueryString.Value;
            return string.IsNullOrEmpty(q) ? null : q.TrimStart('?');
        }
        public string getMethod() { return ctx.Request.Method; }
        public string getHeader(string name) { return ctx.Request.Headers.TryGetValue(name, out var v) ? v.ToString() : null; }
        public ICollection<string> getHeaders(string name) { return ctx.Request.Headers.TryGetValue(name, out var v) ? v.ToArray() : new string[0]; }
        public ICollection<string> getHeaderNames() { return ctx.Request.Headers.Keys.ToList(); }
        public string getContentType() { return ctx.Request.ContentType; }
        public long getContentLengthLong() { return ctx.Request.ContentLength ?? -1; }
        public int getContentLength() { return (int)(ctx.Request.ContentLength ?? -1); }
        public Stream getInputStream() { return ctx.Request.Body; }
        public TextReader getReader() { return new StreamReader(ctx.Request.Body, JCharset.forName(characterEncoding ?? "UTF-8")); }
        public void setCharacterEncoding(string enc) { characterEncoding = enc; }
        public string getCharacterEncoding() { return characterEncoding; }
        public string getRemoteAddr() { return ctx.Connection.RemoteIpAddress?.ToString(); }
        public string getRemoteHost() { return getRemoteAddr(); }
        public string getServerName() { return ctx.Request.Host.Host; }
        public int getServerPort() { return ctx.Request.Host.Port ?? (ctx.Request.IsHttps ? 443 : 80); }
        public string getScheme() { return ctx.Request.Scheme; }
        public bool isSecure() { return ctx.Request.IsHttps; }
        public string getRemoteUser() { return ctx.User?.Identity?.Name; }
        public CultureInfo getLocale() { return Locale.Default; }
        public ServletContext getServletContext() { return new ServletContext(); }
        public RequestDispatcher getRequestDispatcher(string path) { return new RequestDispatcher(path); }

        public Cookie[] getCookies()
        {
            if (ctx.Request.Cookies.Count == 0) return null;
            return ctx.Request.Cookies.Select(c => new Cookie(c.Key, c.Value)).ToArray();
        }

        public ICollection<Part> getParts()
        {
            var list = new List<Part>();
            if (!ctx.Request.HasFormContentType) return list;
            var form = ctx.Request.ReadFormAsync().GetAwaiter().GetResult();
            foreach (var kv in form) foreach (var v in kv.Value) list.Add(new Part(kv.Key, v));
            foreach (var f in form.Files) list.Add(new Part(f));
            return list;
        }

        public Part getPart(string name)
        {
            if (!ctx.Request.HasFormContentType) return null;
            var form = ctx.Request.ReadFormAsync().GetAwaiter().GetResult();
            var f = form.Files.GetFile(name);
            if (f != null) return new Part(f);
            if (form.TryGetValue(name, out var v)) return new Part(name, v.ToString());
            return null;
        }
    }

    /// <summary>javax.servlet.http.HttpServletResponse sur HttpContext ASP.NET Core.</summary>
    public class HttpServletResponse
    {
        private readonly HttpContext ctx;
        private PrintWriter writer;
        private ServletOutputStream output;
        private string characterEncoding = "ISO-8859-1";
        private bool encodingSet;
        private string contentType;

        public const int SC_OK = 200, SC_CREATED = 201, SC_NO_CONTENT = 204, SC_MOVED_TEMPORARILY = 302, SC_BAD_REQUEST = 400,
            SC_UNAUTHORIZED = 401, SC_FORBIDDEN = 403, SC_NOT_FOUND = 404, SC_METHOD_NOT_ALLOWED = 405, SC_CONFLICT = 409,
            SC_INTERNAL_SERVER_ERROR = 500;

        public HttpServletResponse(HttpContext ctx)
        {
            this.ctx = ctx;
            var bodyControl = ctx.Features.Get<IHttpBodyControlFeature>();
            if (bodyControl != null) bodyControl.AllowSynchronousIO = true;
        }
        public HttpContext HttpContext => ctx;

        private void ApplyContentType()
        {
            if (contentType == null || ctx.Response.HasStarted) return;
            string ct = contentType;
            if (encodingSet && !ct.Contains("charset", StringComparison.OrdinalIgnoreCase) && (ct.StartsWith("text/") || ct.Contains("json") || ct.Contains("xml") || ct.Contains("javascript")))
                ct += ";charset=" + characterEncoding;
            ctx.Response.ContentType = ct;
        }

        public void setContentType(string type)
        {
            if (type == null) return;
            int i = type.IndexOf("charset=", StringComparison.OrdinalIgnoreCase);
            if (i >= 0) { characterEncoding = type.Substring(i + 8).Trim().Trim('"', ';'); encodingSet = true; }
            contentType = type;
            ApplyContentType();
        }
        public string getContentType() { return ctx.Response.ContentType; }
        public void setCharacterEncoding(string enc) { characterEncoding = enc; encodingSet = true; ApplyContentType(); }
        public string getCharacterEncoding() { return characterEncoding; }
        public void setContentLength(int len) { if (!ctx.Response.HasStarted) ctx.Response.ContentLength = len; }
        public void setContentLengthLong(long len) { if (!ctx.Response.HasStarted) ctx.Response.ContentLength = len; }
        public void setHeader(string name, string value) { if (!ctx.Response.HasStarted) ctx.Response.Headers[name] = value; }
        public void addHeader(string name, string value) { if (!ctx.Response.HasStarted) ctx.Response.Headers.Append(name, value); }
        public void setDateHeader(string name, long date) { setHeader(name, DateTimeOffset.FromUnixTimeMilliseconds(date).ToString("R")); }
        public void setIntHeader(string name, int v) { setHeader(name, v.ToString(CultureInfo.InvariantCulture)); }
        public bool containsHeader(string name) { return ctx.Response.Headers.ContainsKey(name); }
        public void setStatus(int sc) { if (!ctx.Response.HasStarted) ctx.Response.StatusCode = sc; }
        public int getStatus() { return ctx.Response.StatusCode; }
        public void sendError(int sc) { sendError(sc, null); }
        public void sendError(int sc, string msg)
        {
            if (ctx.Response.HasStarted) throw new IllegalStateException("Cannot call sendError() after the response has been committed");
            ctx.Response.StatusCode = sc;
            if (msg != null)
            {
                ctx.Response.ContentType = "text/html;charset=UTF-8";
                var b = Encoding.UTF8.GetBytes("<html><body><h1>HTTP " + sc + "</h1><p>" + System.Net.WebUtility.HtmlEncode(msg) + "</p></body></html>");
                ctx.Response.Body.Write(b, 0, b.Length);
            }
        }
        public void sendRedirect(string location)
        {
            if (ctx.Response.HasStarted) throw new IllegalStateException("Cannot call sendRedirect() after the response has been committed");
            writer?.flush();
            ctx.Response.Redirect(location);
        }
        public string encodeURL(string url) { return url; }
        public string encodeRedirectURL(string url) { return url; }
        public void addCookie(Cookie c)
        {
            var opt = new CookieOptions { Path = c.getPath() ?? "/" };
            if (c.getMaxAge() >= 0) opt.MaxAge = TimeSpan.FromSeconds(c.getMaxAge());
            ctx.Response.Cookies.Append(c.getName(), c.getValue() ?? "", opt);
        }
        public bool isCommitted() { return ctx.Response.HasStarted; }
        public void reset() { if (!ctx.Response.HasStarted) { ctx.Response.Headers.Clear(); ctx.Response.StatusCode = 200; } }
        public void resetBuffer() { }
        public void setBufferSize(int size) { }
        public void flushBuffer() { writer?.flush(); output?.flush(); }

        public PrintWriter getWriter()
        {
            if (writer == null)
            {
                ApplyContentType();
                var enc = encodingSet ? JCharset.forName(characterEncoding) : new UTF8Encoding(false);
                writer = new PrintWriter(new StreamWriter(new NonClosingStream(ctx.Response.Body), enc), false);
            }
            return writer;
        }

        public ServletOutputStream getOutputStream()
        {
            if (output == null)
            {
                ApplyContentType();
                output = new ServletOutputStream(ctx.Response.Body);
            }
            return output;
        }

        /// <summary>A appeler en fin de requete (fait par l'adaptateur de servlets).</summary>
        public void Complete()
        {
            try { writer?.flush(); } catch { }
            try { output?.flush(); } catch { }
        }

        private class NonClosingStream : Stream
        {
            private readonly Stream inner;
            public NonClosingStream(Stream inner) { this.inner = inner; }
            public override bool CanRead => false;
            public override bool CanSeek => false;
            public override bool CanWrite => true;
            public override long Length => throw new NotSupportedException();
            public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public override void Flush() { inner.Flush(); }
            public override int Read(byte[] buffer, int offset, int count) { throw new NotSupportedException(); }
            public override long Seek(long offset, SeekOrigin origin) { throw new NotSupportedException(); }
            public override void SetLength(long value) { throw new NotSupportedException(); }
            public override void Write(byte[] buffer, int offset, int count) { inner.Write(buffer, offset, count); }
            protected override void Dispose(bool disposing) { if (disposing) inner.Flush(); }
        }
    }

    /// <summary>javax.servlet.ServletConfig</summary>
    public class ServletConfig
    {
        public string getInitParameter(string name) { return null; }
        public ServletContext getServletContext() { return new ServletContext(); }
    }

    /// <summary>javax.servlet.http.HttpServlet</summary>
    public abstract class HttpServlet
    {
        private ServletConfig config = new ServletConfig();
        public virtual void init() { }
        public virtual void init(ServletConfig config) { this.config = config; init(); }
        public virtual void destroy() { }
        public ServletConfig getServletConfig() { return config; }
        public ServletContext getServletContext() { return new ServletContext(); }
        public virtual string getServletInfo() { return ""; }

        protected virtual void doGet(HttpServletRequest req, HttpServletResponse resp) { resp.sendError(405, "HTTP method GET is not supported by this URL"); }
        protected virtual void doPost(HttpServletRequest req, HttpServletResponse resp) { resp.sendError(405, "HTTP method POST is not supported by this URL"); }
        protected virtual void doPut(HttpServletRequest req, HttpServletResponse resp) { resp.sendError(405, "HTTP method PUT is not supported by this URL"); }
        protected virtual void doDelete(HttpServletRequest req, HttpServletResponse resp) { resp.sendError(405, "HTTP method DELETE is not supported by this URL"); }

        protected virtual void service(HttpServletRequest req, HttpServletResponse resp)
        {
            switch (req.getMethod().ToUpperInvariant())
            {
                case "GET": case "HEAD": doGet(req, resp); break;
                case "POST": doPost(req, resp); break;
                case "PUT": doPut(req, resp); break;
                case "DELETE": doDelete(req, resp); break;
                default: resp.sendError(501, "Method not implemented"); break;
            }
        }

        /// <summary>Point d'entree public (utilise par l'adaptateur ASP.NET Core et RequestDispatcher).</summary>
        public void Service(HttpServletRequest req, HttpServletResponse resp) { service(req, resp); }
    }

    /// <summary>javax.servlet.FilterChain</summary>
    public interface FilterChain
    {
        void doFilter(HttpServletRequest request, HttpServletResponse response);
    }

    /// <summary>javax.servlet.FilterConfig</summary>
    public class FilterConfig
    {
        public string getInitParameter(string name) { return null; }
        public ServletContext getServletContext() { return new ServletContext(); }
    }

    /// <summary>javax.servlet.Filter</summary>
    public interface Filter
    {
        void init(FilterConfig filterConfig);
        void doFilter(HttpServletRequest request, HttpServletResponse response, FilterChain chain);
        void destroy();
    }

    /// <summary>
    /// Enregistrement des servlets / filtres (equivalent de web.xml / web-fragment.xml).
    /// Usage dans Program.cs :
    ///   app.UseApjServlets();   // enregistre les servlets du framework (web-fragment.xml)
    ///   app.MapServlet&lt;MonServlet&gt;("/monUrl");
    /// </summary>
    public static class ServletRegistry
    {
        private static readonly ConcurrentDictionary<string, Func<HttpServlet>> servlets = new ConcurrentDictionary<string, Func<HttpServlet>>(StringComparer.Ordinal);
        private static readonly ConcurrentDictionary<Type, HttpServlet> instances = new ConcurrentDictionary<Type, HttpServlet>();
        private static readonly List<Filter> filters = new List<Filter>();

        internal static HttpServlet Resolve(string path)
        {
            if (path == null) return null;
            string p = path.Split('?')[0];
            if (servlets.TryGetValue(p, out var f)) return f();
            return null;
        }

        private static HttpServlet Instance(Type t)
        {
            return instances.GetOrAdd(t, tt =>
            {
                var s = (HttpServlet)Activator.CreateInstance(tt);
                s.init(new ServletConfig());
                return s;
            });
        }

        public static IEndpointRouteBuilder MapServlet<T>(this IEndpointRouteBuilder app, string pattern) where T : HttpServlet, new()
        {
            return MapServlet(app, typeof(T), pattern);
        }

        public static IEndpointRouteBuilder MapServlet(this IEndpointRouteBuilder app, Type servletType, string pattern)
        {
            servlets[pattern] = () => Instance(servletType);
            app.Map(pattern, ctx => Execute(ctx, Instance(servletType)));
            return app;
        }

        /// <summary>Vrai si une servlet est deja associee a ce motif d'URL.</summary>
        public static bool IsMapped(string pattern) { return pattern != null && servlets.ContainsKey(pattern); }

        /// <summary>
        /// Equivalent du scan des annotations @WebServlet par le conteneur : enregistre chaque HttpServlet
        /// annotee [WebServlet] de l'assembly sur ses urlPatterns (ou value). Un motif deja associe
        /// (web.xml / web-fragment.xml, ou autre classe) n'est pas remplace.
        /// </summary>
        public static IEndpointRouteBuilder MapAnnotatedServlets(this IEndpointRouteBuilder app, Assembly assembly)
        {
            Type[] types;
            try { types = assembly.GetTypes(); }
            catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); }
            foreach (Type t in types.OrderBy(x => x.FullName, StringComparer.Ordinal))
            {
                if (t.IsAbstract || !typeof(HttpServlet).IsAssignableFrom(t)) continue;
                var ws = t.GetCustomAttribute<WebServletAttribute>(false);
                if (ws == null) continue;
                string[] motifs = (ws.urlPatterns != null && ws.urlPatterns.Length > 0) ? ws.urlPatterns : ws.value;
                if (motifs == null) continue;
                foreach (string m in motifs)
                {
                    if (string.IsNullOrEmpty(m) || IsMapped(m)) continue;
                    MapServlet(app, t, m);
                }
            }
            return app;
        }

        /// <summary>Filtres annotes [WebFilter] de l'assembly, sauf les types deja enregistres.</summary>
        public static IApplicationBuilder UseAnnotatedFilters(this IApplicationBuilder app, Assembly assembly)
        {
            Type[] types;
            try { types = assembly.GetTypes(); }
            catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); }
            foreach (Type t in types.OrderBy(x => x.FullName, StringComparer.Ordinal))
            {
                if (t.IsAbstract || t.IsInterface || !typeof(Filter).IsAssignableFrom(t)) continue;
                if (t.GetCustomAttribute<WebFilterAttribute>(false) == null) continue;
                bool deja;
                lock (filters) deja = filters.Any(f => f.GetType() == t);
                if (deja) continue;
                UseServletFilter(app, (Filter)Activator.CreateInstance(t));
            }
            return app;
        }

        public static IApplicationBuilder UseServletFilter(this IApplicationBuilder app, Filter filter)
        {
            filter.init(new FilterConfig());
            lock (filters) filters.Add(filter);
            app.Use(async (ctx, next) =>
            {
                var req = GetRequest(ctx);
                var resp = GetResponse(ctx);
                bool called = false;
                filter.doFilter(req, resp, new LambdaChain(() => { called = true; }));
                if (called) await next();
                resp.Complete();
            });
            return app;
        }

        private class LambdaChain : FilterChain
        {
            private readonly Action a;
            public LambdaChain(Action a) { this.a = a; }
            public void doFilter(HttpServletRequest request, HttpServletResponse response) { a(); }
        }

        /// <summary>Requete "servlet" associee au contexte (partagee par filtres et servlets).</summary>
        public static HttpServletRequest GetRequest(HttpContext ctx)
        {
            if (ctx.Items.TryGetValue("__apj_req", out object o) && o is HttpServletRequest r) return r;
            var req = new HttpServletRequest(ctx);
            ctx.Items["__apj_req"] = req;
            return req;
        }

        public static HttpServletResponse GetResponse(HttpContext ctx)
        {
            if (ctx.Items.TryGetValue("__apj_resp", out object o) && o is HttpServletResponse r) return r;
            var resp = new HttpServletResponse(ctx);
            ctx.Items["__apj_resp"] = resp;
            return resp;
        }

        private static Task Execute(HttpContext ctx, HttpServlet servlet)
        {
            var req = GetRequest(ctx);
            var resp = GetResponse(ctx);
            servlet.Service(req, resp);
            resp.Complete();
            return Task.CompletedTask;
        }
    }
}
