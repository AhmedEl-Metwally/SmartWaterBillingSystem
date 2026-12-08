namespace SmartWaterBillingSystem.Client.Client.Pages.Invoices
{
    public static class InvoiceRules
    {
        public const decimal DefaultCurrencyRate = 1.5m;
        public const decimal MaxCurrencyRate = 1000m;
        private const int MaxErrorMessageLenght = 300;

        public static (DateTime from, DateTime to) GetDefaultPeriod(DateTime today)
        {
            var fristOfMonth = new DateTime(today.Year, today.Month, 1);
            return (fristOfMonth.AddMonths(-1), fristOfMonth.AddDays(-1));
        }

        public static List<InvoiceClientDto> Sort(IEnumerable<InvoiceClientDto> invoices)
            => [.. invoices.OrderByDescending(I => I.InvoiceDate).ThenByDescending(I => I.InvoiceNumber, StringComparer.Ordinal)];

        public static string? ValidateReading(int current, int previous)
        {
            if (current <= 0)
                return "Current reading must be greater than zero.";
            if (current < previous)
                return $"Cannot be less than the previous reading ({previous:N0}).";
            return null;
        }

        public static string? ValidateCurrencyRate(decimal rate)
        {
            if (rate <= 0)
                return "Currency rate must be greater than zero.";
            if (rate > MaxCurrencyRate)
                return $"Currency rate cannot exceed {MaxCurrencyRate:N2}.";
            if (decimal.Round(rate, 2) != rate)
                return "Use at most two decimal places.";
            return null;
        }

        public static string? ValidateFrom(DateTime? from, DateTime today)
        {
            if (from is null)
                return "Please select a start date.";
            if (from.Value.Date > today.Date)
                return "Start date cannot be in the future.";
            return null;
        }

        public static string? ValidateTo(DateTime? from, DateTime? to, DateTime today)
        {
            if (to is null)
                return "End date is required.";
            if (to.Value.Date > today.Date)
                return "End date cannot be in the future.";
            if (from is { } start && to.Value.Date <= start.Date)
                return "End date must be after the start date.";
            return null;
        }

        public static string GetConsumptionSummary(int current, int previous, int unit)
        {
            var consumption = current - previous;
            if (consumption < 0)
                return $"Must be at least the previous reading ({previous:N0}).";
            if (consumption == 0)
                return $"No consumption since the last reading";

            var summary = $"Consumption: {consumption:N0} m³";
            if (unit > 0)
                summary += $". {(decimal)consumption / unit:N2} m³ per unit({unit} units)";
            return summary;
        }

        public static string GetErrorMessage(ErrorDetails? error, string fallback)
        {
            var message = error?.Message;
            if (string.IsNullOrWhiteSpace(message) || message.Length > MaxErrorMessageLenght || message.TrimStart().StartsWith('<'))
                return fallback;
            return message;
        }
    }
}