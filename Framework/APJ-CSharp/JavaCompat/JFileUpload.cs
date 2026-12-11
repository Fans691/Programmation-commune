using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace JavaCompat
{
    /// <summary>org.apache.commons.fileupload.FileUploadException</summary>
    public class FileUploadException : Exception
    {
        public FileUploadException() : base() { }
        public FileUploadException(string message) : base(message) { }
        public FileUploadException(string message, Exception cause) : base(message, cause) { }
    }

    /// <summary>org.apache.commons.fileupload.FileItem</summary>
    public interface FileItem
    {
        Stream getInputStream();
        string getContentType();
        string getName();
        bool isInMemory();
        long getSize();
        sbyte[] get();
        string getString(string encoding);
        string getString();
        void write(JFile file);
        void delete();
        string getFieldName();
        void setFieldName(string name);
        bool isFormField();
        void setFormField(bool state);
    }

    /// <summary>org.apache.commons.fileupload.FileItemFactory</summary>
    public interface FileItemFactory
    {
        FileItem createItem(string fieldName, string contentType, bool isFormField, string fileName);
    }

    /// <summary>org.apache.commons.fileupload.disk.DiskFileItem : contenu garde en memoire.</summary>
    public class DiskFileItem : FileItem
    {
        public const string DEFAULT_CHARSET = "ISO-8859-1";

        private string fieldName;
        private readonly string contentType;
        private bool formField;
        private readonly string fileName;
        private byte[] contenu = new byte[0];

        public DiskFileItem(string fieldName, string contentType, bool isFormField, string fileName, int sizeThreshold, JFile repository)
        {
            this.fieldName = fieldName;
            this.contentType = contentType;
            this.formField = isFormField;
            this.fileName = fileName;
        }

        internal void setContenu(byte[] b) { contenu = b ?? new byte[0]; }

        public virtual Stream getInputStream() { return new MemoryStream(contenu, false); }
        public virtual string getContentType() { return contentType; }
        public virtual string getName() { return fileName; }
        public virtual bool isInMemory() { return true; }
        public virtual long getSize() { return contenu.Length; }
        public virtual sbyte[] get() { return (sbyte[])(Array)contenu.Clone(); }

        public virtual string getString(string encoding)
        {
            return JCharset.forName(encoding).GetString(contenu);
        }

        public virtual string getString()
        {
            string charset = DEFAULT_CHARSET;
            if (contentType != null)
            {
                int idx = contentType.IndexOf("charset=", StringComparison.OrdinalIgnoreCase);
                if (idx >= 0) charset = contentType.Substring(idx + 8).Trim().Trim('"');
            }
            try { return getString(charset); }
            catch (Exception) { return Encoding.Latin1.GetString(contenu); }
        }

        public virtual void write(JFile file)
        {
            File.WriteAllBytes(file.getPath(), contenu);
        }

        public virtual void delete() { contenu = new byte[0]; }
        public virtual string getFieldName() { return fieldName; }
        public virtual void setFieldName(string name) { fieldName = name; }
        public virtual bool isFormField() { return formField; }
        public virtual void setFormField(bool state) { formField = state; }
        public override string ToString() { return "name=" + fileName + ", StoreLocation=memory, size=" + getSize() + " bytes, isFormField=" + JString.valueOf(formField) + ", FieldName=" + fieldName; }
    }

    /// <summary>org.apache.commons.fileupload.disk.DiskFileItemFactory</summary>
    public class DiskFileItemFactory : FileItemFactory
    {
        public const int DEFAULT_SIZE_THRESHOLD = 10240;
        private int sizeThreshold = DEFAULT_SIZE_THRESHOLD;
        private JFile repository;

        public DiskFileItemFactory() { }
        public DiskFileItemFactory(int sizeThreshold, JFile repository) { this.sizeThreshold = sizeThreshold; this.repository = repository; }

        public virtual void setSizeThreshold(int sizeThreshold) { this.sizeThreshold = sizeThreshold; }
        public virtual int getSizeThreshold() { return sizeThreshold; }
        public virtual void setRepository(JFile repository) { this.repository = repository; }
        public virtual JFile getRepository() { return repository; }

        public virtual FileItem createItem(string fieldName, string contentType, bool isFormField, string fileName)
        {
            return new DiskFileItem(fieldName, contentType, isFormField, fileName, sizeThreshold, repository);
        }
    }

    /// <summary>org.apache.commons.fileupload.servlet.ServletFileUpload (lit le formulaire multipart ASP.NET Core).</summary>
    public class ServletFileUpload
    {
        private FileItemFactory factory;
        private long sizeMax = -1L;
        private long fileSizeMax = -1L;
        private string headerEncoding;

        public ServletFileUpload() { }
        public ServletFileUpload(FileItemFactory fileItemFactory) { this.factory = fileItemFactory; }

        public static bool isMultipartContent(HttpServletRequest request)
        {
            if (!"post".Equals(request.getMethod(), StringComparison.OrdinalIgnoreCase)) return false;
            string ct = request.getContentType();
            return ct != null && ct.ToLowerInvariant().StartsWith("multipart/");
        }

        public virtual void setFileItemFactory(FileItemFactory f) { factory = f; }
        public virtual FileItemFactory getFileItemFactory() { return factory; }
        public virtual void setSizeMax(long s) { sizeMax = s; }
        public virtual long getSizeMax() { return sizeMax; }
        public virtual void setFileSizeMax(long s) { fileSizeMax = s; }
        public virtual long getFileSizeMax() { return fileSizeMax; }
        public virtual void setHeaderEncoding(string e) { headerEncoding = e; }
        public virtual string getHeaderEncoding() { return headerEncoding; }

        public virtual List<FileItem> parseRequest(HttpServletRequest request)
        {
            if (factory == null) throw new NullReferenceException("No FileItemFactory has been set.");
            var items = new List<FileItem>();
            long total = 0;
            try
            {
                foreach (Part p in request.getParts())
                {
                    bool formField = p.getSubmittedFileName() == null;
                    FileItem item = factory.createItem(p.getName(), p.getContentType(), formField, p.getSubmittedFileName());
                    byte[] b;
                    using (var s = p.getInputStream())
                    using (var ms = new MemoryStream())
                    {
                        s.CopyTo(ms);
                        b = ms.ToArray();
                    }
                    if (fileSizeMax >= 0 && b.Length > fileSizeMax) throw new FileUploadException("The field " + p.getName() + " exceeds its maximum permitted size of " + fileSizeMax + " bytes.");
                    total += b.Length;
                    if (sizeMax >= 0 && total > sizeMax) throw new FileUploadException("the request was rejected because its size exceeds the configured maximum (" + sizeMax + ")");
                    if (item is DiskFileItem d) d.setContenu(b);
                    items.Add(item);
                }
            }
            catch (FileUploadException) { throw; }
            catch (Exception e) { throw new FileUploadException(e.Message, e); }
            return items;
        }
    }
}
