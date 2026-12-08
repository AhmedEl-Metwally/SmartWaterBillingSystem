namespace SmartWaterBillingSystem.Client.Client.Services.InvoiceClient
{
    public class InvoiceService(HttpClient _httpClient) : ApiClientBase(_httpClient), IInvoiceService
    {
        private const string BaseUrl = "api/invoices";

        public Task<Result<InvoiceClientDto>> CreateInvoiceAsync(CreateInvoiceClientDto createInvoiceDto)
            => PostAsync<InvoiceClientDto>(BaseUrl, createInvoiceDto);

        public Task<Result<IReadOnlyList<InvoiceClientDto>>> GetSubscriptionInvoiceAsync(string subscriptionNumber)
            => GetAsync<IReadOnlyList<InvoiceClientDto>>($"{BaseUrl}/subscription/{Uri.EscapeDataString(subscriptionNumber)}");

        public Task<Result<IReadOnlyList<InvoiceClientDto>>> GetPendingInvoiceAsync(string subscriptionNumber)
            => GetAsync<IReadOnlyList<InvoiceClientDto>>($"{BaseUrl}/pending/{Uri.EscapeDataString(subscriptionNumber)}");

        public Task<Result<byte[]>> GetInvoicePdfAsync(string invoiceNumber)
            => GetBytesAsync($"{BaseUrl}/{Uri.EscapeDataString(invoiceNumber)}/pdf");
    }
}
