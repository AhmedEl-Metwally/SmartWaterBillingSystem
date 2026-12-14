namespace SmartWaterBillingSystem.AI.Rag
{
    public class KnowLedgeRetriever(InMemoryVectorStore store, IEmbeddingGenerator<string, Embedding<float>> generator, IOptions<AISettings> options)
    {
        public async Task<IReadOnlyList<SearchResult>> SearchAsync(string question, int topK, CancellationToken cancellationToken = default )
        {
            if (string.IsNullOrWhiteSpace(question))
                throw new ArgumentException("Question must not be empty.", nameof(question));

            if (topK <= 0)
                throw new ArgumentOutOfRangeException(nameof(topK), "topK must be greater than zero.");

            var snapshot = store.Current;
            if (snapshot.Items.Count == 0)
                throw new InvalidOperationException("The vector index is empty. Build it before searching.");

            var configuredModel = options.Value.Ollama.EmbeddingModel;
            if (snapshot.EmbeddingModel != configuredModel)
                throw new InvalidOperationException($"The index was built with '{snapshot.EmbeddingModel}'but the configured embedding model is '{configuredModel}' . Rebuild the index.");

            var embeddimgs = await generator.GenerateAsync([question], cancellationToken: cancellationToken);

            return Rank(snapshot.Items, embeddimgs[0].Vector, topK);
        }


        private static List<SearchResult> Rank(IReadOnlyList<IndexedChunk> items, ReadOnlyMemory<float> queryVector, int topK)
            => items.Select(I => new SearchResult(I.Chunk, VectorMath.CosineSimilarity(queryVector.Span, I.Vector.Span))).OrderByDescending(R => R.Score).Take(topK).ToList();
    }
}
