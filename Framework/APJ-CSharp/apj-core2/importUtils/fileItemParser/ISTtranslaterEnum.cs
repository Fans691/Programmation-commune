using System;
using importUtils.inputStreamTranslater;
using importUtils.inputStreamTranslater.imp;

namespace importUtils.fileItemParser
{
    /// <summary>enum Java avec champs : classe a instances statiques.</summary>
    public sealed class ISTtranslaterEnum
    {
        public static readonly ISTtranslaterEnum XLS = new ISTtranslaterEnum("XLS", 0, "xls", (InputStreamTranslater)new XlsTranslater());
        public static readonly ISTtranslaterEnum XLSX = new ISTtranslaterEnum("XLSX", 1, "xlsx", (InputStreamTranslater)new XlsTranslater());

        private readonly string _name;
        private readonly int _ordinal;
        private readonly string _type;
        private readonly InputStreamTranslater _parser;

        private ISTtranslaterEnum(string name, int ordinal, string type, InputStreamTranslater parser)
        {
            this._name = name;
            this._ordinal = ordinal;
            this._type = type;
            this._parser = parser;
        }

        public InputStreamTranslater parser()
        {
            return this._parser;
        }

        public string type()
        {
            return this._type;
        }

        public string name() { return _name; }
        public int ordinal() { return _ordinal; }

        public static ISTtranslaterEnum[] values() { return new[] { XLS, XLSX }; }

        public static ISTtranslaterEnum valueOf(string name)
        {
            if (name == null) throw new NullReferenceException("Name is null");
            foreach (ISTtranslaterEnum e in values()) if (e._name == name) return e;
            throw new JavaCompat.IllegalArgumentException("No enum constant importUtils.fileItemParser.ISTtranslaterEnum." + name);
        }

        public override string ToString() { return _name; }
    }
}
