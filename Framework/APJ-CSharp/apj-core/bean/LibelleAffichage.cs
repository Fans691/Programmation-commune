using System;

namespace bean
{
    /// <summary>
    /// @Retention(RUNTIME) @Target(FIELD) @interface LibelleAffichage { String value(); }
    /// Utilisation : [LibelleAffichage("Libelle")] sur un champ du bean.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class LibelleAffichage : Attribute
    {
        private readonly string _value;

        public LibelleAffichage(string value)
        {
            _value = value;
        }

        public string value()
        {
            return _value;
        }
    }
}
