using LiveAbuseDetector.Domain;

namespace LiveAbuseDetector.Application
{
    public class AbuseFilterService : IAbuseFilter
    {
        private readonly Trie _trie;
        public AbuseFilterService(Trie trie)
        {
            _trie = trie;
        }

        public string Filter(string message)
        {
            if (string.IsNullOrEmpty(message))
                return message;

            string input = message.ToLower();
            char[] buffer = input.ToCharArray();

            int n = buffer.Length;
            for (int i = 0; i < n; i++)
            {
                TrieNode node = _trie.Root;
                int j = i;

                while (j < n)
                {
                    char c = buffer[j];
                    if (!node.Children.TryGetValue(c, out TrieNode next))
                        break;
                    node = next;

                    if (node.IsEndOfWord)
                    {
                        int wordStart = i;
                        int wordEnd = j;

                        if (IsWordBoundary(buffer, wordStart, wordEnd))
                            Mask(buffer, wordStart, wordEnd);
                    }
                    j++;
                }
            }
            return new string(buffer);
        }

        private static void Mask(char[] buffer, int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                buffer[i] = '*';
            }

            int len = end - start + 1;
            int limit = Math.Min(6, len);

            for (int i = 0; i < limit; i++)
            {
                buffer[start + i] = '*';
            }
        }

        private static bool IsWordBoundary(char[] buf, int start, int end)
        {
            bool leftOk = start == 0 || !char.IsLetter(buf[start - 1]);
            bool rightOk = end == buf.Length - 1 || !char.IsLetter(buf[end + 1]);
            return leftOk && rightOk;
        }
    }
}
