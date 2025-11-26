namespace LiveAbuseDetector.Domain
{
    public class TrieNode
    {
        public bool IsEndOfWord;
        public Dictionary<char,TrieNode> Children;

        public TrieNode()
        {
            Children = new Dictionary<char, TrieNode>(4);
        }
    }
}
