namespace SmartWaterBillingSystem.AI.Settings
{
    public class OllamaSettings
    {
        public string Endpoint { get; set; } = string.Empty;
        public string ChatModel { get; set; } = string.Empty;
        public string EmbeddingModel { get; set; } = string.Empty;
        public string QueryPrefix { get; set; } = string.Empty;
        public string DocumentPrefix { get; set; } = string.Empty;
    }
}
