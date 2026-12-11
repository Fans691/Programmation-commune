using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace JavaCompat
{
    /// <summary>java.nio.file.Path</summary>
    public sealed class JPath
    {
        private readonly string chemin;
        public JPath(string chemin) { this.chemin = chemin; }
        public JPath getFileName() { return new JPath(System.IO.Path.GetFileName(chemin.TrimEnd('/', '\\'))); }
        public JPath getParent() { string p = System.IO.Path.GetDirectoryName(chemin); return p == null ? null : new JPath(p); }
        public JPath resolve(string autre) { return new JPath(System.IO.Path.Combine(chemin, autre)); }
        public JPath resolve(JPath autre) { return resolve(autre.chemin); }
        public JPath relativize(JPath autre) { return new JPath(System.IO.Path.GetRelativePath(chemin, autre.chemin)); }
        public JPath toAbsolutePath() { return new JPath(System.IO.Path.GetFullPath(chemin)); }
        public JPath normalize() { return new JPath(System.IO.Path.GetFullPath(chemin)); }
        public JFile toFile() { return new JFile(chemin); }
        public bool startsWith(string p) { return chemin.StartsWith(p, StringComparison.Ordinal); }
        public bool endsWith(string p) { return chemin.EndsWith(p, StringComparison.Ordinal); }
        public override string ToString() { return chemin; }
        public string toString() { return chemin; }
        public override bool Equals(object o) { return o is JPath p && p.chemin == chemin; }
        public override int GetHashCode() { return chemin.GetHashCode(); }
    }

    /// <summary>java.nio.file.Paths</summary>
    public static class Paths
    {
        public static JPath get(string premier, params string[] suite)
        {
            string c = premier;
            if (suite != null) foreach (string s in suite) c = System.IO.Path.Combine(c, s);
            return new JPath(c);
        }
    }

    /// <summary>java.nio.file.StandardCopyOption</summary>
    public enum StandardCopyOption { REPLACE_EXISTING, COPY_ATTRIBUTES, ATOMIC_MOVE }

    /// <summary>java.nio.file.Files</summary>
    public static class Files
    {
        public static byte[] readAllBytes(JPath p) { return File.ReadAllBytes(p.ToString()); }
        public static List<string> readAllLines(JPath p) { return File.ReadAllLines(p.ToString(), Encoding.UTF8).ToList(); }
        public static string readString(JPath p) { return File.ReadAllText(p.ToString(), Encoding.UTF8); }
        public static JPath write(JPath p, byte[] b, params object[] options) { File.WriteAllBytes(p.ToString(), b); return p; }
        public static bool exists(JPath p, params object[] options) { return File.Exists(p.ToString()) || Directory.Exists(p.ToString()); }
        public static bool isDirectory(JPath p, params object[] options) { return Directory.Exists(p.ToString()); }
        public static bool isRegularFile(JPath p, params object[] options) { return File.Exists(p.ToString()); }
        public static JPath createDirectories(JPath p, params object[] attrs) { Directory.CreateDirectory(p.ToString()); return p; }
        public static void delete(JPath p) { if (Directory.Exists(p.ToString())) Directory.Delete(p.ToString()); else File.Delete(p.ToString()); }
        public static bool deleteIfExists(JPath p) { if (!exists(p)) return false; delete(p); return true; }
        public static long size(JPath p) { return new FileInfo(p.ToString()).Length; }

        public static JPath copy(JPath source, JPath cible, params object[] options)
        {
            bool remplacer = options != null && options.Any(o => o is StandardCopyOption c && c == StandardCopyOption.REPLACE_EXISTING);
            if (Directory.Exists(source.ToString())) { Directory.CreateDirectory(cible.ToString()); return cible; }
            if (!remplacer && File.Exists(cible.ToString())) throw new IOException("FileAlreadyExistsException: " + cible);
            File.Copy(source.ToString(), cible.ToString(), remplacer);
            return cible;
        }

        public static long copy(Stream source, JPath cible, params object[] options)
        {
            using (var f = new FileStream(cible.ToString(), FileMode.Create)) { long avant = f.Position; source.CopyTo(f); return f.Position - avant; }
        }

        /// <summary>Files.walk : le repertoire puis tout son contenu (parcours en profondeur).</summary>
        public static IEnumerable<JPath> walk(JPath racine, params object[] options)
        {
            var res = new List<JPath> { racine };
            if (Directory.Exists(racine.ToString()))
                res.AddRange(Directory.EnumerateFileSystemEntries(racine.ToString(), "*", SearchOption.AllDirectories).Select(x => new JPath(x)));
            return res;
        }
    }

    /// <summary>java.lang.InterruptedException</summary>
    public class InterruptedException : Exception
    {
        public InterruptedException() : base() { }
        public InterruptedException(string message) : base(message) { }
    }

    /// <summary>java.lang.ProcessBuilder</summary>
    public class ProcessBuilder
    {
        private List<string> commande;
        private JFile repertoire;
        private bool fusionErreurs;

        public ProcessBuilder(params string[] commande) { this.commande = new List<string>(commande ?? new string[0]); }
        public ProcessBuilder(List<string> commande) { this.commande = commande; }
        public virtual List<string> command() { return commande; }
        public virtual ProcessBuilder command(params string[] c) { commande = new List<string>(c); return this; }
        public virtual ProcessBuilder directory(JFile d) { repertoire = d; return this; }
        public virtual JFile directory() { return repertoire; }
        public virtual ProcessBuilder redirectErrorStream(bool b) { fusionErreurs = b; return this; }

        public virtual JProcess start()
        {
            if (commande == null || commande.Count == 0) throw new IndexOutOfBoundsException("Index 0 out of bounds for length 0");
            var psi = new ProcessStartInfo(commande[0]) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true };
            foreach (string a in commande.Skip(1)) psi.ArgumentList.Add(a);
            if (repertoire != null) psi.WorkingDirectory = repertoire.getPath();
            return new JProcess(Process.Start(psi), fusionErreurs);
        }
    }

    /// <summary>java.lang.Process (sortie standard fusionnee avec l'erreur si redirectErrorStream(true)).</summary>
    public class JProcess
    {
        private readonly Process p;
        private readonly MemoryStream sortie = new MemoryStream();
        private readonly MemoryStream erreurs = new MemoryStream();
        private readonly System.Threading.Tasks.Task lecture;

        internal JProcess(Process p, bool fusion)
        {
            this.p = p;
            var t1 = p.StandardOutput.BaseStream.CopyToAsync(sortie);
            var t2 = p.StandardError.BaseStream.CopyToAsync(fusion ? (Stream)sortie : erreurs);
            lecture = System.Threading.Tasks.Task.WhenAll(t1, t2);
        }

        public virtual Stream getInputStream() { lecture.Wait(); return new MemoryStream(sortie.ToArray(), false); }
        public virtual Stream getErrorStream() { lecture.Wait(); return new MemoryStream(erreurs.ToArray(), false); }
        public virtual Stream getOutputStream() { return p.StandardInput.BaseStream; }
        public virtual int waitFor() { p.WaitForExit(); lecture.Wait(); return p.ExitCode; }
        public virtual int exitValue() { if (!p.HasExited) throw new IllegalStateException("process hasn't exited"); return p.ExitCode; }
        public virtual void destroy() { try { p.Kill(true); } catch (Exception) { } }
        public virtual bool isAlive() { return !p.HasExited; }
    }
}
