namespace SmartWaterBillingSystem.Client.Client.Pages.Invoices
{
    public partial class CreateInvoice(IDialogService _dialogService)
    {
        [Parameter]
        public SubscriptionClientDto? Subscription { get; set; }
        [Parameter]
        public bool HasSlabs { get; set; }
        [Parameter]
        public string HouseTypeName { get; set; } = string.Empty;
        [Parameter]
        public EventCallback<InvoiceClientDto> OnInvoiceCreated { get; set; }

        private bool CanCreate => Subscription is not null && HasSlabs;

        private string DisabledReason => Subscription is null ? "Select a subscription first" : "Add slabs for this property type first";

        private async Task OpenCreateDialog()
        {
            if (Subscription is null)
                return;

            var parameters = new DialogParameters<InvoiceCreateDialog>
            {
                {D => D.Subscription,Subscription },
                {D => D.HouseTypeName,HouseTypeName  }
            };
            var options = new DialogOptions { MaxWidth = MaxWidth.Small, FullWidth = true, BackdropClick = false };
            var dialog = await _dialogService.ShowAsync<InvoiceCreateDialog>("Create Invoice", parameters, options);
            var result = await dialog.Result;

            if (result is not null && !result.Canceled && result.Data is InvoiceClientDto created)
                await OnInvoiceCreated.InvokeAsync(created);
        }
    }
}
