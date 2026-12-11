using System;
using System.IO;
using System.IO.Compression;
using JavaCompat;

namespace utilitaire
{
    public class UtilDownload
    {
        public static string[] getFolderNameFromFoldersPath(string[] foldersList)
        {
            string[] foldersName = new string[foldersList.Length];
            for (int i = 0; i < foldersList.Length; i++)
            {
                string path = foldersList[i];
                string pathRelativized = path.ToString().replace("\\", "/");
                string[] splitBySeparator = pathRelativized.split("/");
                foldersName[i] = splitBySeparator[splitBySeparator.Length - 1];
            }
            return foldersName;
        }

        public static FileInfo zipDirectories(string[] foldersList)
        {
            string[] foldersName = getFolderNameFromFoldersPath(foldersList);
            return zipDirectories(foldersList, foldersName);
        }

        public static FileInfo zipDirectories(string[] foldersList, string[] foldersName)
        {
            // File.createTempFile("tempZip", ".zip")
            string tempZipPath = Path.Combine(Path.GetTempPath(), "tempZip" + Guid.NewGuid().ToString("N") + ".zip");
            FileInfo tempZipFile = new FileInfo(tempZipPath);
            using (FileStream fos = new FileStream(tempZipPath, FileMode.Create))
            using (ZipArchive zos = new ZipArchive(fos, ZipArchiveMode.Create))
            {
                for (int i = 0; i < foldersList.Length; i++)
                {
                    string folderPath = foldersList[i];
                    string folderName = foldersName[i];
                    string sourceDir = folderPath;
                    addFolderToZip(sourceDir, sourceDir, zos, folderName);
                }
            }
            tempZipFile.Refresh();
            return tempZipFile;
        }

        public static void addFolderToZip(string rootDir, string sourceDir, ZipArchive zos, string folderName)
        {
            if (Directory.Exists(sourceDir) || File.Exists(sourceDir))
            {
                var files = File.Exists(sourceDir) ? new[] { sourceDir } : Directory.EnumerateFiles(sourceDir, "*", SearchOption.AllDirectories);
                foreach (var path in files)
                {
                    try
                    {
                        string relativePath = Path.GetRelativePath(rootDir, path);
                        ZipArchiveEntry zipEntry = zos.CreateEntry(folderName + "/" + relativePath.ToString().replace("\\", "/"));
                        using (Stream es = zipEntry.Open())
                        using (FileStream fs = File.OpenRead(path))
                        {
                            fs.CopyTo(es);
                        }
                    }
                    catch (IOException e)
                    {
                        e.printStackTrace();
                    }
                }
            }
        }
    }
}
