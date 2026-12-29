namespace SmartWaterBillingSystem.AI.Settings
{
    public class AISettings
    {
        public const string SectionName = "AISettings";
        public OllamaSettings Ollama { get; set; } = new();
        public RagSettings Rag { get; set; } = new();
        public QdrantSettings Qdrant { get; set; } = new();
    }
}
