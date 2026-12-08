namespace SmartWaterBillingSystem.Client.Client.Services.InvoiceClient
{
    public interface IInvoiceService
    {
        Task<Result<InvoiceClientDto>> CreateInvoiceAsync(CreateInvoiceClientDto createInvoiceDto);
        Task<Result<IReadOnlyList<InvoiceClientDto>>> GetSubscriptionInvoiceAsync(string subscriptionNumber);
        Task<Result<IReadOnlyList<InvoiceClientDto>>> GetPendingInvoiceAsync(string subscriptionNumber);
        Task<Result<byte[]>> GetInvoicePdfAsync(string invoiceNumber);
    }
}
