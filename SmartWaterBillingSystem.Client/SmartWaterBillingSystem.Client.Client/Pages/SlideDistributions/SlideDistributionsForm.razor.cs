namespace SmartWaterBillingSystem.Client.Client.Pages.SlideDistributions
{
    public partial class SlideDistributionsForm(ISlideDistributionService _slideDistributionService, ITypesOfRealEstateService _typesOfRealEstateService, ISnackbar _snackbar, NavigationManager _navigationManager)
    {
        private List<SlideDistributionClientDto> _slides = [];
        private List<SlideDistributionClientDto> _visibleSlides = [];
        private List<TypesOfRealEstateClientDto> _houseTypes = [];
        private List<TypesOfRealEstateClientDto> _typesWithoutSlides = [];
        private bool _isLoading = true;
        private string _searchString = string.Empty;
        private string? _selectedHouseType;

        protected override async Task OnInitializedAsync()
        {
            var slidesTask = _slideDistributionService.GetAllSlideDistributionsAsync();
            var typesTask = _typesOfRealEstateService.GetAllTypesOfRealEstatesAsync();
            await Task.WhenAll(slidesTask, typesTask);

            var slidesResult = await slidesTask;
            var typesResult = await typesTask;

            if (slidesResult.Errors.Any(E => E.Type == ErrorType.Unauthorized) || typesResult.Errors.Any(E => E.Type == ErrorType.Unauthorized))
            {
                _navigationManager.NavigateTo("/login");
                return;
            }

            if (typesResult.IsSuccess)
                _houseTypes = typesResult.Value?.ToList() ?? [];
            else
                _snackbar.Add(typesResult.Errors.FirstOrDefault()?.Message ?? "Failed to load property types.", Severity.Error);

            if (slidesResult.IsSuccess)
                _slides = SlideDistributionRules.Sort(slidesResult.Value ?? []);
            else if (!slidesResult.Errors.Any(E => E.Type == ErrorType.NotFound))
                _snackbar.Add(slidesResult.Errors.FirstOrDefault()?.Message ?? "Failed to load slide distributions.", Severity.Error);

            RefreshView();
            _isLoading = false;
        }

        private void OnHouseTypeChanged(string? houseType)
        {
            _selectedHouseType = houseType;
            RefreshView();
        }

        private void HandleSlideUpdated(SlideDistributionClientDto updated)
        {
            _slides = SlideDistributionRules.Sort(_slides.Select(S => S.SlideNumber == updated.SlideNumber && S.HouseType == updated.HouseType ? updated : S));
            RefreshView();
        }

        private void RefreshView()
        {
            _visibleSlides = string.IsNullOrEmpty(_selectedHouseType) ? _slides : _slides.Where(S => S.HouseType == _selectedHouseType).ToList();
            _typesWithoutSlides = _houseTypes.Where(T => !_slides.Any(S => S.HouseType == T.HouseType)).ToList();
        }

        private string GetHouseTypeName(string houseType) => _houseTypes.FirstOrDefault(H => H.HouseType == houseType)?.TypesName ?? houseType;

        private Func<SlideDistributionClientDto, bool> _quickFilter => S =>
        {
            if (string.IsNullOrWhiteSpace(_searchString)) return true;
            if (S.SlideNumber.Contains(_searchString, StringComparison.OrdinalIgnoreCase)) return true;
            if (S.SlideDescription.Contains(_searchString, StringComparison.OrdinalIgnoreCase)) return true;
            if (S.SlideDistributionNote?.Contains(_searchString, StringComparison.OrdinalIgnoreCase) ?? false) return true;
            if (GetHouseTypeName(S.HouseType).Contains(_searchString, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        };
    }
}
