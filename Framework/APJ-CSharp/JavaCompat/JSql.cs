using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace JavaCompat
{
    /// <summary>Type de base de donnees (deduit du driver / de l'URL JDBC).</summary>
    public enum DbKind { Oracle, PostgreSql, Other }

    /// <summary>java.sql.SQLException</summary>
    public class SQLException : Exception
    {
        private readonly int errorCode;
        private readonly string sqlState;
        public SQLException() { }
        public SQLException(string reason) : base(reason) { }
        public SQLException(string reason, string sqlState) : base(reason) { this.sqlState = sqlState; }
        public SQLException(string reason, string sqlState, int vendorCode) : base(reason) { this.sqlState = sqlState; errorCode = vendorCode; }
        public SQLException(string reason, Exception cause) : base(reason, cause) { }
        public SQLException(Exception cause) : base(cause?.Message, cause) { }
        private SQLException next;
        public SQLException getNextException() { return next; }
        public void setNextException(SQLException e) { next = e; }
        public int getErrorCode() { return errorCode; }
        public string getSQLState() { return sqlState; }

        internal static SQLException Wrap(DbException e)
        {
            int code = 0;
            try { code = e.ErrorCode; } catch { }
            string state = null;
            try { state = e.SqlState; } catch { }
            var se = new SQLException(e.Message, state, code);
            return se;
        }
    }

    public class SQLIntegrityConstraintViolationException : SQLException
    {
        public SQLIntegrityConstraintViolationException(string reason) : base(reason) { }
    }

    /// <summary>java.sql.Types</summary>
    public static class Types
    {
        public const int BIT = -7, TINYINT = -6, SMALLINT = 5, INTEGER = 4, BIGINT = -5, FLOAT = 6, REAL = 7, DOUBLE = 8,
            NUMERIC = 2, DECIMAL = 3, CHAR = 1, VARCHAR = 12, LONGVARCHAR = -1, DATE = 91, TIME = 92, TIMESTAMP = 93,
            BINARY = -2, VARBINARY = -3, LONGVARBINARY = -4, NULL = 0, OTHER = 1111, JAVA_OBJECT = 2000, BLOB = 2004,
            CLOB = 2005, BOOLEAN = 16, NVARCHAR = -9, NCHAR = -15, NCLOB = 2011, ARRAY = 2003, STRUCT = 2002;
    }

    /// <summary>
    /// Fabrique de connexions ADO.NET (remplace les drivers JDBC).
    /// </summary>
    public static class DriverManager
    {
        /// <summary>Equivalent de Class.forName(driver) : rien a charger en .NET.</summary>
        public static void loadDriver(string driverClassName) { }

        public static DbKind KindFromDriver(string driver)
        {
            if (driver == null) return DbKind.Oracle;
            string d = driver.ToLowerInvariant();
            if (d.Contains("oracle")) return DbKind.Oracle;
            if (d.Contains("postgres")) return DbKind.PostgreSql;
            return DbKind.Other;
        }

        public static Connection getConnection(string url, string user, string password)
        {
            if (url == null) throw new SQLException("The url cannot be null", "08001");
            DbKind kind;
            string cs = ConvertJdbcUrl(url, user, password, out kind);
            DbConnection cn;
            try
            {
                cn = Create(kind, cs);
                cn.Open();
            }
            catch (DbException e) { throw SQLException.Wrap(e); }
            catch (Exception e) when (!(e is SQLException)) { throw new SQLException(e.Message, e); }
            return new Connection(cn, kind, url, user);
        }

        public static Connection getConnection(string url)
        {
            return getConnection(url, null, null);
        }

        internal static DbConnection Create(DbKind kind, string cs)
        {
            switch (kind)
            {
                case DbKind.PostgreSql: return new Npgsql.NpgsqlConnection(cs);
                case DbKind.Oracle: return new Oracle.ManagedDataAccess.Client.OracleConnection(cs);
                default: throw new SQLException("Base de donnees non supportee pour : " + cs);
            }
        }

        /// <summary>
        /// Convertit une URL JDBC (jdbc:oracle:thin:@h:p:sid, jdbc:oracle:thin:@//h:p/svc, jdbc:postgresql://h:p/db)
        /// en chaine de connexion ADO.NET. Une chaine ADO.NET directe est aussi acceptee
        /// (prefixe "oracle:" ou "postgresql:" pour indiquer le fournisseur).
        /// </summary>
        public static string ConvertJdbcUrl(string url, string user, string password, out DbKind kind)
        {
            string u = url.Trim();
            if (u.StartsWith("jdbc:postgresql:", StringComparison.OrdinalIgnoreCase))
            {
                kind = DbKind.PostgreSql;
                string rest = u.Substring("jdbc:postgresql:".Length);
                string host = "localhost", port = "5432", db = rest, query = null;
                if (rest.StartsWith("//"))
                {
                    rest = rest.Substring(2);
                    int q = rest.IndexOf('?');
                    if (q >= 0) { query = rest.Substring(q + 1); rest = rest.Substring(0, q); }
                    int slash = rest.IndexOf('/');
                    string hp = slash >= 0 ? rest.Substring(0, slash) : rest;
                    db = slash >= 0 ? rest.Substring(slash + 1) : "";
                    int colon = hp.LastIndexOf(':');
                    if (colon >= 0) { host = hp.Substring(0, colon); port = hp.Substring(colon + 1); }
                    else host = hp;
                }
                var b = new Npgsql.NpgsqlConnectionStringBuilder { Host = host, Port = int.Parse(port, CultureInfo.InvariantCulture), Database = db };
                if (user != null) b.Username = user;
                if (password != null) b.Password = password;
                if (query != null)
                {
                    foreach (var kv in query.Split('&'))
                    {
                        var p = kv.Split('=');
                        if (p.Length != 2) continue;
                        if (p[0].Equals("user", StringComparison.OrdinalIgnoreCase) && user == null) b.Username = p[1];
                        else if (p[0].Equals("password", StringComparison.OrdinalIgnoreCase) && password == null) b.Password = p[1];
                        else if (p[0].Equals("currentSchema", StringComparison.OrdinalIgnoreCase)) b.SearchPath = p[1];
                    }
                }
                return b.ConnectionString;
            }
            if (u.StartsWith("jdbc:oracle:", StringComparison.OrdinalIgnoreCase))
            {
                kind = DbKind.Oracle;
                int at = u.IndexOf('@');
                string target = at >= 0 ? u.Substring(at + 1) : u;
                string dataSource;
                if (target.StartsWith("//"))
                {
                    dataSource = target; // EZConnect : //host:port/service
                }
                else if (target.StartsWith("("))
                {
                    dataSource = target; // descripteur TNS complet
                }
                else
                {
                    var parts = target.Split(':');
                    if (parts.Length == 3)
                        dataSource = "(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=" + parts[0] + ")(PORT=" + parts[1] + "))(CONNECT_DATA=(SID=" + parts[2] + ")))";
                    else
                        dataSource = target;
                }
                var sb = new StringBuilder("Data Source=" + dataSource + ";");
                if (user != null) sb.Append("User Id=").Append(user).Append(';');
                if (password != null) sb.Append("Password=").Append(password).Append(';');
                return sb.ToString();
            }
            if (u.StartsWith("postgresql:", StringComparison.OrdinalIgnoreCase))
            {
                kind = DbKind.PostgreSql;
                var b = new Npgsql.NpgsqlConnectionStringBuilder(u.Substring("postgresql:".Length));
                if (user != null) b.Username = user;
                if (password != null) b.Password = password;
                return b.ConnectionString;
            }
            if (u.StartsWith("oracle:", StringComparison.OrdinalIgnoreCase))
            {
                kind = DbKind.Oracle;
                string cs = u.Substring("oracle:".Length);
                if (user != null) cs += ";User Id=" + user;
                if (password != null) cs += ";Password=" + password;
                return cs;
            }
            throw new SQLException("No suitable driver found for " + url, "08001");
        }
    }

    /// <summary>javax.sql.DataSource</summary>
    public interface DataSource
    {
        Connection getConnection();
        Connection getConnection(string user, string password);
    }

    /// <summary>DataSource simple base sur une URL JDBC (a enregistrer dans InitialContext).</summary>
    public class JdbcDataSource : DataSource
    {
        private readonly string url, user, password;
        public JdbcDataSource(string url, string user, string password) { this.url = url; this.user = user; this.password = password; }
        public Connection getConnection() { return DriverManager.getConnection(url, user, password); }
        public Connection getConnection(string u, string p) { return DriverManager.getConnection(url, u, p); }
    }

    /// <summary>
    /// javax.naming.InitialContext : registre de ressources (DataSource, EJB...) remplacant JNDI.
    /// L'application hote enregistre ses objets avec InitialContext.bindStatic(nom, objet).
    /// </summary>
    /// <summary>javax.naming.Context</summary>
    public interface Context
    {
        object lookup(string name);
        void bind(string name, object o);
        void rebind(string name, object o);
        void unbind(string name);
        void close();
    }

    public class InitialContext : Context
    {
        private static readonly Dictionary<string, object> registry = new Dictionary<string, object>(StringComparer.Ordinal);
        public InitialContext() { }
        public InitialContext(System.Collections.Generic.IDictionary<string, string> env) { }
        public InitialContext(Properties env) { }

        public static void bindStatic(string name, object o) { lock (registry) registry[Normalize(name)] = o; }
        public void bind(string name, object o) { bindStatic(name, o); }
        public void rebind(string name, object o) { bindStatic(name, o); }
        public void unbind(string name) { lock (registry) registry.Remove(Normalize(name)); }

        public object lookup(string name)
        {
            lock (registry)
            {
                if (registry.TryGetValue(Normalize(name), out object o)) return o;
            }
            throw new NamingException(name + " not bound");
        }

        public void close() { }

        private static string Normalize(string name)
        {
            if (name == null) return "";
            string n = name;
            if (n.StartsWith("java:comp/env/")) n = n.Substring("java:comp/env/".Length);
            else if (n.StartsWith("java:/")) n = n.Substring("java:/".Length);
            else if (n.StartsWith("java:")) n = n.Substring("java:".Length);
            return n;
        }
    }

    /// <summary>java.sql.DatabaseMetaData (minimal)</summary>
    public class DatabaseMetaData
    {
        private readonly Connection c;
        internal DatabaseMetaData(Connection c) { this.c = c; }
        public string getDatabaseProductName() { return c.Kind == DbKind.Oracle ? "Oracle" : (c.Kind == DbKind.PostgreSql ? "PostgreSQL" : "Unknown"); }
        public string getURL() { return c.Url; }
        public string getUserName() { return c.User; }
        public string getDriverName() { return c.Kind == DbKind.Oracle ? "Oracle JDBC driver" : "PostgreSQL JDBC Driver"; }
    }

    /// <summary>java.sql.Connection sur une DbConnection ADO.NET.</summary>
    public class Connection : IDisposable
    {
        private readonly DbConnection cn;
        private DbTransaction tx;
        private bool autoCommit = true;
        private bool closed;
        public DbKind Kind { get; }
        public string Url { get; }
        public string User { get; }

        public Connection(DbConnection cn, DbKind kind, string url = null, string user = null)
        {
            this.cn = cn;
            Kind = kind;
            Url = url;
            User = user;
        }

        /// <summary>Constructeur pour les connexions "proxy" (ConnectionProxy) qui deleguent a une autre connexion.</summary>
        protected Connection(Connection inner)
        {
            this.cn = inner.cn;
            Kind = inner.Kind;
            Url = inner.Url;
            User = inner.User;
        }

        public DbConnection DbConnection => cn;
        internal DbTransaction Transaction => tx;

        private void CheckOpen() { if (closed) throw new SQLException("Connexion fermee", "08003"); }

        internal DbCommand NewCommand(string sql)
        {
            CheckOpen();
            var cmd = cn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Transaction = tx;
            if (cmd is Oracle.ManagedDataAccess.Client.OracleCommand oc)
            {
                oc.BindByName = false;
                oc.InitialLONGFetchSize = -1;
            }
            return cmd;
        }

        public virtual Statement createStatement() { CheckOpen(); return new Statement(this); }
        public virtual Statement createStatement(int resultSetType, int resultSetConcurrency) { return createStatement(); }
        public virtual PreparedStatement prepareStatement(string sql) { CheckOpen(); return new PreparedStatement(this, sql); }
        public virtual PreparedStatement prepareStatement(string sql, int resultSetType, int resultSetConcurrency) { return prepareStatement(sql); }
        public virtual PreparedStatement prepareStatement(string sql, int autoGeneratedKeys) { return prepareStatement(sql); }
        public virtual PreparedStatement prepareStatement(string sql, string[] columnNames) { return prepareStatement(sql); }
        public virtual CallableStatement prepareCall(string sql) { CheckOpen(); return new CallableStatement(this, sql); }

        public virtual void setAutoCommit(bool value)
        {
            CheckOpen();
            if (value == autoCommit) return;
            if (value)
            {
                // JDBC : repasser en auto-commit valide la transaction en cours
                if (tx != null) { try { tx.Commit(); } catch (DbException e) { throw SQLException.Wrap(e); } finally { tx.Dispose(); tx = null; } }
            }
            else
            {
                tx = cn.BeginTransaction();
            }
            autoCommit = value;
        }
        public virtual bool getAutoCommit() { CheckOpen(); return autoCommit; }

        public virtual void commit()
        {
            CheckOpen();
            if (autoCommit) return;
            try { tx?.Commit(); }
            catch (DbException e) { throw SQLException.Wrap(e); }
            finally { tx?.Dispose(); tx = cn.BeginTransaction(); }
        }

        public virtual void rollback()
        {
            CheckOpen();
            if (autoCommit) return;
            try { tx?.Rollback(); }
            catch (DbException e) { throw SQLException.Wrap(e); }
            finally { tx?.Dispose(); tx = cn.BeginTransaction(); }
        }

        public virtual void close()
        {
            if (closed) return;
            try
            {
                if (tx != null)
                {
                    // Le driver Oracle JDBC valide la transaction a la fermeture ; PostgreSQL l'annule.
                    try { if (Kind == DbKind.Oracle) tx.Commit(); else tx.Rollback(); } catch { }
                    tx.Dispose();
                    tx = null;
                }
                cn.Close();
                cn.Dispose();
            }
            catch (DbException e) { throw SQLException.Wrap(e); }
            finally { closed = true; }
        }

        public virtual bool isClosed() { return closed; }
        public virtual DatabaseMetaData getMetaData() { return new DatabaseMetaData(this); }
        public virtual void setTransactionIsolation(int level) { }
        public virtual void setReadOnly(bool ro) { }
        public virtual string getSchema() { return cn.Database; }
        public virtual string getCatalog() { return cn.Database; }

        public void Dispose() { close(); }

        // --- Constantes java.sql.Connection / ResultSet
        public const int TRANSACTION_READ_COMMITTED = 2;
        public const int TYPE_FORWARD_ONLY = 1003, TYPE_SCROLL_INSENSITIVE = 1004, TYPE_SCROLL_SENSITIVE = 1005;
        public const int CONCUR_READ_ONLY = 1007, CONCUR_UPDATABLE = 1008;

        /// <summary>Convertit les '?' JDBC en parametres positionnels du fournisseur (hors litteraux et commentaires).</summary>
        internal string ConvertPlaceholders(string sql, out int count)
        {
            var sb = new StringBuilder(sql.Length + 16);
            count = 0;
            bool inSingle = false, inDouble = false, inLineComment = false, inBlockComment = false;
            for (int i = 0; i < sql.Length; i++)
            {
                char c = sql[i];
                char n = i + 1 < sql.Length ? sql[i + 1] : '\0';
                if (inLineComment) { sb.Append(c); if (c == '\n') inLineComment = false; continue; }
                if (inBlockComment) { sb.Append(c); if (c == '*' && n == '/') { sb.Append(n); i++; inBlockComment = false; } continue; }
                if (inSingle) { sb.Append(c); if (c == '\'') inSingle = false; continue; }
                if (inDouble) { sb.Append(c); if (c == '"') inDouble = false; continue; }
                if (c == '\'') { inSingle = true; sb.Append(c); continue; }
                if (c == '"') { inDouble = true; sb.Append(c); continue; }
                if (c == '-' && n == '-') { inLineComment = true; sb.Append(c); continue; }
                if (c == '/' && n == '*') { inBlockComment = true; sb.Append(c); continue; }
                if (c == '?')
                {
                    // operateurs JSON PostgreSQL ?| ?& ne sont pas des parametres
                    if (Kind == DbKind.PostgreSql && (n == '|' || n == '&')) { sb.Append(c); continue; }
                    count++;
                    sb.Append(Kind == DbKind.Oracle ? ":" + count : "$" + count);
                    continue;
                }
                sb.Append(c);
            }
            return sb.ToString();
        }
    }

    /// <summary>java.sql.Statement</summary>
    public class Statement : IDisposable
    {
        protected readonly Connection conn;
        protected readonly List<string> batch = new List<string>();
        protected ResultSet lastResult;
        protected int lastUpdateCount = -1;
        protected bool closed;
        protected int fetchSize;
        protected int maxRows;
        protected int queryTimeout;

        internal Statement(Connection c) { conn = c; }

        public Connection getConnection() { return conn; }

        protected void Prepare(DbCommand cmd)
        {
            if (queryTimeout > 0) cmd.CommandTimeout = queryTimeout;
        }

        public virtual ResultSet executeQuery(string sql)
        {
            using (var cmd = conn.NewCommand(sql))
            {
                Prepare(cmd);
                lastResult = ResultSet.Load(cmd, this, maxRows);
                return lastResult;
            }
        }

        public virtual int executeUpdate(string sql)
        {
            using (var cmd = conn.NewCommand(sql))
            {
                Prepare(cmd);
                try { lastUpdateCount = cmd.ExecuteNonQuery(); return lastUpdateCount; }
                catch (DbException e) { throw SQLException.Wrap(e); }
            }
        }

        public virtual bool execute(string sql)
        {
            string t = sql.TrimStart().ToLowerInvariant();
            if (t.StartsWith("select") || t.StartsWith("with"))
            {
                executeQuery(sql);
                return true;
            }
            executeUpdate(sql);
            return false;
        }

        public virtual void addBatch(string sql) { batch.Add(sql); }
        public virtual void clearBatch() { batch.Clear(); }

        public virtual int[] executeBatch()
        {
            var res = new int[batch.Count];
            for (int i = 0; i < batch.Count; i++) res[i] = executeUpdate(batch[i]);
            batch.Clear();
            return res;
        }

        public ResultSet getResultSet() { return lastResult; }
        public int getUpdateCount() { return lastUpdateCount; }
        public void setFetchSize(int rows) { fetchSize = rows; }
        public void setMaxRows(int max) { maxRows = max; }
        public void setQueryTimeout(int seconds) { queryTimeout = seconds; }
        public bool isClosed() { return closed; }
        public virtual void close() { closed = true; }
        public void Dispose() { close(); }
    }

    /// <summary>java.sql.PreparedStatement</summary>
    public class PreparedStatement : Statement
    {
        protected readonly string originalSql;
        protected readonly string sql;
        protected readonly int paramCount;
        protected object[] values;
        protected int[] sqlTypes;
        protected readonly List<(object[] v, int[] t)> paramBatch = new List<(object[], int[])>();

        internal PreparedStatement(Connection c, string sql) : base(c)
        {
            originalSql = sql;
            this.sql = c.ConvertPlaceholders(sql, out paramCount);
            values = new object[paramCount];
            sqlTypes = new int[paramCount];
        }

        protected void SetParam(int index, object value, int sqlType)
        {
            if (index < 1 || index > values.Length) throw new SQLException("Index de colonne invalide : " + index, "22023");
            values[index - 1] = value;
            sqlTypes[index - 1] = sqlType;
        }

        public void setString(int i, string v) { SetParam(i, v, Types.VARCHAR); }
        public void setNString(int i, string v) { SetParam(i, v, Types.NVARCHAR); }
        public void setInt(int i, int v) { SetParam(i, v, Types.INTEGER); }
        public void setLong(int i, long v) { SetParam(i, v, Types.BIGINT); }
        public void setShort(int i, short v) { SetParam(i, v, Types.SMALLINT); }
        public void setByte(int i, byte v) { SetParam(i, (short)(sbyte)v, Types.SMALLINT); }
        public void setDouble(int i, double v) { SetParam(i, v, Types.DOUBLE); }
        public void setFloat(int i, float v) { SetParam(i, v, Types.REAL); }
        public void setBigDecimal(int i, decimal v) { SetParam(i, v, Types.NUMERIC); }
        public void setBoolean(int i, bool v) { SetParam(i, v, Types.BOOLEAN); }
        public void setDate(int i, JDate v) { SetParam(i, v, Types.DATE); }
        public void setTime(int i, JDate v) { SetParam(i, v, Types.TIME); }
        public void setTimestamp(int i, JDate v) { SetParam(i, v, Types.TIMESTAMP); }
        public void setBytes(int i, byte[] v) { SetParam(i, v, Types.VARBINARY); }
        public void setNull(int i, int sqlType) { SetParam(i, null, sqlType); }
        public void setObject(int i, object v) { SetParam(i, v, InferType(v)); }
        public void setObject(int i, object v, int sqlType) { SetParam(i, v, sqlType); }
        public void setBinaryStream(int i, Stream s) { using (var ms = new MemoryStream()) { s.CopyTo(ms); SetParam(i, ms.ToArray(), Types.BLOB); } }
        public void setBinaryStream(int i, Stream s, int length) { setBinaryStream(i, s); }
        public void setBinaryStream(int i, Stream s, long length) { setBinaryStream(i, s); }
        public void setBlob(int i, Stream s) { setBinaryStream(i, s); }
        public void setCharacterStream(int i, TextReader r, int length) { SetParam(i, r.ReadToEnd(), Types.CLOB); }
        public void setCharacterStream(int i, TextReader r) { SetParam(i, r.ReadToEnd(), Types.CLOB); }
        public void clearParameters() { values = new object[paramCount]; sqlTypes = new int[paramCount]; }

        private static int InferType(object v)
        {
            switch (v)
            {
                case null: return Types.NULL;
                case string _: return Types.VARCHAR;
                case int _: return Types.INTEGER;
                case long _: return Types.BIGINT;
                case short _: return Types.SMALLINT;
                case double _: return Types.DOUBLE;
                case float _: return Types.REAL;
                case decimal _: return Types.NUMERIC;
                case bool _: return Types.BOOLEAN;
                case Timestamp _: return Types.TIMESTAMP;
                case Time _: return Types.TIME;
                case Date _: return Types.DATE;
                case JDate _: return Types.TIMESTAMP;
                case DateTime _: return Types.TIMESTAMP;
                case byte[] _: return Types.VARBINARY;
                default: return Types.OTHER;
            }
        }

        protected virtual DbCommand Build(object[] vals, int[] types)
        {
            var cmd = conn.NewCommand(sql);
            Prepare(cmd);
            for (int i = 0; i < paramCount; i++)
            {
                var p = cmd.CreateParameter();
                if (conn.Kind == DbKind.Oracle) p.ParameterName = (i + 1).ToString(CultureInfo.InvariantCulture);
                Bind(p, vals[i], types[i]);
                cmd.Parameters.Add(p);
            }
            return cmd;
        }

        protected void Bind(DbParameter p, object v, int sqlType)
        {
            if (v == null)
            {
                p.Value = DBNull.Value;
                p.DbType = DbTypeOf(sqlType);
                return;
            }
            switch (v)
            {
                case Date d:
                    p.DbType = DbType.Date;
                    p.Value = d.ToDateTime().Date;
                    break;
                case Time t:
                    if (conn.Kind == DbKind.PostgreSql)
                    {
                        p.DbType = DbType.Time;
                        p.Value = t.ToDateTime().TimeOfDay;
                    }
                    else
                    {
                        p.DbType = DbType.DateTime;
                        p.Value = t.ToDateTime();
                    }
                    break;
                case Timestamp ts:
                    p.DbType = DbType.DateTime;
                    p.Value = ts.toLocalDateTime();
                    break;
                case JDate jd:
                    p.DbType = sqlType == Types.DATE ? DbType.Date : DbType.DateTime;
                    p.Value = sqlType == Types.DATE ? jd.ToDateTime().Date : jd.ToDateTime();
                    break;
                case bool b:
                    if (conn.Kind == DbKind.Oracle) { p.DbType = DbType.Int16; p.Value = (short)(b ? 1 : 0); }
                    else { p.DbType = DbType.Boolean; p.Value = b; }
                    break;
                case string s:
                    p.DbType = DbType.String;
                    p.Value = s;
                    break;
                case int iv: p.DbType = DbType.Int32; p.Value = iv; break;
                case long lv: p.DbType = DbType.Int64; p.Value = lv; break;
                case short sv: p.DbType = DbType.Int16; p.Value = sv; break;
                case double dv: p.DbType = DbType.Double; p.Value = dv; break;
                case float fv: p.DbType = DbType.Single; p.Value = fv; break;
                case decimal mv: p.DbType = DbType.Decimal; p.Value = mv; break;
                case byte[] bv: p.DbType = DbType.Binary; p.Value = bv; break;
                default: p.Value = v; break;
            }
        }

        private static DbType DbTypeOf(int sqlType)
        {
            switch (sqlType)
            {
                case Types.INTEGER: return DbType.Int32;
                case Types.BIGINT: return DbType.Int64;
                case Types.SMALLINT: return DbType.Int16;
                case Types.DOUBLE: case Types.FLOAT: return DbType.Double;
                case Types.REAL: return DbType.Single;
                case Types.NUMERIC: case Types.DECIMAL: return DbType.Decimal;
                case Types.DATE: return DbType.Date;
                case Types.TIME: case Types.TIMESTAMP: return DbType.DateTime;
                case Types.BOOLEAN: case Types.BIT: return DbType.Boolean;
                case Types.BLOB: case Types.VARBINARY: case Types.BINARY: case Types.LONGVARBINARY: return DbType.Binary;
                default: return DbType.String;
            }
        }

        public ResultSet executeQuery()
        {
            using (var cmd = Build(values, sqlTypes))
            {
                lastResult = ResultSet.Load(cmd, this, maxRows);
                return lastResult;
            }
        }

        public int executeUpdate()
        {
            using (var cmd = Build(values, sqlTypes))
            {
                try { lastUpdateCount = cmd.ExecuteNonQuery(); return lastUpdateCount; }
                catch (DbException e) { throw SQLException.Wrap(e); }
            }
        }

        public bool execute()
        {
            string t = sql.TrimStart().ToLowerInvariant();
            if (t.StartsWith("select") || t.StartsWith("with")) { executeQuery(); return true; }
            executeUpdate();
            return false;
        }

        public void addBatch()
        {
            paramBatch.Add(((object[])values.Clone(), (int[])sqlTypes.Clone()));
        }

        public override void clearBatch() { paramBatch.Clear(); base.clearBatch(); }

        public override int[] executeBatch()
        {
            var res = new List<int>();
            foreach (var (v, t) in paramBatch)
            {
                using (var cmd = Build(v, t))
                {
                    try { res.Add(cmd.ExecuteNonQuery()); }
                    catch (DbException e) { throw SQLException.Wrap(e); }
                }
            }
            paramBatch.Clear();
            res.AddRange(base.executeBatch());
            return res.ToArray();
        }

        public ResultSetMetaData getMetaData()
        {
            return executeQuery().getMetaData();
        }
    }

    /// <summary>
    /// java.sql.CallableStatement : supporte "{call proc(?,?)}" et "{? = call fonction(?)}".
    /// </summary>
    public class CallableStatement : PreparedStatement
    {
        private readonly Dictionary<int, int> outParams = new Dictionary<int, int>();
        private object[] outValues;
        private readonly bool isFunction;
        private readonly string procName;
        private bool lastWasNull;

        private static readonly Regex callRe = new Regex(@"^\s*\{\s*(\?\s*=\s*)?call\s+([\w\.\$#]+)\s*(\((.*)\))?\s*\}\s*$", RegexOptions.IgnoreCase | RegexOptions.Singleline);

        internal CallableStatement(Connection c, string sql) : base(c, StripFunctionResult(sql))
        {
            var m = callRe.Match(sql);
            if (m.Success)
            {
                isFunction = m.Groups[1].Success;
                procName = m.Groups[2].Value;
            }
            // le parametre de retour "? =" occupe l'index 1 cote JDBC
            int total = paramCount + (isFunction ? 1 : 0);
            values = new object[total];
            sqlTypes = new int[total];
            outValues = new object[total];
        }

        private static string StripFunctionResult(string sql)
        {
            var m = callRe.Match(sql);
            if (!m.Success) return sql;
            return "CALL " + m.Groups[2].Value + "(" + (m.Groups[4].Success ? m.Groups[4].Value : "") + ")";
        }

        public void registerOutParameter(int index, int sqlType) { outParams[index] = sqlType; }
        public void registerOutParameter(int index, int sqlType, int scale) { outParams[index] = sqlType; }
        public void registerOutParameter(int index, int sqlType, string typeName) { outParams[index] = sqlType; }

        protected override DbCommand Build(object[] vals, int[] types)
        {
            var cmd = conn.NewCommand(procName ?? sql);
            Prepare(cmd);
            if (procName != null) cmd.CommandType = CommandType.StoredProcedure;
            int total = vals.Length;
            for (int i = 0; i < total; i++)
            {
                int jdbcIndex = i + 1;
                var p = cmd.CreateParameter();
                if (conn.Kind == DbKind.Oracle) p.ParameterName = "p" + jdbcIndex;
                bool isOut = outParams.ContainsKey(jdbcIndex);
                if (isFunction && jdbcIndex == 1)
                {
                    p.Direction = ParameterDirection.ReturnValue;
                    Bind(p, null, outParams.TryGetValue(1, out int rt) ? rt : Types.VARCHAR);
                    p.Size = 4000;
                }
                else
                {
                    Bind(p, vals[i], types[i] == 0 && isOut ? outParams[jdbcIndex] : types[i]);
                    if (isOut)
                    {
                        p.Direction = vals[i] == null ? ParameterDirection.Output : ParameterDirection.InputOutput;
                        p.DbType = TypeFor(outParams[jdbcIndex]);
                        p.Size = 4000;
                    }
                }
                cmd.Parameters.Add(p);
            }
            return cmd;
        }

        private static DbType TypeFor(int sqlType)
        {
            switch (sqlType)
            {
                case Types.INTEGER: return DbType.Int32;
                case Types.NUMERIC: case Types.DECIMAL: return DbType.Decimal;
                case Types.DOUBLE: case Types.FLOAT: return DbType.Double;
                case Types.DATE: return DbType.Date;
                case Types.TIMESTAMP: return DbType.DateTime;
                default: return DbType.String;
            }
        }

        public new bool execute()
        {
            using (var cmd = Build(values, sqlTypes))
            {
                try { cmd.ExecuteNonQuery(); }
                catch (DbException e) { throw SQLException.Wrap(e); }
                outValues = new object[values.Length];
                for (int i = 0; i < cmd.Parameters.Count; i++)
                {
                    var p = cmd.Parameters[i];
                    if (p.Direction != ParameterDirection.Input) outValues[i] = p.Value is DBNull ? null : ResultSet.Normalize(p.Value);
                }
            }
            return false;
        }

        public new int executeUpdate() { execute(); return 0; }

        private object Out(int index) { var v = outValues[index - 1]; lastWasNull = v == null; return v; }
        public string getString(int index) { var v = Out(index); return v == null ? null : ResultSet.ToJdbcString(v, null); }
        public int getInt(int index) { var v = Out(index); return v == null ? 0 : Convert.ToInt32(v, CultureInfo.InvariantCulture); }
        public double getDouble(int index) { var v = Out(index); return v == null ? 0 : Convert.ToDouble(v, CultureInfo.InvariantCulture); }
        public long getLong(int index) { var v = Out(index); return v == null ? 0 : Convert.ToInt64(v, CultureInfo.InvariantCulture); }
        public object getObject(int index) { return Out(index); }
        public Date getDate(int index) { var v = Out(index); return v == null ? null : ResultSet.ToSqlDate(v); }
        public bool wasNull() { return lastWasNull; }
    }

    /// <summary>java.sql.Blob (minimal)</summary>
    public class Blob
    {
        private readonly byte[] data;
        public Blob(byte[] data) { this.data = data; }
        public long length() { return data.Length; }
        public byte[] getBytes(long pos, int length) { var r = new byte[length]; Array.Copy(data, pos - 1, r, 0, length); return r; }
        public Stream getBinaryStream() { return new MemoryStream(data, false); }
    }

    /// <summary>java.sql.ResultSetMetaData</summary>
    public class ResultSetMetaData
    {
        private readonly string[] names;
        private readonly Type[] types;
        private readonly string[] typeNames;
        internal ResultSetMetaData(string[] names, Type[] types, string[] typeNames) { this.names = names; this.types = types; this.typeNames = typeNames; }

        public int getColumnCount() { return names.Length; }
        public string getColumnName(int column) { return names[column - 1]; }
        public string getColumnLabel(int column) { return names[column - 1]; }
        public string getColumnTypeName(int column) { return typeNames[column - 1]; }
        public string getColumnClassName(int column)
        {
            var t = types[column - 1];
            if (t == typeof(string)) return "java.lang.String";
            if (t == typeof(decimal)) return "java.math.BigDecimal";
            if (t == typeof(int)) return "java.lang.Integer";
            if (t == typeof(long)) return "java.lang.Long";
            if (t == typeof(double)) return "java.lang.Double";
            if (t == typeof(DateTime)) return "java.sql.Timestamp";
            return t.FullName;
        }
        public int getColumnType(int column)
        {
            var t = types[column - 1];
            string tn = (typeNames[column - 1] ?? "").ToLowerInvariant();
            if (t == typeof(string)) return tn.Contains("char") && !tn.Contains("var") ? Types.CHAR : Types.VARCHAR;
            if (t == typeof(decimal)) return Types.NUMERIC;
            if (t == typeof(int)) return Types.INTEGER;
            if (t == typeof(long)) return Types.BIGINT;
            if (t == typeof(short)) return Types.SMALLINT;
            if (t == typeof(double)) return Types.DOUBLE;
            if (t == typeof(float)) return Types.REAL;
            if (t == typeof(bool)) return Types.BOOLEAN;
            if (t == typeof(DateTime)) return tn == "date" && !tn.Contains("time") && tn.Length == 4 ? Types.DATE : Types.TIMESTAMP;
            if (t == typeof(DateOnly)) return Types.DATE;
            if (t == typeof(TimeSpan) || t == typeof(TimeOnly)) return Types.TIME;
            if (t == typeof(byte[])) return Types.BLOB;
            return Types.OTHER;
        }
        public int getPrecision(int column) { return 0; }
        public int getScale(int column) { return 0; }
        public string getTableName(int column) { return ""; }
        public int isNullable(int column) { return 1; }
    }

    /// <summary>
    /// java.sql.ResultSet. Les lignes sont chargees en memoire a l'execution, ce qui permet
    /// (comme en JDBC) d'ouvrir d'autres requetes sur la meme connexion pendant le parcours.
    /// </summary>
    public class ResultSet : IDisposable
    {
        private readonly string[] names;
        private readonly Type[] types;
        private readonly string[] typeNames;
        private readonly List<object[]> rows;
        private readonly Dictionary<string, int> index;
        private readonly Statement statement;
        private int cursor = -1;
        private bool lastWasNull;
        private bool closed;

        public const int TYPE_FORWARD_ONLY = 1003, TYPE_SCROLL_INSENSITIVE = 1004, TYPE_SCROLL_SENSITIVE = 1005;
        public const int CONCUR_READ_ONLY = 1007, CONCUR_UPDATABLE = 1008;

        private ResultSet(string[] names, Type[] types, string[] typeNames, List<object[]> rows, Statement st)
        {
            this.names = names; this.types = types; this.typeNames = typeNames; this.rows = rows; statement = st;
            index = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < names.Length; i++) if (!index.ContainsKey(names[i])) index[names[i]] = i;
        }

        internal static ResultSet Load(DbCommand cmd, Statement st, int maxRows)
        {
            try
            {
                using (var r = cmd.ExecuteReader())
                {
                    int n = r.FieldCount;
                    var names = new string[n];
                    var types = new Type[n];
                    var typeNames = new string[n];
                    for (int i = 0; i < n; i++)
                    {
                        names[i] = r.GetName(i);
                        types[i] = r.GetFieldType(i);
                        try { typeNames[i] = r.GetDataTypeName(i); } catch { typeNames[i] = types[i]?.Name; }
                    }
                    var rows = new List<object[]>();
                    while (r.Read())
                    {
                        var row = new object[n];
                        for (int i = 0; i < n; i++)
                        {
                            object v;
                            try { v = r.IsDBNull(i) ? null : r.GetValue(i); }
                            catch (InvalidCastException)
                            {
                                // NUMBER Oracle hors limites decimal .NET
                                v = r is Oracle.ManagedDataAccess.Client.OracleDataReader odr
                                    ? (object)odr.GetOracleDecimal(i).ToDouble()
                                    : r.GetString(i);
                            }
                            catch (OverflowException)
                            {
                                v = r is Oracle.ManagedDataAccess.Client.OracleDataReader odr2
                                    ? (object)Oracle.ManagedDataAccess.Types.OracleDecimal.SetPrecision(odr2.GetOracleDecimal(i), 28).Value
                                    : null;
                            }
                            row[i] = v;
                        }
                        rows.Add(row);
                        if (maxRows > 0 && rows.Count >= maxRows) break;
                    }
                    return new ResultSet(names, types, typeNames, rows, st);
                }
            }
            catch (DbException e) { throw SQLException.Wrap(e); }
        }

        public Statement getStatement() { return statement; }

        public bool next()
        {
            if (closed) throw new SQLException("ResultSet ferme");
            if (cursor < rows.Count) cursor++;
            return cursor < rows.Count;
        }
        public bool previous() { if (cursor >= 0) cursor--; return cursor >= 0 && cursor < rows.Count; }
        public bool first() { cursor = 0; return rows.Count > 0; }
        public bool last() { cursor = rows.Count - 1; return rows.Count > 0; }
        public void beforeFirst() { cursor = -1; }
        public void afterLast() { cursor = rows.Count; }
        public bool absolute(int row) { cursor = row > 0 ? row - 1 : rows.Count + row; return cursor >= 0 && cursor < rows.Count; }
        public int getRow() { return cursor >= 0 && cursor < rows.Count ? cursor + 1 : 0; }
        public bool isLast() { return cursor == rows.Count - 1 && rows.Count > 0; }
        public bool isFirst() { return cursor == 0 && rows.Count > 0; }
        public bool isBeforeFirst() { return cursor == -1 && rows.Count > 0; }
        public bool isAfterLast() { return cursor >= rows.Count && rows.Count > 0; }
        public void close() { closed = true; }
        public bool isClosed() { return closed; }
        public void Dispose() { close(); }
        public bool wasNull() { return lastWasNull; }
        public void setFetchSize(int n) { }

        public int findColumn(string label)
        {
            if (label != null && index.TryGetValue(label, out int i)) return i + 1;
            throw new SQLException("Nom de colonne non valide : " + label, "42703");
        }

        public ResultSetMetaData getMetaData() { return new ResultSetMetaData(names, types, typeNames); }

        private object Raw(int column)
        {
            if (cursor < 0 || cursor >= rows.Count) throw new SQLException("Curseur hors du ResultSet", "24000");
            if (column < 1 || column > names.Length) throw new SQLException("Index de colonne non valide : " + column, "22023");
            var v = rows[cursor][column - 1];
            lastWasNull = v == null;
            return v;
        }
        private object Raw(string label) { return Raw(findColumn(label)); }

        internal static object Normalize(object v)
        {
            if (v is Oracle.ManagedDataAccess.Types.OracleDecimal od) return od.IsNull ? null : (object)od.Value;
            return v;
        }

        /// <summary>Representation texte telle que la renverrait le driver JDBC.</summary>
        internal static string ToJdbcString(object v, string typeName)
        {
            switch (v)
            {
                case null: return null;
                case string s: return s;
                case DateTime dt:
                    {
                        string tn = (typeName ?? "").ToLowerInvariant();
                        if (tn == "date" && dt.TimeOfDay == TimeSpan.Zero && typeName != "Date")
                            return dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                        return Timestamp.valueOf(dt).ToString();
                    }
                case DateOnly d: return d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                case TimeSpan ts: return new DateTime(1970, 1, 1).Add(ts).ToString("HH:mm:ss", CultureInfo.InvariantCulture);
                case TimeOnly to: return to.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
                case decimal m: return DecimalToJdbc(m);
                case double d: return JString.valueOf(d);
                case float f: return JString.valueOf(f);
                case bool b: return b ? "t" : "f";
                case byte[] bytes: return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
                default: return Convert.ToString(v, CultureInfo.InvariantCulture);
            }
        }

        private static string DecimalToJdbc(decimal m)
        {
            // BigDecimal.toString() : conserve l'echelle renvoyee par la base
            return m.ToString(CultureInfo.InvariantCulture);
        }

        internal static Date ToSqlDate(object v)
        {
            switch (v)
            {
                case null: return null;
                case DateTime dt: return new Date(dt.Year - 1900, dt.Month - 1, dt.Day);
                case DateOnly d: return new Date(d.Year - 1900, d.Month - 1, d.Day);
                case JDate jd: { var l = jd.ToDateTime(); return new Date(l.Year - 1900, l.Month - 1, l.Day); }
                case string s: return Date.valueOf(s.Length > 10 ? s.Substring(0, 10) : s);
                default: throw new SQLException("Conversion impossible en date : " + v);
            }
        }

        private static Timestamp ToTimestamp(object v)
        {
            switch (v)
            {
                case null: return null;
                case DateTime dt: return Timestamp.valueOf(dt);
                case DateOnly d: return Timestamp.valueOf(d.ToDateTime(TimeOnly.MinValue));
                case JDate jd: return new Timestamp(jd.getTime());
                case string s: return Timestamp.valueOf(s);
                default: throw new SQLException("Conversion impossible en timestamp : " + v);
            }
        }

        private static Time ToTime(object v)
        {
            switch (v)
            {
                case null: return null;
                case TimeSpan ts: return new Time(ts.Hours, ts.Minutes, ts.Seconds);
                case TimeOnly to: return new Time(to.Hour, to.Minute, to.Second);
                case DateTime dt: return new Time(JDate.MillisOf(dt));
                case string s: return Time.valueOf(s);
                default: throw new SQLException("Conversion impossible en heure : " + v);
            }
        }

        private static double ToDouble(object v)
        {
            switch (v)
            {
                case null: return 0;
                case string s:
                    try { return JDouble.parseDouble(s); } catch (NumberFormatException) { throw new SQLException("Nombre non valide : " + s); }
                case bool b: return b ? 1 : 0;
                default: return Convert.ToDouble(v, CultureInfo.InvariantCulture);
            }
        }

        private static long ToLong(object v)
        {
            switch (v)
            {
                case null: return 0;
                case string s:
                    try { return (long)JDouble.parseDouble(s); } catch (NumberFormatException) { throw new SQLException("Nombre non valide : " + s); }
                case bool b: return b ? 1 : 0;
                case double d: return (long)d;
                case float f: return (long)f;
                case decimal m: return (long)decimal.Truncate(m);
                default: return Convert.ToInt64(v, CultureInfo.InvariantCulture);
            }
        }

        private static bool ToBool(object v)
        {
            switch (v)
            {
                case null: return false;
                case bool b: return b;
                case string s: return s.Trim() == "1" || s.Trim().equalsIgnoreCase("true") || s.Trim() == "t";
                default: return Convert.ToDouble(v, CultureInfo.InvariantCulture) != 0;
            }
        }

        public string getString(int column) { var v = Raw(column); return ToJdbcString(v, typeNames[column - 1]); }
        public string getString(string label) { return getString(findColumn(label)); }
        public string getNString(int column) { return getString(column); }
        public string getNString(string label) { return getString(label); }
        public int getInt(int column) { return (int)ToLong(Raw(column)); }
        public int getInt(string label) { return (int)ToLong(Raw(label)); }
        public long getLong(int column) { return ToLong(Raw(column)); }
        public long getLong(string label) { return ToLong(Raw(label)); }
        public short getShort(int column) { return (short)ToLong(Raw(column)); }
        public short getShort(string label) { return (short)ToLong(Raw(label)); }
        public byte getByte(int column) { return (byte)(sbyte)ToLong(Raw(column)); }
        public byte getByte(string label) { return (byte)(sbyte)ToLong(Raw(label)); }
        public double getDouble(int column) { return ToDouble(Raw(column)); }
        public double getDouble(string label) { return ToDouble(Raw(label)); }
        public float getFloat(int column) { return (float)ToDouble(Raw(column)); }
        public float getFloat(string label) { return (float)ToDouble(Raw(label)); }
        public decimal getBigDecimal(int column) { var v = Raw(column); return v == null ? 0m : Convert.ToDecimal(v, CultureInfo.InvariantCulture); }
        public decimal getBigDecimal(string label) { return getBigDecimal(findColumn(label)); }
        public bool getBoolean(int column) { return ToBool(Raw(column)); }
        public bool getBoolean(string label) { return ToBool(Raw(label)); }
        public Date getDate(int column) { return ToSqlDate(Raw(column)); }
        public Date getDate(string label) { return ToSqlDate(Raw(label)); }
        public Timestamp getTimestamp(int column) { return ToTimestamp(Raw(column)); }
        public Timestamp getTimestamp(string label) { return ToTimestamp(Raw(label)); }
        public Time getTime(int column) { return ToTime(Raw(column)); }
        public Time getTime(string label) { return ToTime(Raw(label)); }
        public byte[] getBytes(int column) { return Raw(column) as byte[]; }
        public byte[] getBytes(string label) { return Raw(label) as byte[]; }
        public Blob getBlob(int column) { var b = Raw(column) as byte[]; return b == null ? null : new Blob(b); }
        public Blob getBlob(string label) { return getBlob(findColumn(label)); }
        public Stream getBinaryStream(int column) { var b = Raw(column) as byte[]; return b == null ? null : new MemoryStream(b); }
        public Stream getBinaryStream(string label) { return getBinaryStream(findColumn(label)); }

        /// <summary>getObject : types Java equivalents (Timestamp pour les dates, decimal pour BigDecimal).</summary>
        public object getObject(int column)
        {
            var v = Normalize(Raw(column));
            switch (v)
            {
                case DateTime dt:
                    {
                        string tn = (typeNames[column - 1] ?? "").ToLowerInvariant();
                        if (tn == "date" && types[column - 1] == typeof(DateTime) && typeNames[column - 1] != "Date") return ToSqlDate(dt);
                        return Timestamp.valueOf(dt);
                    }
                case DateOnly d: return ToSqlDate(d);
                case TimeSpan ts: return ToTime(ts);
                default: return v;
            }
        }
        public object getObject(string label) { return getObject(findColumn(label)); }
    }
}
