namespace SmartWaterBillingSystem.AI.Rag
{
    public class KnowLedgeBaseloader
    {
        private const string FolderName = "KnowLedgeBase";

        public async Task<IReadOnlyList<KnowLedgeChunk>> LoadAsync(CancellationToken cancellationToken = default)
        {
            var root = Path.Combine(AppContext.BaseDirectory, FolderName);
            if (!Directory.Exists(root))
                throw new DirectoryNotFoundException($"Knowledge base folder not found: {root}");

            var chunks = new List<KnowLedgeChunk>();
            foreach (var file in Directory.EnumerateFiles(root, "*.md", SearchOption.AllDirectories).Order())
            {
                var markdown = await File.ReadAllTextAsync(file, cancellationToken);
                var source = Path.GetRelativePath(root, file).Replace("\\", "/");
                chunks.AddRange(MarkdownChunker.Split(source, markdown));
            }
            return chunks;
        }
    }
}
