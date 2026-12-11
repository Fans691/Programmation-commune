using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using JavaCompat;

namespace utilitaire
{
    public class ConnectionProxy
    {
        private static readonly HashSet<Connection> openConnections = new HashSet<Connection>();
        private static readonly ConcurrentDictionary<Connection, long> creationTime = new ConcurrentDictionary<Connection, long>();
        private static readonly ConcurrentDictionary<Connection, StackTrace> creationStackTraces = new ConcurrentDictionary<Connection, StackTrace>();
        private const long MAX_OPEN_TIME_MS = 60000L;

        private static bool isReallyClosed(Connection conn)
        {
            try
            {
                return conn.isClosed();
            }
            catch (SQLException)
            {
                return true;
            }
        }

        private static void removeConnection(Connection conn)
        {
            lock (openConnections) openConnections.Remove(conn);
            creationTime.TryRemove(conn, out _);
            creationStackTraces.TryRemove(conn, out _);
        }

        private static void purgeClosedConnections()
        {
            lock (openConnections)
            {
                foreach (Connection connection in new List<Connection>(openConnections))
                {
                    if (isReallyClosed(connection))
                    {
                        openConnections.Remove(connection);
                        creationTime.TryRemove(connection, out _);
                        creationStackTraces.TryRemove(connection, out _);
                    }
                }
            }
        }

        public static int getOpenConnectionCount()
        {
            purgeClosedConnections();
            lock (openConnections) return openConnections.Count;
        }

        public static void printOpenConnections()
        {
            purgeClosedConnections();
            Console.WriteLine("Connexions ouvertes : " + getOpenConnectionCount());
            lock (openConnections)
            {
                foreach (Connection connection in openConnections)
                {
                    creationStackTraces.TryGetValue(connection, out StackTrace creationStack);
                    Console.WriteLine(" - " + getOpeningLocation(creationStack));
                }
            }
        }

        public static int closeAllOpenConnections()
        {
            List<Connection> connectionsToClose;
            purgeClosedConnections();
            lock (openConnections)
            {
                connectionsToClose = new List<Connection>(openConnections);
            }
            int closedCount = 0;
            foreach (Connection connection in connectionsToClose)
            {
                try
                {
                    if (!isReallyClosed(connection))
                    {
                        connection.close();
                        closedCount++;
                    }
                }
                catch (Exception e)
                {
                    Console.Error.WriteLine("Erreur fermeture connexion : " + e.getMessage());
                    e.printStackTrace();
                }
            }
            purgeClosedConnections();
            return closedCount;
        }

        /// <summary>Connexion "proxy" : intercepte close() et isClosed(), delegue le reste (equivalent du Proxy Java).</summary>
        private class ProxyConnection : Connection
        {
            private readonly Connection realConnection;
            private bool closed = false;

            public ProxyConnection(Connection real) : base(real) { realConnection = real; }

            public override void close()
            {
                if (!this.closed)
                {
                    realConnection.close();
                    this.closed = true;
                    ConnectionProxy.removeConnection(this);
                    Console.WriteLine("Fermeture de la connexion");
                }
                else
                {
                    Console.WriteLine("Connexion déjà fermée");
                }
            }

            public override bool isClosed() { return this.closed; }
            public override Statement createStatement() { return realConnection.createStatement(); }
            public override Statement createStatement(int a, int b) { return realConnection.createStatement(a, b); }
            public override PreparedStatement prepareStatement(string sql) { return realConnection.prepareStatement(sql); }
            public override PreparedStatement prepareStatement(string sql, int a, int b) { return realConnection.prepareStatement(sql, a, b); }
            public override PreparedStatement prepareStatement(string sql, int a) { return realConnection.prepareStatement(sql, a); }
            public override PreparedStatement prepareStatement(string sql, string[] cols) { return realConnection.prepareStatement(sql, cols); }
            public override CallableStatement prepareCall(string sql) { return realConnection.prepareCall(sql); }
            public override void setAutoCommit(bool v) { realConnection.setAutoCommit(v); }
            public override bool getAutoCommit() { return realConnection.getAutoCommit(); }
            public override void commit() { realConnection.commit(); }
            public override void rollback() { realConnection.rollback(); }
            public override DatabaseMetaData getMetaData() { return realConnection.getMetaData(); }
            public override void setTransactionIsolation(int level) { realConnection.setTransactionIsolation(level); }
            public override void setReadOnly(bool ro) { realConnection.setReadOnly(ro); }
            public override string getSchema() { return realConnection.getSchema(); }
            public override string getCatalog() { return realConnection.getCatalog(); }
        }

        public static Connection wrap(Connection realConnection)
        {
            purgeClosedConnections();
            lock (openConnections)
            {
                if (openConnections.Count > 0)
                {
                    foreach (Connection c in openConnections)
                    {
                        if (!isReallyClosed(c))
                        {
                            Console.Error.WriteLine("Connexion déjà ouverte avant d'en ouvrir une autre !");
                            creationStackTraces.TryGetValue(c, out StackTrace exception);
                            if (exception != null)
                            {
                                Console.Error.WriteLine("Ouverture depuis : " + getOpeningLocation(exception));
                            }
                        }
                    }
                }
            }
            StackTrace creationStack = new StackTrace(true);
            Connection proxyConn = new ProxyConnection(realConnection);
            lock (openConnections) openConnections.Add(proxyConn);
            creationTime[proxyConn] = JSystem.currentTimeMillis();
            creationStackTraces[proxyConn] = creationStack;
            Console.WriteLine("Ouverture de la connexion depuis : " + getOpeningLocation(creationStack));
            return proxyConn;
        }

        private static string getOpeningLocation(StackTrace creationStack)
        {
            if (creationStack == null) return "Lieu d'ouverture inconnu";
            foreach (StackFrame element in creationStack.GetFrames())
            {
                var method = element.GetMethod();
                string className = method?.DeclaringType?.FullName ?? "";
                if (!className.startsWith("System.Reflection.") &&
                  !className.startsWith("utilitaire.ConnectionProxy"))
                {
                    if (!className.toLowerCase().contains("utildb") && !className.toLowerCase().contains("cgenutil"))
                    {
                        return className + "." + method?.Name + "(" + element.GetFileName() + ":" + element.GetFileLineNumber() + ")";
                    }
                }
            }
            return "Lieu d'ouverture inconnu";
        }
    }
}
