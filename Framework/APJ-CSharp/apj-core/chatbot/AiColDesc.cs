using System;

namespace chatbot
{
    /// <summary>
    /// @Retention(RUNTIME) @Target(FIELD) @interface AiColDesc { String value() default ""; }
    /// Utilisation : [AiColDesc("description")] sur un champ.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class AiColDesc : Attribute
    {
        private readonly string _value;

        public AiColDesc() : this("")
        {
        }

        public AiColDesc(string value)
        {
            _value = value;
        }

        public string value()
        {
            return _value;
        }
    }
}
