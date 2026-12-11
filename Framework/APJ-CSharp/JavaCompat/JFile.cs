using System;
using System.IO;
using System.Linq;

namespace JavaCompat
{
    /// <summary>java.io.File (chemin de fichier ou de repertoire).</summary>
    public class JFile : IComparable<JFile>
    {
        private readonly string path;

        public static readonly string separator = Path.DirectorySeparatorChar.ToString();
        public static readonly char separatorChar = Path.DirectorySeparatorChar;

        public JFile(string pathname)
        {
            if (pathname == null) throw new NullReferenceException();
            path = pathname;
        }
        public JFile(string parent, string child) { path = parent == null ? child : Path.Combine(parent, child); }
        public JFile(JFile parent, string child) { path = parent == null ? child : Path.Combine(parent.path, child); }

        public string getPath() { return path; }
        public string getName() { return Path.GetFileName(path.TrimEnd('/', '\\')); }
        public string getAbsolutePath() { return Path.GetFullPath(path); }
        public JFile getAbsoluteFile() { return new JFile(getAbsolutePath()); }
        public string getCanonicalPath() { return Path.GetFullPath(path); }
        public string getParent() { return Path.GetDirectoryName(path); }
        public JFile getParentFile() { var p = getParent(); return p == null ? null : new JFile(p); }
        public bool exists() { return File.Exists(path) || Directory.Exists(path); }
        public bool isDirectory() { return Directory.Exists(path); }
        public bool isFile() { return File.Exists(path); }
        public bool canRead() { return exists(); }
        public bool canWrite() { return exists(); }
        public long length() { return File.Exists(path) ? new FileInfo(path).Length : 0L; }
        public long lastModified() { return exists() ? new DateTimeOffset(File.GetLastWriteTimeUtc(path)).ToUnixTimeMilliseconds() : 0L; }

        public bool delete()
        {
            try
            {
                if (File.Exists(path)) { File.Delete(path); return true; }
                if (Directory.Exists(path))
                {
                    if (Directory.EnumerateFileSystemEntries(path).Any()) return false;
                    Directory.Delete(path); return true;
                }
            }
            catch (Exception) { }
            return false;
        }
        public void deleteOnExit() { }

        public bool mkdir()
        {
            if (exists()) return false;
            var parent = getParent();
            if (!string.IsNullOrEmpty(parent) && !Directory.Exists(parent)) return false;
            try { Directory.CreateDirectory(path); return true; } catch { return false; }
        }
        public bool mkdirs()
        {
            if (exists()) return false;
            try { Directory.CreateDirectory(path); return true; } catch { return false; }
        }
        public bool createNewFile()
        {
            if (exists()) return false;
            using (File.Create(path)) { }
            return true;
        }
        public bool renameTo(JFile dest)
        {
            try
            {
                if (File.Exists(path)) File.Move(path, dest.path);
                else if (Directory.Exists(path)) Directory.Move(path, dest.path);
                else return false;
                return true;
            }
            catch { return false; }
        }

        /// <summary>listFiles() : null si ce n'est pas un repertoire (comme Java).</summary>
        public JFile[] listFiles()
        {
            if (!Directory.Exists(path)) return null;
            return Directory.EnumerateFileSystemEntries(path).Select(p => new JFile(p)).ToArray();
        }
        public string[] list()
        {
            if (!Directory.Exists(path)) return null;
            return Directory.EnumerateFileSystemEntries(path).Select(Path.GetFileName).ToArray();
        }

        public static JFile createTempFile(string prefix, string suffix)
        {
            string p = Path.Combine(Path.GetTempPath(), prefix + Guid.NewGuid().ToString("N") + (suffix ?? ".tmp"));
            using (File.Create(p)) { }
            return new JFile(p);
        }
        public static JFile createTempFile(string prefix, string suffix, JFile directory)
        {
            string dir = directory == null ? Path.GetTempPath() : directory.path;
            string p = Path.Combine(dir, prefix + Guid.NewGuid().ToString("N") + (suffix ?? ".tmp"));
            using (File.Create(p)) { }
            return new JFile(p);
        }

        public string toPath() { return path; }
        public int compareTo(JFile o) { return string.CompareOrdinal(path, o.path); }
        public int CompareTo(JFile o) { return compareTo(o); }
        public override bool Equals(object obj) { return obj is JFile f && f.path == path; }
        public override int GetHashCode() { return path.GetHashCode(); }
        public override string ToString() { return path; }
        public string toString() { return path; }
    }
}
