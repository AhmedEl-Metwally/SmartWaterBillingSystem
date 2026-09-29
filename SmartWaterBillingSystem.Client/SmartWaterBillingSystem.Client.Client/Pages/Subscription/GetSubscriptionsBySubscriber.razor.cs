namespace SmartWaterBillingSystem.Client.Client.Pages.Subscription
{
    public partial class GetSubscriptionsBySubscriber(ISubscriptionService _subscriptionService,ISnackbar _snackbar)
    {
        [Parameter]
        public EventCallback<SubscriptionsSearchResult> OnSubscriptionsFound { get; set; }
        private string _searchId = string.Empty;
        private bool _isSearching;

        private async Task SearchAsync()
        {
            var subscriberId = _searchId.Trim();
            if (subscriberId.Length != 10)
            {
                _snackbar.Add("Subscriber number must be exactly 10 characters long.", Severity.Error);
                return;
            }

            _isSearching = true;
            var result = await _subscriptionService.GetSubscriptionsBySubscriberAsync(subscriberId);
            _isSearching = false;

            if (result.IsSuccess)
            {
                var subscriptions = result.Value?.ToList() ?? [];
                _snackbar.Add($"{subscriptions.Count} subscriptions for subscriber {subscriberId}.", Severity.Success);
                await OnSubscriptionsFound.InvokeAsync(new SubscriptionsSearchResult(subscriberId, subscriptions));
            }
            else if (result.Errors.Any(E => E.Type == ErrorType.NotFound))
            {
                _snackbar.Add($"No subscriptions found for subscriber {subscriberId}.", Severity.Info);
                await OnSubscriptionsFound.InvokeAsync(new SubscriptionsSearchResult(subscriberId, []));
            }
            else
            {
                var error = result.Errors.FirstOrDefault();
                _snackbar.Add(error?.Message ?? "An error occurred while searching for subscriptions.", Severity.Error);
            }
        }

        private async Task OnKeyDownHandle(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
                await SearchAsync();
        }
    }
}
