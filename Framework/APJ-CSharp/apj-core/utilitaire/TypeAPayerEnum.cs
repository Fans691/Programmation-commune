namespace utilitaire
{
    /// <summary>enum Java avec champs : classe a instances statiques.</summary>
    public sealed class TypeAPayerEnum
    {
        public static readonly TypeAPayerEnum ECOLAGE = new TypeAPayerEnum("ECOLAGE", "TAP1", 1610000.0D);
        public static readonly TypeAPayerEnum INSCRIPTION = new TypeAPayerEnum("INSCRIPTION", "TAP2", 145000.0D);
        public static readonly TypeAPayerEnum ASSURANCE = new TypeAPayerEnum("ASSURANCE", "TAP3", 20000.0D);

        private readonly string name;
        private readonly string _id;
        private readonly double _montant;

        private TypeAPayerEnum(string name, string id, double montant)
        {
            this.name = name;
            this._id = id;
            this._montant = montant;
        }

        public string id()
        {
            return this._id;
        }

        public double montant()
        {
            return this._montant;
        }

        public static TypeAPayerEnum[] values() { return new[] { ECOLAGE, INSCRIPTION, ASSURANCE }; }
        public override string ToString() { return name; }
    }
}
