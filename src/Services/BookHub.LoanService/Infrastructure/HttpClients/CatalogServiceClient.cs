using System.Net.Http.Json;
using BookHub.LoanService.Domain.Ports;
using BookHub.Shared.DTOs;

namespace BookHub.LoanService.Infrastructure.HttpClients;

public class CatalogServiceClient : ICatalogServiceClient
{
    private readonly HttpClient _httpClient;

    public CatalogServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<BookDto?> GetBookAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<BookDto>($"api/books/{bookId}", cancellationToken);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<bool> DecrementAvailabilityAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsync($"api/books/{bookId}/decrement-availability", null, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    public async Task<bool> IncrementAvailabilityAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsync($"api/books/{bookId}/increment-availability", null, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }
    
    public async Task<int> GetBooksCountAsync(CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("api/books/count", ct);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<int>(cancellationToken: ct);
        }
        catch (HttpRequestException)
        {
            return 0;
        }
    }
}
