using System;
using System.IO;

namespace JavaCompat
{
    // Hierarchie d'exceptions Java utilisee par le framework.
    public class RuntimeException : Exception
    {
        public RuntimeException() { }
        public RuntimeException(string message) : base(message) { }
        public RuntimeException(string message, Exception cause) : base(message, cause) { }
        public RuntimeException(Exception cause) : base(cause?.ToString(), cause) { }
    }

    public class IllegalArgumentException : ArgumentException
    {
        public IllegalArgumentException() { }
        public IllegalArgumentException(string message) : base(message) { }
        public IllegalArgumentException(string message, Exception cause) : base(message, cause) { }
    }

    public class IllegalStateException : InvalidOperationException
    {
        public IllegalStateException() { }
        public IllegalStateException(string message) : base(message) { }
        public IllegalStateException(string message, Exception cause) : base(message, cause) { }
    }

    public class NumberFormatException : IllegalArgumentException
    {
        public NumberFormatException() { }
        public NumberFormatException(string message) : base(message) { }
        public static NumberFormatException forInputString(string s) { return new NumberFormatException("For input string: \"" + s + "\""); }
    }

    public class StringIndexOutOfBoundsException : IndexOutOfBoundsException
    {
        public StringIndexOutOfBoundsException() { }
        public StringIndexOutOfBoundsException(string message) : base(message) { }
    }

    public class ArrayIndexOutOfBoundsException : IndexOutOfBoundsException
    {
        public ArrayIndexOutOfBoundsException() { }
        public ArrayIndexOutOfBoundsException(string message) : base(message) { }
    }

    public class NoSuchElementException : InvalidOperationException
    {
        public NoSuchElementException() { }
        public NoSuchElementException(string message) : base(message) { }
    }

    public class ClassNotFoundException : Exception
    {
        public ClassNotFoundException() { }
        public ClassNotFoundException(string message) : base(message) { }
    }

    public class NoSuchMethodException : Exception
    {
        public NoSuchMethodException() { }
        public NoSuchMethodException(string message) : base(message) { }
    }

    public class NoSuchFieldException : Exception
    {
        public NoSuchFieldException() { }
        public NoSuchFieldException(string message) : base(message) { }
    }

    public class InstantiationException : Exception
    {
        public InstantiationException() { }
        public InstantiationException(string message) : base(message) { }
    }

    public class IllegalAccessException : Exception
    {
        public IllegalAccessException() { }
        public IllegalAccessException(string message) : base(message) { }
    }

    public class InvocationTargetException : Exception
    {
        public InvocationTargetException(Exception target) : base(target?.Message, target) { }
        public Exception getTargetException() { return InnerException; }
        public Exception getCause() { return InnerException; }
    }

    public class ParseException : Exception
    {
        private readonly int errorOffset;
        public ParseException(string message, int errorOffset) : base(message) { this.errorOffset = errorOffset; }
        public int getErrorOffset() { return errorOffset; }
    }

    public class CloneNotSupportedException : Exception
    {
        public CloneNotSupportedException() { }
        public CloneNotSupportedException(string message) : base(message) { }
    }

    public class UnsupportedOperationException : NotSupportedException
    {
        public UnsupportedOperationException() { }
        public UnsupportedOperationException(string message) : base(message) { }
    }

    public class NamingException : Exception
    {
        public NamingException() { }
        public NamingException(string message) : base(message) { }
    }

    public class ServletException : Exception
    {
        public ServletException() { }
        public ServletException(string message) : base(message) { }
        public ServletException(string message, Exception cause) : base(message, cause) { }
        public ServletException(Exception cause) : base(cause?.Message, cause) { }
    }

    public class UnsupportedEncodingException : IOException
    {
        public UnsupportedEncodingException() { }
        public UnsupportedEncodingException(string message) : base(message) { }
    }

    public class FileNotFoundException : IOException
    {
        public FileNotFoundException() { }
        public FileNotFoundException(string message) : base(message) { }
    }

    public class MessagingException : Exception
    {
        public MessagingException() { }
        public MessagingException(string message) : base(message) { }
        public MessagingException(string message, Exception cause) : base(message, cause) { }
    }

    public class JSONException : RuntimeException
    {
        public JSONException(string message) : base(message) { }
        public JSONException(string message, Exception cause) : base(message, cause) { }
    }

    public static class ExceptionExtensions
    {
        /// <summary>Throwable.printStackTrace()</summary>
        public static void printStackTrace(this Exception e)
        {
            Console.Error.WriteLine(e.ToString());
        }

        /// <summary>Throwable.getMessage() : null si aucun message n'a ete fourni.</summary>
        public static string getMessage(this Exception e)
        {
            return e.Message;
        }

        public static string getLocalizedMessage(this Exception e) { return e.Message; }

        public static Exception getCause(this Exception e) { return e.InnerException; }

        public static string toString(this Exception e)
        {
            string msg = e.Message;
            return e.GetType().FullName + (msg != null ? ": " + msg : "");
        }
    }
}

namespace JavaCompat
{
    /// <summary>java.lang.IndexOutOfBoundsException (IndexOutOfRangeException .NET est scellee).</summary>
    public class IndexOutOfBoundsException : Exception
    {
        public IndexOutOfBoundsException() { }
        public IndexOutOfBoundsException(string message) : base(message) { }
    }
}
