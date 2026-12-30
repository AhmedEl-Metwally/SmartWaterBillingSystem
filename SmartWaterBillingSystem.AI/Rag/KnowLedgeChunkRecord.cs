namespace SmartWaterBillingSystem.AI.Rag
{
    public class KnowLedgeChunkRecord
    {
        public const int Dimensions = 768;
        [VectorStoreKey]
        public Guid Id { get; set; }
        [VectorStoreData]
        public string ChunkId { get; set; } = string.Empty;
        [VectorStoreData(IsIndexed = true)]
        public string Source { get; set; } = string.Empty;
        [VectorStoreData]
        public string Title { get; set; } = string.Empty;
        [VectorStoreData]
        public string Section { get; set; } = string.Empty;
        [VectorStoreData(IsIndexed = true)]
        public string Language { get; set; } = string.Empty;
        [VectorStoreData]
        public string Text { get; set; } = string.Empty;
        [VectorStoreData]
        public string ContentHash { get; set; } = string.Empty;
        [VectorStoreVector(Dimensions, DistanceFunction = DistanceFunction.CosineSimilarity)]
        public ReadOnlyMemory<float> Vector { get; set; }

        public static Guid CreateKey(string source, string section)
            => new(SHA256.HashData(Encoding.UTF8.GetBytes($"{source}\n{section}")).AsSpan(0, 16));

        public static string CreateContentHash(string embeddingModel, string documentPrefix, string text)
            => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{embeddingModel}\n{documentPrefix}\n{text.ReplaceLineEndings("\n")}")));
    }
}
