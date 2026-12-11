using System;

namespace chatbot
{
    /// <summary>
    /// @Retention(RUNTIME) @Target(TYPE) @interface AiTabDesc { String value() default ""; }
    /// Utilisation : [AiTabDesc("description")] sur une classe.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface | AttributeTargets.Enum, AllowMultiple = false, Inherited = true)]
    public class AiTabDesc : Attribute
    {
        private readonly string _value;

        public AiTabDesc() : this("")
        {
        }

        public AiTabDesc(string value)
        {
            _value = value;
        }

        public string value()
        {
            return _value;
        }
    }
}
