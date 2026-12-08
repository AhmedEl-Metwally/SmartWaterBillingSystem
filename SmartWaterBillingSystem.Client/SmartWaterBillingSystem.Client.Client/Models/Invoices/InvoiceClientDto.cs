namespace SmartWaterBillingSystem.Client.Client.Models.Invoices
{
    public record InvoiceClientDto(string InvoiceNumber, string SubscriptionNumber, DateTime InvoiceDate, int AmountOfConsumption, decimal TheValueOfWaterConsumption, decimal WasteWaterConsumptionValue, decimal ServiceFee, decimal TaxValue, decimal TotalBill);

}
