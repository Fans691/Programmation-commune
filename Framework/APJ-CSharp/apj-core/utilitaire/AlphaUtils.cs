using System.Text;
using JavaCompat;

namespace utilitaire
{
    public class AlphaUtils
    {
        public static string indexToColumnItr(int index, char[] alphabet)
        {
            if (index <= 0) throw new IndexOutOfBoundsException("index must be a positive number");
            if (index <= alphabet.Length) return Character.toString(alphabet[index - 1]);
            StringBuilder sb = new StringBuilder();
            while (index > 0)
            {
                sb.insert(0, alphabet[--index % alphabet.Length]);
                index /= alphabet.Length;
            }
            return sb.toString();
        }

        public static string indexToColumnRec(int index, char[] alphabet)
        {
            if (index <= 0) throw new IndexOutOfBoundsException("index must be a positive number");
            if (index <= alphabet.Length) return Character.toString(alphabet[index - 1]);
            return indexToColumnRec(--index / alphabet.Length, alphabet) + alphabet[index % alphabet.Length];
        }

        public static string[] generateSequence(int size)
        {
            string[] sequence = new string[size];
            int i = 0;
            for (AlphaIterator it = new AlphaIterator(size); it.hasNext();)
            {
                sequence[i] = it.next();
                i++;
            }
            return sequence;
        }
    }
}
