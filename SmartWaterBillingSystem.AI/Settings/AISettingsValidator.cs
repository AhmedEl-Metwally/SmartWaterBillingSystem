namespace SmartWaterBillingSystem.AI.Settings
{
    public class AISettingsValidator : IValidateOptions<AISettings>
    {
        public ValidateOptionsResult Validate(string? name, AISettings options)
        {
            var failures = new List<string>();

            if (string.IsNullOrWhiteSpace(options.Ollama.Endpoint))
                failures.Add($"{AISettings.SectionName}:Ollama:Endpoint is required");
            else if (!Uri.TryCreate(options.Ollama.Endpoint, UriKind.Absolute, out var endpoint) || (endpoint.Scheme != Uri.UriSchemeHttp && endpoint.Scheme != Uri.UriSchemeHttps))
                failures.Add($"{AISettings.SectionName}:Ollama:Endpoint must be a valid HTTP or HTTPS URL");

            if (string.IsNullOrWhiteSpace(options.Ollama.ChatModel))
                failures.Add($"{AISettings.SectionName}:Ollama:ChatModel is required");

            if (string.IsNullOrWhiteSpace(options.Ollama.EmbeddingModel))
                failures.Add($"{AISettings.SectionName}:Ollama:EmbeddingModel is required");

            if (options.Rag.TopK <= 0)
                failures.Add($"{AISettings.SectionName}:Rag:TopK must be greater than zero");

            if (options.Rag.MaxOutPutTokens <= 0)
                failures.Add($"{AISettings.SectionName}:Rag:MaxOutputTokens must be greater than zero");

            return failures.Count > 0 ? ValidateOptionsResult.Fail(failures) : ValidateOptionsResult.Success;
        }
    }
}
