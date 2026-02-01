using System.Net.Http.Json;
using BookHub.LoanService.Application.Services;
using BookHub.Shared.DTOs;

namespace BookHub.BlazorClient.Services;

public class LoanService : ILoanService
{
    private readonly HttpClient _httpClient;

    public LoanService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct = default)
    {
        return await _httpClient.GetFromJsonAsync<DashboardStatsDto>("api/loans/stats", ct) 
               ?? new DashboardStatsDto(0, 0, 0, 0);
    }

    public async Task<LoanDto> CreateLoanAsync(CreateLoanDto createLoanDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/loans", createLoanDto);
        
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erreur lors de l'emprunt : {error}");
        }

        return await response.Content.ReadFromJsonAsync<LoanDto>() 
               ?? throw new InvalidOperationException("Le serveur a renvoyé une réponse vide.");
    }

    public async Task<LoanDto?> ReturnLoanAsync(Guid loanId)
    {
        var response = await _httpClient.PutAsync($"api/loans/{loanId}/return", null);
        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<LoanDto>();
    }

    public async Task<IEnumerable<LoanDto>> GetUserLoansAsync(Guid userId)
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<LoanDto>>($"api/loans/user/{userId}") 
               ?? Enumerable.Empty<LoanDto>();
    }

    public async Task<IEnumerable<LoanDto>> GetOverdueLoansAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<LoanDto>>("api/loans/overdue") 
               ?? Enumerable.Empty<LoanDto>();
    }

    public async Task<IEnumerable<LoanDto>> GetAllLoansAsync(CancellationToken ct = default)
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<LoanDto>>("api/loans", ct) 
               ?? Enumerable.Empty<LoanDto>();
    }

    public async Task<LoanDto?> GetLoanByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _httpClient.GetFromJsonAsync<LoanDto?>($"api/loans/{id}", ct);
    }

    public async Task<IEnumerable<LoanDto>> GetLoansByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await GetUserLoansAsync(userId);
    }
}