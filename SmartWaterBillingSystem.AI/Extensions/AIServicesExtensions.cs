namespace SmartWaterBillingSystem.AI.Extensions
{
    public static class AIServicesExtensions
    {
        public static IServiceCollection AddAIServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IValidateOptions<AISettings>, AISettingsValidator>();
            services.AddOptions<AISettings>().Bind(configuration.GetSection(AISettings.SectionName)).ValidateOnStart();
            return services;
        }
    }
}
