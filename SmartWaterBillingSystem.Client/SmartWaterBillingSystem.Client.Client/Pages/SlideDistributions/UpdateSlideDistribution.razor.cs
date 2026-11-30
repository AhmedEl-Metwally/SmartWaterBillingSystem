namespace SmartWaterBillingSystem.Client.Client.Pages.SlideDistributions
{
    public partial class UpdateSlideDistribution(IDialogService _dialogService)
    {
        [Parameter, EditorRequired]
        public SlideDistributionClientDto Slide { get; set; } = null!;
        [Parameter]
        public List<SlideDistributionClientDto> AllSlides { get; set; } = [];
        [Parameter]
        public string HouseTypeName { get; set; } = string.Empty;
        [Parameter]
        public EventCallback<SlideDistributionClientDto> OnSlideUpdated { get; set; }

        private async Task OpenUpdateDialog()
        {
            var parameters = new DialogParameters<SlideDistributionUpdateDialog>
            {
                { D => D.Slide, Slide },
                { D => D.AllSlides, AllSlides },
                { D => D.HouseTypeName, HouseTypeName }
            };
            var options = new DialogOptions { MaxWidth = MaxWidth.Small, FullWidth = true, BackdropClick = true };
            var dialog = await _dialogService.ShowAsync<SlideDistributionUpdateDialog>("Edit Slab", parameters, options);
            var result = await dialog.Result;

            if (result is not null && !result.Canceled && result.Data is SlideDistributionClientDto updated)
                await OnSlideUpdated.InvokeAsync(updated);
        }
    }
}
