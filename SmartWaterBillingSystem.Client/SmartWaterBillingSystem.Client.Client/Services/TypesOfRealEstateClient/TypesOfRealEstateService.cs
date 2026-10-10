namespace SmartWaterBillingSystem.Client.Client.Services.TypesOfRealEstateClient
{
    public class TypesOfRealEstateService(HttpClient _httpClient) : ApiClientBase(_httpClient), ITypesOfRealEstateService
    {
        private const string BaseUrl = "api/TypesOfRealEstates";

        public Task<Result<IReadOnlyList<TypesOfRealEstateClientDto>>> GetAllTypesOfRealEstatesAsync() => GetAsync<IReadOnlyList<TypesOfRealEstateClientDto>>(BaseUrl);

        public Task<Result<string>> CreateTypesOfRealEstateAsync(CreateTypesOfRealEstateClientDto createTypesOfRealEstateDto) => PostAsync<string>(BaseUrl, createTypesOfRealEstateDto);

        public Task<Result<bool>> UpdateTypesOfRealEstateAsync(string houseType, UpdateTypesOfRealEstateClientDto updateTypesOfRealEstateDto)
            => ExecuteAsync(() => _httpClient.PutAsJsonAsync($"{BaseUrl}/{Uri.EscapeDataString(houseType)}", updateTypesOfRealEstateDto));

        public Task<Result<bool>> DeleteTypesOfRealEstateAsync(string houseType)
            => ExecuteAsync(() => _httpClient.DeleteAsync($"{BaseUrl}/{Uri.EscapeDataString(houseType)}"));

    }
}
