namespace SmartWaterBillingSystem.Client.Client.Pages.Subscription
{
    public partial class SubscriptionsForm(ITypesOfRealEstateService _typesOfRealEstateService, ISnackbar _snackbar, NavigationManager _navigationManager)
    {
        private List<SubscriptionClientDto> _subscription = [];
        private List<TypesOfRealEstateClientDto> _houseType = [];
        private string _currentSubscriberNumber = string.Empty;


        protected override async Task OnInitializedAsync()
        {
            var result = await _typesOfRealEstateService.GetAllTypesOfRealEstatesAsync();
            if (result.IsSuccess)
                _houseType = result.Value?.ToList() ?? [];
            else if (result.Errors.Any(E => E.Type == ErrorType.Unauthorized))
                _navigationManager.NavigateTo("/login");
            else
                _snackbar.Add(result.Errors.FirstOrDefault()?.Message ?? "Failed to load property types.", Severity.Error );
        }

        private void HandleSubscriptionsFound(SubscriptionsSearchResult searchResult)
        {
            _currentSubscriberNumber = searchResult.SubscriberNumber;
            _subscription = searchResult.Subscriptions;
        }

        private void HandleSubscriptionCreated(SubscriptionClientDto subscriptionClientDto) => _subscription = [.. _subscription, subscriptionClientDto];

        private string GetHouseTypeName(string houseType) => _houseType.FirstOrDefault(H => H.HouseType == houseType)?.TypesName ?? houseType;
    }
}
