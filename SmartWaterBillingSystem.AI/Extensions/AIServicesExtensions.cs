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

            return services;
        }
    }
}
