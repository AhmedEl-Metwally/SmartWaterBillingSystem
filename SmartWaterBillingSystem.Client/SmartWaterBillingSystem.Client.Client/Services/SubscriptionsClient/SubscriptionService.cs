namespace SmartWaterBillingSystem.Client.Client.Services.SubscriptionsClient
{
    public class SubscriptionService(HttpClient _httpClient) : ApiClientBase(_httpClient), ISubscriptionService
    {
        private const string BaseUrl = "api/subscriptions";

        public Task<Result<IReadOnlyList<SubscriptionClientDto>>> GetSubscriptionsBySubscriberAsync(string subscriberNumber)
            => GetAsync<IReadOnlyList<SubscriptionClientDto>>($"{BaseUrl}/subscriber/{Uri.EscapeDataString(subscriberNumber)}");

        public Task<Result<string>> GetNextSubscriptionNumberAsync() => GetAsync<string>($"{BaseUrl}/nextNumber");

        public Task<Result<string>> CreateSubscriptionAsync(CreateSubscriptionClientDto createSubscriptionDto) => PostAsync<string>(BaseUrl, createSubscriptionDto);
    }
}
