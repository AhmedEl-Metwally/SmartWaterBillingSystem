namespace SmartWaterBillingSystem.AI.Extensions
{
    public static class AIServicesExtensions
    {
        public static IServiceCollection AddAIServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IValidateOptions<AISettings>, AISettingsValidator>();
            services.AddOptions<AISettings>().Bind(configuration.GetSection(AISettings.SectionName)).ValidateOnStart();
            services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(serviceProvider =>
            {
                var settings = serviceProvider.GetRequiredService<IOptions<AISettings>>().Value;
                return new OllamaApiClient(new Uri(settings.Ollama.Endpoint), settings.Ollama.EmbeddingModel);
            });
            services.AddSingleton<KnowLedgeBaseloader>();
            services.AddSingleton<InMemoryVectorStore>();
            services.AddSingleton<KnowLedgeRetriever>();
            services.AddSingleton<IChatClient>(serviceProvider =>
            {
                var settings = serviceProvider.GetRequiredService<IOptions<AISettings>>().Value;
                var httpClient = new HttpClient
                {
                    BaseAddress = new Uri(settings.Ollama.Endpoint),
                    Timeout = TimeSpan.FromMinutes(10)
                };
                return new OllamaApiClient(httpClient, settings.Ollama.ChatModel);
            });
            services.AddSingleton<RagAnswerService>();
            services.AddSingleton<IKnowLedgeAssistant, KnowLedgeAssistant>();
            services.AddSingleton(serviceProvider =>
            {
                var qdrant = serviceProvider.GetRequiredService<IOptions<AISettings>>().Value.Qdrant;
                return new QdrantClient(qdrant.Host, qdrant.Port);
            });
            services.AddSingleton<VectorStoreCollection<Guid, KnowLedgeChunkRecord>>(serviceProvider =>
            {
                var qdrant = serviceProvider.GetRequiredService<IOptions<AISettings>>().Value.Qdrant;
                var vectorStore = new QdrantVectorStore(serviceProvider.GetRequiredService<QdrantClient>(), ownsClient: false);
                return vectorStore.GetCollection<Guid, KnowLedgeChunkRecord>(qdrant.Collection);
            });
            services.AddSingleton<KnowLedgeIngestionService>();

            return services;
        }
    }
}
