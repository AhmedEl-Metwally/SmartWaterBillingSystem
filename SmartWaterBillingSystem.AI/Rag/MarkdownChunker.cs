namespace SmartWaterBillingSystem.AI.Rag
{
    public static class MarkdownChunker
    {
        public static IReadOnlyList<KnowLedgeChunk> Split(string source, string markdown)
        {
            var language = DettectLanguage(source);
            var chunks = new List<KnowLedgeChunk>();
            var body = new StringBuilder();
            var title = string.Empty;
            var section = "Introduction";
            var inCadeBlock = false;

            void Flush()
            {
                var text = body.ToString().Trim();
                body.Clear();
                if (text.Length == 0)
                    return;

                var id = $"{source}#{chunks.Count + 1}";
                chunks.Add(new KnowLedgeChunk(id, source, title, section, language, $"{title} - {section}\n\n{text}"));
            }

            using var reader = new StringReader(markdown);
            while (reader.ReadLine() is { } line)
            {
                if (line.TrimStart().StartsWith("```"))
                    inCadeBlock = !inCadeBlock;

                if (!inCadeBlock && line.StartsWith("# "))
                {
                    title = line[2..].Trim();
                    continue;
                }

                if (!inCadeBlock && line.StartsWith("## "))
                {
                    Flush();
                    section = line[3..].Trim();
                    continue;
                }

                body.AppendLine(line);
            }
            Flush();
            return chunks;
        }


        private static string DettectLanguage(string source)
            => source.EndsWith(".ar.md", StringComparison.OrdinalIgnoreCase) ? "ar"
             : source.EndsWith(".en.md", StringComparison.OrdinalIgnoreCase) ? "en"
             : "unknown";


    }
}
