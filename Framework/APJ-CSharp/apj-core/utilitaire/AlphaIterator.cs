using JavaCompat;

namespace utilitaire
{
    /// <summary>Iterator&lt;String&gt; Java.</summary>
    public class AlphaIterator
    {
        private int maxIndex;
        private int index;
        private char[] alphabet;

        public AlphaIterator() : this(2147483647) { }

        public AlphaIterator(int maxIndex) : this(maxIndex, "ABCDEFGHIJKLMNOPQRSTUVWXYZ".toCharArray()) { }

        public AlphaIterator(char[] alphabet) : this(2147483647, alphabet) { }

        public AlphaIterator(int maxIndex, char[] alphabet)
        {
            this.maxIndex = maxIndex;
            this.alphabet = alphabet;
            this.index = 1;
        }

        public bool hasNext()
        {
            return (this.index < this.maxIndex);
        }

        public string next()
        {
            return AlphaUtils.indexToColumnItr(this.index++, this.alphabet);
        }

        public void remove()
        {
            throw new UnsupportedOperationException("Not supported yet.");
        }
    }
}
