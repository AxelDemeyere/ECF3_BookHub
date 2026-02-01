namespace BookHub.LoanService.Application.Services;

using BookHub.LoanService.Domain.Entities;
using BookHub.LoanService.Domain.Ports;
using BookHub.Shared.DTOs;

public interface ILoanService 
{
    Task<LoanDto> CreateLoanAsync(CreateLoanDto dto, CancellationToken ct);
    Task<LoanDto?> ReturnLoanAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<LoanDto>> GetAllLoansAsync(CancellationToken ct);
    Task<LoanDto?> GetLoanByIdAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<LoanDto>> GetLoansByUserIdAsync(Guid userId, CancellationToken ct);
    Task<IEnumerable<LoanDto>> GetOverdueLoansAsync(CancellationToken cancellationToken = default);
    Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct = default);
}

