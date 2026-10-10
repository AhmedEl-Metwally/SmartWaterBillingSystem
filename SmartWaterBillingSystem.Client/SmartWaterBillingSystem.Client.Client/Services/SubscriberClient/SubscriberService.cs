namespace SmartWaterBillingSystem.Client.Client.Services.SubscriberClient
{
    public class SubscriberService(HttpClient _httpClient) : ApiClientBase(_httpClient), ISubscriberService
    {
        private const string BaseUrl = "api/subscribers";

        public Task<Result<string>> CreateSubscriberAsync(CreateSubscriberClientDto createSubscriber) => PostAsync<string>(BaseUrl, createSubscriber);

        public Task<Result<SubscriberClientDto>> GetSubscriberByIdAsync(string subscriberId) => GetAsync<SubscriberClientDto>($"{BaseUrl}/{Uri.EscapeDataString(subscriberId)}");

        public Task<Result<bool>> DeleteSubscriberAsync(string subscriberId) => ExecuteAsync(() => _httpClient.DeleteAsync($"{BaseUrl}/{Uri.EscapeDataString(subscriberId)}"));

    }
}
