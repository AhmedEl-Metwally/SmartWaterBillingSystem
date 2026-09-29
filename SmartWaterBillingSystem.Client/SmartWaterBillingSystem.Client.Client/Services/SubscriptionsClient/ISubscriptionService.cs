namespace SmartWaterBillingSystem.Client.Client.Services.SubscriptionsClient
{
    public interface ISubscriptionService
    {
        Task<Result<IReadOnlyList<SubscriptionClientDto>>> GetSubscriptionsBySubscriberAsync(string subscriberNumber);
        Task<Result<string>> GetNextSubscriptionNumberAsync();
        Task<Result<string>> CreateSubscriptionAsync(CreateSubscriptionClientDto createSubscriptionDto);
    }
}
