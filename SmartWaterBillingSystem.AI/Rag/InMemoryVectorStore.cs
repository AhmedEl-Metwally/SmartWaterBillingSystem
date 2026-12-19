namespace SmartWaterBillingSystem.AI.Rag
{
    public class InMemoryVectorStore(KnowLedgeBaseloader loader, IEmbeddingGenerator<string, Embedding<float>> generator, IOptions<AISettings> options)
    {
        private const int BatchSize = 16;
        private volatile VectorIndexSnapshot _current = new(string.Empty, string.Empty, []);
        public VectorIndexSnapshot Current => _current;

        public async Task<int> BuildAsync(CancellationToken cancellationToken = default)
        {
            var ollama = options.Value.Ollama;
            var chunks = await loader.LoadAsync(cancellationToken);
            var items = new List<IndexedChunk>(chunks.Count);

            foreach (var batch in chunks.Chunk(BatchSize))
            {
                var texts = batch.Select(C => ollama.DocumentPrefix + C.Text).ToList();
                var embeddings = await generator.GenerateAsync(texts, cancellationToken: cancellationToken);

                if (embeddings.Count != batch.Length)
                    throw new InvalidOperationException($"Expected {batch.Length} embeddings but received {embeddings.Count}.");

                for (int i = 0; i < batch.Length; i++)
                    items.Add(new IndexedChunk(batch[i], embeddings[i].Vector));
            }
            _current = new VectorIndexSnapshot(ollama.EmbeddingModel, ollama.DocumentPrefix, items);
            return items.Count;
        }
    }
}
