
using LiveAbuseDetector.Domain;
using LiveAbuseDetector.Infrastructure;

namespace LiveAbuseDetector
{
    public class TrieBootstrapper : IHostedService
    {
        private readonly Trie _trie;
        private readonly AbuseWordFileLoader _listLoader;

        public TrieBootstrapper(Trie trie, AbuseWordFileLoader laoder)
        {
            _trie = trie;
            _listLoader = laoder;
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            
            var words = _listLoader.LoadWords("words_list.txt");

            foreach (var w in words)
                _trie.Insert(w);

            Console.WriteLine($"Trie loaded with {words.Count} abusive words");

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
