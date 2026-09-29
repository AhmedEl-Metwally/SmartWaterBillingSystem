namespace SmartWaterBillingSystem.Client.Client.Pages.Subscription
{
    public partial class SubscriptionCreateDialog(ISubscriberService _subscriberService, ISubscriptionService _subscriptionService, ISnackbar _snackbar)
    {
        [CascadingParameter]
        private IMudDialogInstance MudDialog { get; set; } = null!;
        [Parameter]
        public string SubscriberNumber { get; set; } = string.Empty;
        [Parameter]
        public List<TypesOfRealEstateClientDto> HouseType { get; set; } = [];

        private string? _nextNumber; 
        private string? _subscriberError;
        private string _houseType = string.Empty; 
        private string _note = string.Empty; 

        private bool _isLoading = true;
        private bool _isValid;
        private bool _isThereSanitation;
        private bool _isSaving;

        private SubscriberClientDto? _subscriber;
        private MudForm? _form;

        private int _floors;
        private int _lastReading;


        protected override async Task OnInitializedAsync()
        {
            var subscriber = _subscriberService.GetSubscriberByIdAsync(SubscriberNumber);
            var nextNumber = _subscriptionService.GetNextSubscriptionNumberAsync();
            await Task.WhenAll(subscriber, nextNumber);

            var subscriberResult = await subscriber;
            if (subscriberResult.IsSuccess)
                _subscriber = subscriberResult.Value;
            else
                _subscriberError = subscriberResult.Errors.Any(E => E.Type == ErrorType.NotFound) ? "No subscriber found with this ID. Add the subscriber first." : subscriberResult.Errors.FirstOrDefault()?.Message ?? "Could not verify the subscriber.";

            var nextNumberResult = await nextNumber;
            if (nextNumberResult.IsSuccess)
                _nextNumber = nextNumberResult.Value;

            _isLoading = false;
        }

        private async Task Submit()
        {
            if (_form is null || _subscriber is null)
                return;
            await _form.ValidateAsync();
            if (!_form.IsValid)
                return;

            _isSaving = true;
            var note = _note ?? string.Empty;
            var createDto = new CreateSubscriptionClientDto(_floors,_isThereSanitation,_lastReading,note, SubscriberNumber, _houseType);
            var result = await _subscriptionService.CreateSubscriptionAsync(createDto);
            _isSaving = false;

            if (result.IsSuccess && !string.IsNullOrEmpty(result.Value))
            {
                _snackbar.Add($"Subscription {result.Value} created successfully.", Severity.Success);
                var created = new SubscriptionClientDto(result.Value, _floors, _isThereSanitation, _lastReading, note, SubscriberNumber, _houseType);
                MudDialog.Close(DialogResult.Ok(created));
            }
            else
            {
                var error = result.Errors.FirstOrDefault();
                _snackbar.Add(error?.Message ?? "An error occurred while creating the subscription.", Severity.Error);
            }
        }

        private void Cancel() => MudDialog.Cancel();
    }
}
