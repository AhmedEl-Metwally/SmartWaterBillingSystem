namespace SmartWaterBillingSystem.Client.Client.Services.SlideDistributionClient
{
    public class SlideDistributionService(HttpClient _httpClient) : ApiClientBase(_httpClient), ISlideDistributionService
    {
        private const string BaseUrl = "api/slideDistributions";

        public Task<Result<IReadOnlyList<SlideDistributionClientDto>>> GetAllSlideDistributionsAsync()
            => GetAsync<IReadOnlyList<SlideDistributionClientDto>>(BaseUrl);

        public Task<Result<SlideDistributionClientDto>> UpdateSlideDistributionsAsync(SlideDistributionClientDto slideDistributionDto)
            => PutAsync<SlideDistributionClientDto>(BaseUrl, slideDistributionDto);
    }
}
