namespace BookHub.LoanService.Application.Services;

using BookHub.Shared.DTOs;

public interface ILoanService 
{
    Task<LoanDto> CreateLoanAsync(CreateLoanDto dto);
    Task<IEnumerable<LoanDto>> GetUserLoansAsync(Guid userId);
    Task<LoanDto?> ReturnLoanAsync(Guid id);
    Task<IEnumerable<LoanDto>> GetAllLoansAsync(CancellationToken ct = default);
    Task<LoanDto?> GetLoanByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<LoanDto>> GetLoansByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<IEnumerable<LoanDto>> GetOverdueLoansAsync();
    Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct = default);
}