using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BookHub.LoanService.Domain.Ports;
using BookHub.Shared.DTOs;
using Microsoft.AspNetCore.Http;

namespace BookHub.LoanService.Infrastructure.HttpClients;

public class UserServiceClient : IUserServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserServiceClient(
        HttpClient httpClient, 
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<UserDto?> GetUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var httpContext = _httpContextAccessor.HttpContext;
        
            if (httpContext != null && httpContext.Request.Headers.TryGetValue("Authorization", out var token))
            {
                _httpClient.DefaultRequestHeaders.Remove("Authorization");
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", token.ToString());
            }

            var response = await _httpClient.GetAsync($"api/users/{userId}", cancellationToken);

            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<UserDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (Exception ex)
        {
            return null;
        }
    }
    
    public async Task<int> GetUsersCountAsync(CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("api/users/count", ct);

            if (!response.IsSuccessStatusCode) 
            {
                return 0;
            }

            return await response.Content.ReadFromJsonAsync<int>(cancellationToken: ct);
        }
        catch (Exception ex)
        {
            return 0;
        }
    }    
}