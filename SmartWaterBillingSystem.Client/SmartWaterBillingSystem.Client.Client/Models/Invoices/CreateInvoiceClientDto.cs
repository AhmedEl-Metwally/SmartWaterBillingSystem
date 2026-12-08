namespace SmartWaterBillingSystem.Client.Client.Models.Invoices
{
    public record CreateInvoiceClientDto(string SubscriptionNumber, int CurrentReading, decimal CurrencyRate, DateTime FromTheDateOf, DateTime FromTheDateTo);

}
