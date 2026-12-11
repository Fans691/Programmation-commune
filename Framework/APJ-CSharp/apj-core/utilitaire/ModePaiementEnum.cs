namespace utilitaire
{
    /// <summary>enum Java avec champs : classe a instances statiques.</summary>
    public sealed class ModePaiementEnum
    {
        public static readonly ModePaiementEnum CHEQUE = new ModePaiementEnum("CHEQUE", "pay02", "Cheque");
        public static readonly ModePaiementEnum ESPECE = new ModePaiementEnum("ESPECE", "pay01", "Espece");

        private readonly string name;
        private readonly string _id;
        private readonly string _val;

        private ModePaiementEnum(string name, string id, string val)
        {
            this.name = name;
            this._id = id;
            this._val = val;
        }

        public string id()
        {
            return this._id;
        }

        public string val()
        {
            return this._val;
        }

        public static ModePaiementEnum[] values() { return new[] { CHEQUE, ESPECE }; }
        public override string ToString() { return name; }
    }
}
