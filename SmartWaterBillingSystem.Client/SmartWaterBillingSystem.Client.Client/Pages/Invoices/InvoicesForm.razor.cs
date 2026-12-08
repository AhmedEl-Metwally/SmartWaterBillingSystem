namespace SmartWaterBillingSystem.Client.Client.Pages.Invoices
{
    public partial class InvoicesForm(IInvoiceService _invoiceService, ISlideDistributionService _slideDistributionService, ITypesOfRealEstateService _typesOfRealEstateService, ISnackbar _snackbar, NavigationManager _navigationManager)
    {
        private List<InvoiceClientDto> _invoices = [];
        private List<SubscriptionClientDto> _subscriptions = [];
        private List<TypesOfRealEstateClientDto> _houseTypes = [];
        private HashSet<string> _houseTypesWithSlabs = [];
        private SubscriptionClientDto? _selectedSubscription;
        private string _currentSubscriberNumber = string.Empty;
        private bool _isInitializing = true;
        private bool _isLoading;
        private bool _pendingOnly;

        private bool HasSlabs => _selectedSubscription is not null && _houseTypesWithSlabs.Contains(_selectedSubscription.HouseType);

        private string NoRecordsMessage
        {
            get
            {
                if (string.IsNullOrEmpty(_currentSubscriberNumber))
                    return "Enter a subscriber ID to view their invoices.";
                if (_subscriptions.Count == 0)
                    return "This subscriber has no subscriptions, so there are no invoices.";
                if (_selectedSubscription is null)
                    return "Select a subscription to view its invoices.";
                return _pendingOnly ? "This subscription has no unpaid invoices." : "No invoices have been issued for this subscription yet.";
            }
        }

        protected override async Task OnInitializedAsync()
        {
            var typsTask = _typesOfRealEstateService.GetAllTypesOfRealEstatesAsync();
            var slidesTask = _slideDistributionService.GetAllSlideDistributionsAsync();
            await Task.WhenAll(typsTask, slidesTask);

            var typsResult = await typsTask;
            var slidesResult = await slidesTask;

            if (typsResult.Errors.Any(E => E.Type == ErrorType.Unauthorized) || slidesResult.Errors.Any(E => E.Type == ErrorType.Unauthorized))
            {
                _navigationManager.NavigateTo("/login");
                return;
            }

            if (typsResult.IsSuccess)
                _houseTypes = typsResult.Value?.ToList() ?? [];
            else
                _snackbar.Add(typsResult.Errors.FirstOrDefault()?.Message ?? "Failed to load property types.", Severity.Error);

            if (slidesResult.IsSuccess)
                _houseTypesWithSlabs = (slidesResult.Value ?? []).Select(S => S.HouseType).ToHashSet();
            else if (!slidesResult.Errors.Any(E => E.Type == ErrorType.NotFound))
                _snackbar.Add(slidesResult.Errors.FirstOrDefault()?.Message ?? " Failed to load slide distributions.", Severity.Error);

            _isInitializing = false;
        }

        private async Task HandleSubscriptionsFound(SubscriptionsSearchResult searchResult)
        {
            _currentSubscriberNumber = searchResult.SubscriberNumber;
            _subscriptions = searchResult.Subscriptions;
            _selectedSubscription = _subscriptions.Count == 1 ? _subscriptions[0] : null;
            await LoadInvoicesAsync();
        }

        private async Task OnSubscriptionChanged(string? subscriptionNumber)
        {
            _selectedSubscription = _subscriptions.FirstOrDefault(S => S.SubscriptionNumber == subscriptionNumber);
            await LoadInvoicesAsync();
        }

        private async Task OnPendingOnlyChanged(bool pendingOnly)
        {
            _pendingOnly = pendingOnly;
            await LoadInvoicesAsync();
        }

        private void HandleInvoiceCreated(InvoiceClientDto created)
        {
            if (_selectedSubscription is null || !string.Equals(created.SubscriptionNumber, _selectedSubscription.SubscriptionNumber, StringComparison.OrdinalIgnoreCase))
                return;

            var updated = _selectedSubscription with { TheLastReadingOfTheMeter = _selectedSubscription.TheLastReadingOfTheMeter + created.AmountOfConsumption };
            _subscriptions = [.. _subscriptions.Select(S => S.SubscriptionNumber == updated.SubscriptionNumber ? updated : S)];
            _selectedSubscription = updated;
            _invoices = InvoiceRules.Sort([.. _invoices, created]);
        }

        private string GetHouseTypeName(string houseType)
            => _houseTypes.FirstOrDefault(H => H.HouseType == houseType)?.TypesName ?? houseType;

        //Helpers Methods
        private async Task LoadInvoicesAsync()
        {
            var subscription = _selectedSubscription;
            if (subscription is null)
            {
                _invoices = [];
                _isLoading = false;
                return;
            }

            var pendingOnly = _pendingOnly;
            _isLoading = true;
            var result = pendingOnly ? await _invoiceService.GetPendingInvoiceAsync(subscription.SubscriptionNumber)
                                                                    : await _invoiceService.GetSubscriptionInvoiceAsync(subscription.SubscriptionNumber);

            if (_selectedSubscription?.SubscriptionNumber != subscription.SubscriptionNumber || _pendingOnly != pendingOnly)
                return;

            _isLoading = false;

            if (result.IsSuccess)
                _invoices = InvoiceRules.Sort(result.Value ?? []);
            else if (result.Errors.Any(E => E.Type == ErrorType.Unauthorized))
                _navigationManager.NavigateTo("/login");
            else if (result.Errors.Any(E => E.Type == ErrorType.NotFound))
                _invoices = [];
            else
            {
                _invoices = [];
                _snackbar.Add(InvoiceRules.GetErrorMessage(result.Errors.FirstOrDefault(), "Failed to load invoices."), Severity.Error);
            }
        }
    }
}
