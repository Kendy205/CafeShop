using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using CafeShop.DTO.Auth.Responses;
using Xunit;

namespace CafeShop.Test.Integration
{
    public class ApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ApiIntegrationTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData("/api/category")]
        [InlineData("/api/product")]
        [InlineData("/api/news")]
        [InlineData("/api/storeprofiles")]
        public async Task PublicGetEndpoints_ReturnSuccessStatusCode(string url)
        {
            var response = await _client.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            Assert.True(response.StatusCode == HttpStatusCode.OK, $"Status: {response.StatusCode}, Body: {body}");
        }

        [Fact]
        public async Task ProtectedUserEndpoint_WithoutToken_ReturnsUnauthorized()
        {
            var response = await _client.GetAsync("/api/cart");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task AuthFlow_RegisterLoginAndAccessProtectedEndpoint_Succeeds_AndBlocksAdminRoute()
        {
            // 1. Register
            var registerPayload = new RegisterRequestDto
            {
                Username = "integration_user",
                Password = "Password123!",
                FullName = "Integration Test User"
            };
            var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerPayload);
            var regBody = await registerResponse.Content.ReadAsStringAsync();
            Assert.True(registerResponse.StatusCode == HttpStatusCode.OK, $"Register failed: {registerResponse.StatusCode} - {regBody}");

            // 2. Login
            var loginPayload = new LoginRequestDto
            {
                Username = "integration_user",
                Password = "Password123!"
            };
            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginPayload);
            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var loginJson = await loginResponse.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(loginJson);
            string? token = null;
            if (doc.RootElement.TryGetProperty("data", out var dataEl) && dataEl.TryGetProperty("accessToken", out var dataTokenEl))
                token = dataTokenEl.GetString();
            else if (doc.RootElement.TryGetProperty("accessToken", out var rootTokenEl))
                token = rootTokenEl.GetString();

            Assert.False(string.IsNullOrWhiteSpace(token));

            // 3. Access protected User endpoint (/api/cart) with JWT
            var authedRequest = new HttpRequestMessage(HttpMethod.Get, "/api/cart");
            authedRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var cartResponse = await _client.SendAsync(authedRequest);
            Assert.Equal(HttpStatusCode.OK, cartResponse.StatusCode);

            // 4. Access Admin endpoint (/api/admin/dashboard/summary or /api/admin/order) with USER role -> 403 Forbidden
            var adminRequest = new HttpRequestMessage(HttpMethod.Get, "/api/admin/order");
            adminRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var adminResponse = await _client.SendAsync(adminRequest);
            Assert.Equal(HttpStatusCode.Forbidden, adminResponse.StatusCode);
        }
    }
}
