namespace SmartWaterBillingSystem.Client.Client.Pages.Subscription
{
    public partial class CreateSubscription(IDialogService _dialogService)
    {
        [Parameter]
        public string SubscriberNumber { get; set; } = string.Empty;
        [Parameter]
        public List<TypesOfRealEstateClientDto> HouseType { get; set; } = [];
        [Parameter]
        public EventCallback<SubscriptionClientDto> OnSubscriptionCreated { get; set; }
        private bool HasSubscriber => !string.IsNullOrWhiteSpace(SubscriberNumber);


        private async Task OpenCreateDialog()
        {
            var parameters = new DialogParameters<SubscriptionCreateDialog>
            {
                {D => D.SubscriberNumber,SubscriberNumber },
                {D => D.HouseType,HouseType }
            };
            var options = new DialogOptions { MaxWidth = MaxWidth.Small, FullWidth = true, BackdropClick = true };
            var dialog = await _dialogService.ShowAsync<SubscriptionCreateDialog>("Create Subscription", parameters, options);
            var result = await dialog.Result;

            if (result is not null && !result.Canceled && result.Data is SubscriptionClientDto created)
                await OnSubscriptionCreated.InvokeAsync(created);
        }
    }
}
