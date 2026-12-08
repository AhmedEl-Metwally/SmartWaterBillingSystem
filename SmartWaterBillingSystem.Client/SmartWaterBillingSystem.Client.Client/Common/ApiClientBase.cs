namespace SmartWaterBillingSystem.Client.Client.Common
{
    public class ApiClientBase(HttpClient _httpClient)
    {
        private static readonly JsonSerializerOptions _jsonSerializerOptions = new(JsonSerializerDefaults.Web);

        protected Task<Result<T>> GetAsync<T>(string url) => SendAsync<T>(() => _httpClient.GetAsync(url));

        protected Task<Result<T>> PostAsync<T>(string url, object payload) => SendAsync<T>(() => _httpClient.PostAsJsonAsync(url, payload));

        protected Task<Result<T>> PutAsync<T>(string url, object payload) => SendAsync<T>(() => _httpClient.PutAsJsonAsync(url, payload));

        protected async Task<Result<byte[]>> GetBytesAsync(string url)
        {
            try
            {
                var result = await _httpClient.GetAsync(url);
                if (result.IsSuccessStatusCode)
                    return Result<byte[]>.Success(await result.Content.ReadAsByteArrayAsync());

                var errorContent = await result.Content.ReadAsStringAsync();
                return result.ToFailureResultAsync<byte[]>(errorContent);
            }
            catch (Exception ex)
            {
                return Result<byte[]>.Failure("Client.Exception", $"An unexpected error occurred: {ex.Message}", ErrorType.Failure);
            }
        }

        protected async Task<Result<bool>> ExecuteAsync(Func<Task<HttpResponseMessage>> sendRequest)
        {
            try
            {
                var response = await sendRequest();
                if (response.IsSuccessStatusCode)
                    return Result<bool>.Success(true);

                var errorContent = await response.Content.ReadAsStringAsync();
                return response.ToFailureResultAsync<bool>(errorContent);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure("Client.Exception", $"An unexpected error occurred: {ex.Message}", ErrorType.Failure);
            }
        }


        // Helper method
        private static async Task<Result<T>> SendAsync<T>(Func<Task<HttpResponseMessage>> sendRequest)
        {
            try
            {
                var response = await sendRequest();
                return await ReadResultAsync<T>(response);
            }
            catch (Exception ex)
            {
                return Result<T>.Failure("Client.Exception", $"An unexpected error occurred: {ex.Message}", ErrorType.Failure);
            }
        }

        private static async Task<Result<T>> ReadResultAsync<T>(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                var resultData = await response.Content.ReadFromJsonAsync<Result<T>>(_jsonSerializerOptions);
                return resultData ?? Result<T>.Failure("DeserializationError", "Failed to deserialize response.", ErrorType.Failure);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return response.ToFailureResultAsync<T>(errorContent);
        }
    }
}
