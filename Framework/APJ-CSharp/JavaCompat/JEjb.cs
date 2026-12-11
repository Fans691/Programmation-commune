using System;

namespace JavaCompat
{
    /// <summary>javax.ejb.CreateException</summary>
    public class CreateException : Exception
    {
        public CreateException() : base() { }
        public CreateException(string message) : base(message) { }
    }

    /// <summary>javax.ejb.RemoveException</summary>
    public class RemoveException : Exception
    {
        public RemoveException() : base() { }
        public RemoveException(string message) : base(message) { }
    }

    /// <summary>java.rmi.RemoteException</summary>
    public class RemoteException : Exception
    {
        public RemoteException() : base() { }
        public RemoteException(string message) : base(message) { }
        public RemoteException(string message, Exception cause) : base(message, cause) { }
    }

    /// <summary>javax.ejb.EJBObject (marqueur ; pas de conteneur EJB en .NET).</summary>
    public interface EJBObject
    {
    }

    /// <summary>javax.ejb.SessionContext (conteneur EJB absent : objet vide).</summary>
    public interface SessionContext
    {
    }

    /// <summary>javax.ejb.SessionBean</summary>
    public interface SessionBean
    {
        void ejbActivate();
        void ejbPassivate();
        void ejbRemove();
        void setSessionContext(SessionContext sessionContext);
    }

    /// <summary>@Stateless</summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class StatelessAttribute : Attribute
    {
        public string name { get; set; }
        public string mappedName { get; set; }
    }

    /// <summary>@Stateful</summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class StatefulAttribute : Attribute
    {
        public string name { get; set; }
        public string mappedName { get; set; }
    }

    /// <summary>@Remote</summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
    public sealed class RemoteAttribute : Attribute
    {
        public Type[] value { get; }
        public RemoteAttribute(params Type[] value) { this.value = value; }
    }

    /// <summary>@Local</summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
    public sealed class LocalAttribute : Attribute
    {
        public Type[] value { get; }
        public LocalAttribute(params Type[] value) { this.value = value; }
    }
}

namespace JavaCompat
{
    /// <summary>javax.ejb.ConcurrentAccessTimeoutException (EJB stateful occupe ; jamais levee hors conteneur EJB).</summary>
    public class ConcurrentAccessTimeoutException : Exception
    {
        public ConcurrentAccessTimeoutException() { }
        public ConcurrentAccessTimeoutException(string message) : base(message) { }
    }
}
