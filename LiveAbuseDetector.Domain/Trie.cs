namespace LiveAbuseDetector.Domain
{
    public class Trie
    {
        private readonly TrieNode _root = new();
        public TrieNode Root => _root;

        private static readonly char[] TrimCharacters =
            {'.',',',' ','-',';','_','"','\'',':'};

        public void Insert(string word)
        {
            var node = _root;
            for (int i = 0; i < word.Length; i++)
            {
                var c = word[i];
                if(!node.Children.TryGetValue(c,out var next))
                {
                    next = new TrieNode();
                    node.Children[c] = next;
                }
                node = next;
            }
            node.IsEndOfWord = true;
        }

        public bool Contains(string word)
        {
            var node = _root;
            for(int i = 0;i < word.Length; i++)
            {
                var c = word[i];
                if (!node.Children.TryGetValue(c, out var next))
                    return false;

                node = next;
            }

            return node.IsEndOfWord;
        }
    }
}
