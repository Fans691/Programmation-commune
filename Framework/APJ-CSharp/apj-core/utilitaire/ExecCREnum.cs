namespace utilitaire
{
    /// <summary>enum Java avec champ : classe a instances statiques (meme acces ExecCREnum.BATCH_PATH.path()).</summary>
    public sealed class ExecCREnum
    {
        public static readonly ExecCREnum BATCH_PATH = new ExecCREnum("BATCH_PATH", "");

        private readonly string name;
        private readonly string _path;

        private ExecCREnum(string name, string path)
        {
            this.name = name;
            this._path = path;
        }

        public string path()
        {
            return this._path;
        }

        public static ExecCREnum[] values() { return new[] { BATCH_PATH }; }
        public override string ToString() { return name; }
    }
}
