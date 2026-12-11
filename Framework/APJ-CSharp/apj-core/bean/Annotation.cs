using System;

namespace bean
{
    /// <summary>@interface Annotation { String libelle(); }</summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = true)]
    public class Annotation : Attribute
    {
        private readonly string _libelle;

        /// <summary>Forme nommee Java @Annotation(libelle = "...") : ecrite [Annotation("...")] en C#.</summary>

        public Annotation(string libelle)
        {
            _libelle = libelle;
        }

        public string libelle()
        {
            return _libelle;
        }
    }
}
