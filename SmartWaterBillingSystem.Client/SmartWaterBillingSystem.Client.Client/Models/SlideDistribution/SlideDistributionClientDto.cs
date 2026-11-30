namespace SmartWaterBillingSystem.Client.Client.Models.SlideDistribution
{
    public record SlideDistributionClientDto(string SlideNumber, string SlideDescription, int AmountExpenditureSlide, decimal PricePerCubicMeterOfWater, decimal PriceServiceSewage, string SlideDistributionNote, string HouseType);
}
