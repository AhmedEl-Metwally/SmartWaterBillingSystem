namespace SmartWaterBillingSystem.Client.Client.Services.SlideDistributionClient
{
    public interface ISlideDistributionService
    {
        Task<Result<IReadOnlyList<SlideDistributionClientDto>>> GetAllSlideDistributionsAsync();
        Task<Result<SlideDistributionClientDto>> UpdateSlideDistributionsAsync(SlideDistributionClientDto slideDistributionDto);
    }
}
