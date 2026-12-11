namespace utilitaire
{
    /// <summary>enum Java avec champs : classe a instances statiques.</summary>
    public sealed class CaisseEnum
    {
        public static readonly CaisseEnum CAISSEITU = new CaisseEnum("CAISSEITU", "CE000541", "Caisse ITU");
        public static readonly CaisseEnum EFFETARECEVOIR = new CaisseEnum("EFFETARECEVOIR", "CE000112", "EffetARecevoir");

        private readonly string name;
        private readonly string _idcaisse;
        private readonly string _desccaisse;

        private CaisseEnum(string name, string idcaisse, string desccaisse)
        {
            this.name = name;
            this._idcaisse = idcaisse;
            this._desccaisse = desccaisse;
        }

        public string idcaisse()
        {
            return this._idcaisse;
        }

        public string desccaisse()
        {
            return this._desccaisse;
        }

        public static CaisseEnum[] values() { return new[] { CAISSEITU, EFFETARECEVOIR }; }
        public override string ToString() { return name; }
    }
}
