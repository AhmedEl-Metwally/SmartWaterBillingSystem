namespace SmartWaterBillingSystem.Client.Client.Models.Subscriptions
{
    public record SubscriptionClientDto(string SubscriptionNumber, int TheNumberOfFloorsOfTheHouse, bool IsThereSanitation, int TheLastReadingOfTheMeter, string SubscriptionNote, string SubscriberNumber, string HouseType);

}
