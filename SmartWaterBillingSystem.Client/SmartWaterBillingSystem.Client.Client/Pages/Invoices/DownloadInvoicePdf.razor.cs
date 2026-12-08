namespace SmartWaterBillingSystem.Client.Client.Pages.Invoices
{
    public partial class DownloadInvoicePdf(IInvoiceService _invoiceService, IJSRuntime _jsRuntime, ISnackbar _snackbar)
    {
        [Parameter, EditorRequired]
        public string InvoiceNumber { get; set; } = string.Empty;

        private bool _isDownloading;

        private Task DownloadAsync() => ProcessPdfAsync(openInBrowser: false);

        private Task OpenAsync() => ProcessPdfAsync(openInBrowser: true);

        private async Task ProcessPdfAsync(bool openInBrowser)
        {
            if (_isDownloading)
                return;

            _isDownloading = true;

            string? tabId = openInBrowser ? Guid.NewGuid().ToString("N") : null;

            var closePreviewTab = false;

            try
            {
                if (tabId is not null)
                {
                    var tabOpened = await _jsRuntime.InvokeAsync<bool>( "openInvoicePdfTab", tabId);

                    if (!tabOpened)
                    {
                        _snackbar.Add( "The browser blocked the new tab. Allow pop-ups and try again.", Severity.Warning);
                        return;
                    }

                    closePreviewTab = true;
                }

                var result = await _invoiceService.GetInvoicePdfAsync(InvoiceNumber);

                if (!result.IsSuccess || result.Value is null)
                {
                    _snackbar.Add( InvoiceRules.GetErrorMessage( result.Errors.FirstOrDefault(), "Failed to get the invoice PDF."), Severity.Error);
                    return;
                }

                using var streamReference = new DotNetStreamReference(new MemoryStream(result.Value));

                if (tabId is null)
                    await _jsRuntime.InvokeVoidAsync( "downloadFileFromStream", $"Invoice_{InvoiceNumber}.pdf", streamReference);
                else
                {
                    var opened = await _jsRuntime.InvokeAsync<bool>( "showInvoicePdfInTab", tabId, streamReference);
                    if (opened)
                        closePreviewTab = false;
                    else
                        _snackbar.Add("Could not open the invoice PDF.", Severity.Error);
                }
            }
            catch (JSException)
            {
                _snackbar.Add( openInBrowser ? "The browser could not open the invoice PDF." : "The browser could not save the invoice PDF.", Severity.Error);
            }
            finally
            {
                if (closePreviewTab && tabId is not null)
                {
                    try
                    {
                        await _jsRuntime.InvokeVoidAsync( "closeInvoicePdfTab", tabId);
                    }
                    catch (JSException)
                    {
                        _snackbar.Add("The PDF was downloaded but the browser could not save it.", Severity.Error);
                    }
                }

                _isDownloading = false;
            }
        }
    }
}
