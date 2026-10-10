namespace SmartWaterBillingSystem.Client.Client.Services.Authentications
{
    public class AuthClientService(HttpClient _httpClient, AuthenticationStateProvider _authenticationStateProvider) : ApiClientBase(_httpClient), IAuthClientService
    {
        public async Task<string?> RegisterAsync(RegisterClientDto registerClientDto)
        {
            var response = await PostAsync<string>("api/Authentications/Register", registerClientDto);
            return response.IsSuccess ? null : response.Errors?.FirstOrDefault()?.Message ?? "Registration failed. Please try again.";
        }

        public async Task<string?> LoginAsync(LoginClientDto loginDto)
        {
            var response = await PostAsync<string>("api/Authentications/Login", loginDto);
            if (response.IsSuccess && !string.IsNullOrEmpty(response.Value))
            {
                var token = response.Value;
                JwtAuthorizationHandler.LocalTokenCache = token;
                await ((CustomAuthStateProvider)_authenticationStateProvider).NotifyUserLogin(token);
                return null;
            }
            return response.Errors?.FirstOrDefault()?.Message ?? "Incorrect username or password";
        }

        public async Task LogoutAsync()
        {
            JwtAuthorizationHandler.LocalTokenCache = null;
            await ((CustomAuthStateProvider)_authenticationStateProvider).NotifyUserLogout();
        }
    }
}


