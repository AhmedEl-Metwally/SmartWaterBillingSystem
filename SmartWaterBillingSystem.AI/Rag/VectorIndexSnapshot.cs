namespace SmartWaterBillingSystem.AI.Rag
{
    public record VectorIndexSnapshot(string EmbeddingModel, IReadOnlyList<IndexedChunk> Items);

}
