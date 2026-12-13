namespace SmartWaterBillingSystem.AI.Rag
{
    public class InMemoryVectorStore(KnowLedgeBaseloader loader, IEmbeddingGenerator<string, Embedding<float>> generator, IOptions<AISettings> options)
    {
        private const int BatchSize = 16;
        private volatile VectorIndexSnapshot _current = new(string.Empty, []);
        public VectorIndexSnapshot Current => _current;

        public async Task<int> BuildAsync(CancellationToken cancellationToken = default)
        {
            var chunks = await loader.LoadAsync(cancellationToken);
            var items = new List<IndexedChunk>(chunks.Count);

            foreach (var batch in chunks.Chunk(BatchSize))
            {
                var texts = batch.Select(C => C.Text).ToList();
                var embeddings = await generator.GenerateAsync(texts, cancellationToken: cancellationToken);

                if (embeddings.Count != batch.Length)
                    throw new InvalidOperationException($"Expected {batch.Length} embeddings but received {embeddings.Count}.");

                for (int i = 0; i < batch.Length; i++)
                    items.Add(new IndexedChunk(batch[i], embeddings[i].Vector));

            }
            _current = new VectorIndexSnapshot(options.Value.Ollama.EmbeddingModel,items);
            return items.Count;
        }
    }
}
