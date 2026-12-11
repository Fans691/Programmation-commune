using System;
using System.IO;
using JavaCompat;

namespace utilitaire
{
    public class UtilUpload
    {
        public string fileUploadWithDesiredFilePathAndName(HttpServletRequest request, HttpServletResponse response, string fileName_p, string redir)
        {
            Stream inputStream = null;
            FileStream outputStream = null;
            string fullName = "";
            string newFileName = "";
            bool efaNandalo = false;
            try
            {
                foreach (Part part in request.getParts())
                {
                    if (!efaNandalo)
                    {
                        inputStream = request.getPart(part.getName()).getInputStream();
                        int i = (int)inputStream.Length;
                        byte[] b = new byte[i];
                        inputStream.Read(b, 0, i);
                        string fileName = "";
                        string partHeader = part.getHeader("content-disposition");
                        foreach (string temp in part.getHeader("content-disposition").split(";"))
                        {
                            if (temp.trim().startsWith("filename"))
                            {
                                fileName = temp.substring(temp.indexOf('=') + 1).trim().replace("", "");
                            }
                        }
                        if (fileName_p != null && !fileName_p.isEmpty())
                        {
                            string extension = fileName.substring(fileName.indexOf(".")).replace("\"", "");
                            newFileName = (fileName_p + extension).replace("\"", "");
                        }
                        else
                        {
                            newFileName = fileName.replace("\"", "");
                        }
                        string uploadDir = bean.Constante.uploadDirLocation;
                        fullName = uploadDir + "/" + newFileName;
                        outputStream = new FileStream(fullName, FileMode.Create);
                        outputStream.Write(b, 0, b.Length);
                        inputStream.Close();
                    }
                    efaNandalo = true;
                    Console.WriteLine("File Uploaded successfully in " + fullName);
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
            }
            finally
            {
                if (inputStream != null)
                    try { inputStream.Close(); } catch (Exception e) { e.printStackTrace(); }
                if (outputStream != null)
                    try { outputStream.Close(); } catch (Exception e) { e.printStackTrace(); }
                if (redir != null && !redir.isEmpty())
                {
                    response.sendRedirect(redir);
                }
            }
            return newFileName;
        }

        public static string getImagePathServ(string urlImage)
        {
            return bean.Constante.uploadedDir + "/" + urlImage;
        }
    }
}
