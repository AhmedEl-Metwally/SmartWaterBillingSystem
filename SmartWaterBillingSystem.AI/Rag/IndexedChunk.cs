namespace SmartWaterBillingSystem.AI.Rag
{
    public record IndexedChunk(KnowLedgeChunk Chunk, ReadOnlyMemory<float> Vector);

}
