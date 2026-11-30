namespace SmartWaterBillingSystem.Client.Client.Pages.SlideDistributions
{
    public static class SlideDistributionRules
    {
        public const int OpenEndedLimit = 9999;
        public const decimal MaxPrice = 9999.99m;

        public static List<SlideDistributionClientDto> Sort(IEnumerable<SlideDistributionClientDto> slides)
              => [.. slides.OrderBy(S => S.HouseType, StringComparer.Ordinal)
                 .ThenBy(S => S.AmountExpenditureSlide).ThenBy(S => S.SlideNumber, StringComparer.Ordinal)];

        public static int GetPreviousLimit(IEnumerable<SlideDistributionClientDto> slides, SlideDistributionClientDto slide)
                  => slides.Where(S => S.HouseType == slide.HouseType && S.AmountExpenditureSlide < slide.AmountExpenditureSlide)
                    .Select(S => S.AmountExpenditureSlide)
                    .DefaultIfEmpty(0)
                    .Max();

        public static int? GetNextLimit(IEnumerable<SlideDistributionClientDto> slides, SlideDistributionClientDto slide)
                  => slides.Where(S => S.HouseType == slide.HouseType && S.AmountExpenditureSlide > slide.AmountExpenditureSlide)
                    .Select(S => (int?)S.AmountExpenditureSlide)
                    .Min();

        public static string FormatRange(IEnumerable<SlideDistributionClientDto> slides, SlideDistributionClientDto slide)
        {
            var from = GetPreviousLimit(slides, slide) + 1;
            return slide.AmountExpenditureSlide >= OpenEndedLimit ? $"{from:N0}+ m³" : $"{from:N0} – {slide.AmountExpenditureSlide:N0} m³";
        }
    }
}
