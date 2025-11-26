namespace LiveAbuseDetector.Infrastructure
{
    public class AbuseWordFileLoader
    {
        public List<string> LoadWords(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"[WARN] Abuse word file not found: {path}");
                return new List<string>();
            }

            // Read + normalize + dedupe before returning
            var words = new List<string>();

            foreach (var line in File.ReadLines(path))
            {
                var cleaned = Normalize(line);

                if (!string.IsNullOrWhiteSpace(cleaned))
                    words.Add(cleaned);
            }

            // Ensure uniqueness — avoids duplicate TRIE branches
            return words.Distinct().ToList();
        }

        private static string Normalize(string word)
        {
            if (string.IsNullOrWhiteSpace(word))
                return string.Empty;

            // lowercase + trim  
            return word.Trim().ToLowerInvariant();
        }
    }

}
