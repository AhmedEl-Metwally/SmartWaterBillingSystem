namespace SmartWaterBillingSystem.Client.Client.Pages.Invoices
{
    public partial class InvoiceCreateDialog(IInvoiceService _invoiceService, ISnackbar _snackbar)
    {
        [CascadingParameter]
        private IMudDialogInstance MudDialog { get; set; } = null!;
        [Parameter, EditorRequired]
        public SubscriptionClientDto Subscription { get; set; } = null!;
        [Parameter]
        public string HouseTypeName { get; set; } = string.Empty;
        private MudForm? _form;
        private bool _isSaving;
        private int _currentReading;
        private decimal _currencyRate = InvoiceRules.DefaultCurrencyRate;
        private DateTime? _from;
        private DateTime? _to;

        protected override void OnInitialized()
        {
            var (from, to) = InvoiceRules.GetDefaultPeriod(DateTime.Today);
            _from = from;
            _to = to;
        }

        private string PreviousReadingText => Subscription.TheLastReadingOfTheMeter.ToString("N0");
        private string ReadingHelperText => InvoiceRules.GetConsumptionSummary(_currentReading, Subscription.TheLastReadingOfTheMeter, Subscription.TheNumberOfFloorsOfTheHouse);
        private Func<int, string?> ReadingValidator => ValidateReading;
        private Func<decimal, string?> RateValidator => InvoiceRules.ValidateCurrencyRate;
        private Func<DateTime?, string?> FromValidator => ValidateFrom;
        private Func<DateTime?, string?> ToValidator => ValidateTo;

        private async Task Submit()
        {
            if (_form is null || _isSaving)
                return;
            await _form.ValidateAsync();
            if (!_form.IsValid || _from is null || _to is null)
                return;

            _isSaving = true;
            var createDto = new CreateInvoiceClientDto(Subscription.SubscriptionNumber, _currentReading, _currencyRate, _from.Value.Date, _to.Value.Date);
            var result = await _invoiceService.CreateInvoiceAsync(createDto);
            _isSaving = false;

            if (result.IsSuccess && result.Value is not null)
            {
                _snackbar.Add($"Invoice {result.Value.InvoiceNumber} created successfully.", Severity.Success);
                MudDialog.Close(DialogResult.Ok(result.Value));
            }
            else
                _snackbar.Add(InvoiceRules.GetErrorMessage(result.Errors.FirstOrDefault(), "An error occurred while creating the invoice."), Severity.Error);
        }

        private void Cancel() => MudDialog.Cancel();
        private string? ValidateReading(int value) => InvoiceRules.ValidateReading(value, Subscription.TheNumberOfFloorsOfTheHouse);
        private string? ValidateFrom(DateTime? value) => InvoiceRules.ValidateFrom(value, DateTime.Today);
        private string? ValidateTo(DateTime? value) => InvoiceRules.ValidateTo(_from, value, DateTime.Today);
    }
}
