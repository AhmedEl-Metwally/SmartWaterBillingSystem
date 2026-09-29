namespace SmartWaterBillingSystem.Client.Client.Models.Subscriptions
{
    public record CreateSubscriptionClientDto(int TheNumberOfFloorsOfTheHouse, bool IsThereSanitation, int TheLastReadingOfTheMeter, string SubscriptionNote, string SubscriberNumber, string HouseType);

}
