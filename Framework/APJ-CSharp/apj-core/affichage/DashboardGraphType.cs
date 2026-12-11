using System;

namespace affichage
{
    /// <summary>enum Java avec champ : classe a instances statiques.</summary>
    public sealed class DashboardGraphType
    {
        public static readonly DashboardGraphType BAR = new DashboardGraphType("BAR", 0, "bar");
        public static readonly DashboardGraphType STACKED_BAR = new DashboardGraphType("STACKED_BAR", 1, "bar");
        public static readonly DashboardGraphType LINE = new DashboardGraphType("LINE", 2, "line");
        public static readonly DashboardGraphType PIE = new DashboardGraphType("PIE", 3, "pie");
        public static readonly DashboardGraphType DOUGHNUT = new DashboardGraphType("DOUGHNUT", 4, "doughnut");
        public static readonly DashboardGraphType UNDEFINED = new DashboardGraphType("UNDEFINED", 5, "");
        public static readonly DashboardGraphType CARD = new DashboardGraphType("CARD", 6, "card");
        public static readonly DashboardGraphType KPI = new DashboardGraphType("KPI", 7, "kpi");

        private readonly string _name;
        private readonly int _ordinal;
        private readonly string val;

        private DashboardGraphType(string name, int ordinal, string val)
        {
            this._name = name;
            this._ordinal = ordinal;
            this.val = val;
        }

        public string getVal()
        {
            return this.val;
        }

        public string name() { return _name; }
        public int ordinal() { return _ordinal; }

        public static DashboardGraphType[] values()
        {
            return new[] { BAR, STACKED_BAR, LINE, PIE, DOUGHNUT, UNDEFINED, CARD, KPI };
        }

        public static DashboardGraphType valueOf(string name)
        {
            if (name == null) throw new NullReferenceException("Name is null");
            foreach (DashboardGraphType t in values()) if (t._name == name) return t;
            throw new JavaCompat.IllegalArgumentException("No enum constant affichage.DashboardGraphType." + name);
        }

        public override string ToString() { return _name; }
    }
}
