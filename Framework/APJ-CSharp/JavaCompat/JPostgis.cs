using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace JavaCompat
{
    /// <summary>
    /// Equivalents minimaux des classes org.postgis (PGgeometry, Point, LineString, Polygon, LinearRing),
    /// a partir du texte WKT / EWKT ("SRID=4326;POINT(47.5 -18.9)").
    /// </summary>
    public abstract class Geometry
    {
        protected int srid;
        public int getSrid() { return srid; }
        public void setSrid(int s) { srid = s; }
        public abstract string getTypeString();
        protected abstract string Body();

        public override string ToString()
        {
            return (srid > 0 ? "SRID=" + srid + ";" : "") + getTypeString() + Body();
        }
        public string getValue() { return ToString(); }

        internal static string StripSrid(string wkt, out int srid)
        {
            srid = 0;
            string s = wkt.Trim();
            if (s.StartsWith("SRID=", StringComparison.OrdinalIgnoreCase))
            {
                int semi = s.IndexOf(';');
                srid = int.Parse(s.Substring(5, semi - 5), CultureInfo.InvariantCulture);
                s = s.Substring(semi + 1).Trim();
            }
            return s;
        }

        internal static string Inner(string s, string type)
        {
            if (!s.StartsWith(type, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Geometrie " + type + " attendue : " + s);
            int open = s.IndexOf('(');
            int close = s.LastIndexOf(')');
            return s.Substring(open + 1, close - open - 1).Trim();
        }

        internal static Point[] ParsePoints(string coords)
        {
            return coords.Split(',').Select(p => Point.FromCoords(p.Trim().Trim('(', ')'))).ToArray();
        }

        public static Geometry geomFromString(string value)
        {
            string s = StripSrid(value, out _).ToUpperInvariant();
            if (s.StartsWith("POINT")) return new Point(value);
            if (s.StartsWith("LINESTRING")) return new LineString(value);
            if (s.StartsWith("POLYGON")) return new Polygon(value);
            throw new ArgumentException("Type de geometrie non supporte : " + value);
        }
    }

    public class Point : Geometry
    {
        public double x, y, z;
        public int dimension = 2;

        public Point() { }
        public Point(double x, double y) { this.x = x; this.y = y; }
        public Point(double x, double y, double z) { this.x = x; this.y = y; this.z = z; dimension = 3; }
        public Point(string value)
        {
            string s = StripSrid(value, out srid);
            string inner = Inner(s, "POINT");
            var p = FromCoords(inner);
            x = p.x; y = p.y; z = p.z; dimension = p.dimension;
        }

        internal static Point FromCoords(string coords)
        {
            var parts = coords.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            var pt = new Point(double.Parse(parts[0], CultureInfo.InvariantCulture), double.Parse(parts[1], CultureInfo.InvariantCulture));
            if (parts.Length > 2) { pt.z = double.Parse(parts[2], CultureInfo.InvariantCulture); pt.dimension = 3; }
            return pt;
        }

        public double getX() { return x; }
        public double getY() { return y; }
        public double getZ() { return z; }
        public override string getTypeString() { return "POINT"; }
        internal string Coords() { return JString.valueOf(x) + " " + JString.valueOf(y) + (dimension == 3 ? " " + JString.valueOf(z) : ""); }
        protected override string Body() { return "(" + Coords() + ")"; }
    }

    public class LineString : Geometry
    {
        protected Point[] points;
        public LineString(Point[] points) { this.points = points; }
        public LineString(string value)
        {
            string s = StripSrid(value, out srid);
            points = ParsePoints(Inner(s, "LINESTRING"));
        }
        public Point[] getPoints() { return points; }
        public int numPoints() { return points.Length; }
        public Point getPoint(int i) { return points[i]; }
        public override string getTypeString() { return "LINESTRING"; }
        protected override string Body() { return "(" + string.Join(",", points.Select(p => p.Coords())) + ")"; }
    }

    public class LinearRing : LineString
    {
        public LinearRing(Point[] points) : base(points) { }
        public override string getTypeString() { return "LINEARRING"; }
    }

    public class Polygon : Geometry
    {
        private readonly LinearRing[] rings;
        public Polygon(LinearRing[] rings) { this.rings = rings; }
        public Polygon(string value)
        {
            string s = StripSrid(value, out srid);
            string inner = Inner(s, "POLYGON");
            var list = new List<LinearRing>();
            int depth = 0, start = -1;
            for (int i = 0; i < inner.Length; i++)
            {
                if (inner[i] == '(') { if (depth == 0) start = i + 1; depth++; }
                else if (inner[i] == ')') { depth--; if (depth == 0) list.Add(new LinearRing(ParsePoints(inner.Substring(start, i - start)))); }
            }
            rings = list.ToArray();
        }
        public LinearRing getRing(int i) { return rings[i]; }
        public int numRings() { return rings.Length; }
        public override string getTypeString() { return "POLYGON"; }
        protected override string Body() { return "(" + string.Join(",", rings.Select(r => "(" + string.Join(",", r.getPoints().Select(p => p.Coords())) + ")")) + ")"; }
    }

    /// <summary>org.postgis.PGgeometry</summary>
    [Serializable]
    public class PGgeometry
    {
        private Geometry geom;
        public PGgeometry() { }
        public PGgeometry(Geometry g) { geom = g; }
        public PGgeometry(string value) { setValue(value); }
        public Geometry getGeometry() { return geom; }
        public void setGeometry(Geometry g) { geom = g; }
        public void setValue(string value) { geom = Geometry.geomFromString(value); }
        public string getValue() { return geom?.ToString(); }
        public int getGeoType()
        {
            switch (geom) { case Point _: return 1; case LinearRing _: return 2; case LineString _: return 2; case Polygon _: return 3; default: return 0; }
        }
        public override string ToString() { return geom?.ToString(); }
    }
}
