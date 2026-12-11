using System;

namespace affichage
{
    /// <summary>enum Java avec champs : classe a instances statiques.</summary>
    public sealed class DashboardPeriod
    {
        public static readonly DashboardPeriod JOUR = new DashboardPeriod("JOUR", 0, "jour", "Par jour");
        public static readonly DashboardPeriod SEMAINE = new DashboardPeriod("SEMAINE", 1, "semaine", "Par semaine");
        public static readonly DashboardPeriod MOIS = new DashboardPeriod("MOIS", 2, "mois", "Par mois");
        public static readonly DashboardPeriod ANNEE = new DashboardPeriod("ANNEE", 3, "annee", "Par ann&eacute;e");

        private readonly string _name;
        private readonly int _ordinal;
        private readonly string value;
        private readonly string label;

        private DashboardPeriod(string name, int ordinal, string value, string label)
        {
            this._name = name;
            this._ordinal = ordinal;
            this.value = value;
            this.label = label;
        }

        public string getValue()
        {
            return this.value;
        }

        public string getLabel()
        {
            return this.label;
        }

        public string name() { return _name; }
        public int ordinal() { return _ordinal; }

        public static DashboardPeriod[] values()
        {
            return new[] { JOUR, SEMAINE, MOIS, ANNEE };
        }

        public static DashboardPeriod valueOf(string name)
        {
            if (name == null) throw new NullReferenceException("Name is null");
            foreach (DashboardPeriod t in values()) if (t._name == name) return t;
            throw new JavaCompat.IllegalArgumentException("No enum constant affichage.DashboardPeriod." + name);
        }

        public override string ToString() { return _name; }
    }
}
