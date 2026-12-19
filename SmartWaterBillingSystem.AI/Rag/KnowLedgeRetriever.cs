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

            var ollama = options.Value.Ollama;
            if (snapshot.EmbeddingModel != ollama.EmbeddingModel || snapshot.DocumentPrefix != ollama.DocumentPrefix)
                throw new InvalidOperationException($"The index was built with '{snapshot.EmbeddingModel}' and document prefix '{snapshot.DocumentPrefix}' . which differ from the current settings. Rebuild the index.");

            var embeddimgs = await generator.GenerateAsync([ollama.QueryPrefix + question], cancellationToken: cancellationToken);

            return Rank(snapshot.Items, embeddimgs[0].Vector, topK);
        }


        private static List<SearchResult> Rank(IReadOnlyList<IndexedChunk> items, ReadOnlyMemory<float> queryVector, int topK)
            => items.Select(I => new SearchResult(I.Chunk, VectorMath.CosineSimilarity(queryVector.Span, I.Vector.Span))).OrderByDescending(R => R.Score).Take(topK).ToList();
    }
}
