namespace SmartWaterBillingSystem.Client.Client.Models.Subscriptions
{
    public record SubscriptionsSearchResult(string SubscriberNumber, List<SubscriptionClientDto> Subscriptions);

}
