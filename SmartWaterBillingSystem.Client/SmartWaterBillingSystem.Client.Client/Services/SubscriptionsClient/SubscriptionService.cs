namespace SmartWaterBillingSystem.Client.Client.Services.SubscriptionsClient
{
    public class SubscriptionService(HttpClient _httpClient) : ISubscriptionService
    {
        private const string BaseUrl = "api/subscriptions";
        private static readonly JsonSerializerOptions _jsonSerializerOptions = new(JsonSerializerOptions.Web);

        public async Task<Result<IReadOnlyList<SubscriptionClientDto>>> GetSubscriptionsBySubscriberAsync(string subscriberNumber)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/subscriber/{Uri.EscapeDataString(subscriberNumber)}");
                return await ReadResultAsync<IReadOnlyList<SubscriptionClientDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyList<SubscriptionClientDto>>.Failure("Client.Exception", $"An unexpected error occurred: {ex.Message}", ErrorType.Failure);
            }
        }

        public async Task<Result<string>> GetNextSubscriptionNumberAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/nextNumber");
                return await ReadResultAsync<string>(response);
            }
            catch (Exception ex)
            {
                return Result<string>.Failure("Client.Exception", $"An unexpected error occurred: {ex.Message}", ErrorType.Failure);
            }
        }

        public async Task<Result<string>> CreateSubscriptionAsync(CreateSubscriptionClientDto createSubscriptionDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(BaseUrl, createSubscriptionDto);
                return await ReadResultAsync<string>(response);
            }
            catch (Exception ex)
            {
                return Result<string>.Failure("Client.Exception", $"An unexpected error occurred: {ex.Message}", ErrorType.Failure);
            }
        }

        //Helper Method
        private static async Task<Result<T>> ReadResultAsync<T>(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<Result<T>>(_jsonSerializerOptions);
                return result ?? Result<T>.Failure("DeserializationError", "Failed to deserialize response.", ErrorType.Failure);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return response.ToFailureResultAsync<T>(errorContent);
        }

    }
}
