namespace SmartWaterBillingSystem.AI.Rag
{
    public record VectorIndexSnapshot(string EmbeddingModel, string DocumentPrefix, IReadOnlyList<IndexedChunk> Items);

}
