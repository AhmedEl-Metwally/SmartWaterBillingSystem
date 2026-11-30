namespace SmartWaterBillingSystem.Client.Client.Pages.SlideDistributions
{
    public partial class SlideDistributionUpdateDialog(ISlideDistributionService _slideDistributionService, ISnackbar _snackbar)
    {
        [CascadingParameter]
        private IMudDialogInstance MudDialog { get; set; } = null!;
        [Parameter, EditorRequired]
        public SlideDistributionClientDto Slide { get; set; } = null!;
        [Parameter]
        public List<SlideDistributionClientDto> AllSlides { get; set; } = [];
        [Parameter]
        public string HouseTypeName { get; set; } = string.Empty;

        private const decimal MinPrice = 0m;

        private MudForm? _form;
        private bool _isSaving;

        private string _description = string.Empty;
        private int _limit;
        private decimal _waterPrice;
        private decimal _sewagePrice;
        private string _note = string.Empty;

        private int _previousLimit;
        private int? _nextLimit;

        protected override void OnInitialized()
        {
            _description = Slide.SlideDescription;
            _limit = Slide.AmountExpenditureSlide;
            _waterPrice = Slide.PricePerCubicMeterOfWater;
            _sewagePrice = Slide.PriceServiceSewage;
            _note = Slide.SlideDistributionNote ?? string.Empty;

            _previousLimit = SlideDistributionRules.GetPreviousLimit(AllSlides, Slide);
            _nextLimit = SlideDistributionRules.GetNextLimit(AllSlides, Slide);
        }


        private bool IsLimitLocked => _nextLimit is null && Slide.AmountExpenditureSlide >= SlideDistributionRules.OpenEndedLimit;

        private bool HasChanges => _description.Trim() != Slide.SlideDescription
            || _limit != Slide.AmountExpenditureSlide
            || _waterPrice != Slide.PricePerCubicMeterOfWater
            || _sewagePrice != Slide.PriceServiceSewage
            || _note.Trim() != (Slide.SlideDistributionNote ?? string.Empty);

        private string LimitHelperText
        {
            get
            {
                if (IsLimitLocked)
                    return "Top slab stays open-ended so all remaining consumption is billed.";

                var from = _previousLimit + 1;
                var max = _nextLimit is { } next ? next - 1 : SlideDistributionRules.OpenEndedLimit;
                return $"Applies to {from:N0} – {_limit:N0} m³. Allowed: {from:N0} – {max:N0}.";
            }
        }

        private Func<int, string?> LimitValidator => ValidateLimit;
        private Func<decimal, string?> PriceValidator => ValidatePrice;

        private string? ValidateLimit(int value)
        {
            if (value <= _previousLimit)
                return $"Must be greater than the previous slab limit ({_previousLimit:N0}).";
            if (_nextLimit is { } next && value >= next)
                return $"Must be less than the next slab limit ({next:N0}).";
            if (value > SlideDistributionRules.OpenEndedLimit)
                return $"Cannot exceed {SlideDistributionRules.OpenEndedLimit:N0}.";
            return null;
        }

        private static string? ValidatePrice(decimal value)
        {
            if (value < MinPrice)
                return "Price cannot be negative.";
            if (value > SlideDistributionRules.MaxPrice)
                return $"Price cannot exceed {SlideDistributionRules.MaxPrice:N2}.";
            if (decimal.Round(value, 2) != value)
                return "Use at most two decimal places.";
            return null;
        }

        private async Task Submit()
        {
            if (_form is null)
                return;
            await _form.ValidateAsync();
            if (!_form.IsValid)
                return;

            _isSaving = true;
            var updateDto = new SlideDistributionClientDto(Slide.SlideNumber, _description.Trim(), _limit, _waterPrice, _sewagePrice, _note.Trim(), Slide.HouseType);
            var result = await _slideDistributionService.UpdateSlideDistributionsAsync(updateDto);
            _isSaving = false;

            if (result.IsSuccess && result.Value is not null)
            {
                _snackbar.Add($"Slab {Slide.SlideNumber} updated successfully.", Severity.Success);
                MudDialog.Close(DialogResult.Ok(result.Value));
            }
            else
            {
                var error = result.Errors.FirstOrDefault();
                _snackbar.Add(error?.Message ?? "An error occurred while updating the slab.", Severity.Error);
            }
        }

        private void Cancel() => MudDialog.Cancel();
    }
}
