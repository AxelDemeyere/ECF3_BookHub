using BookHub.LoanService.Domain.Entities;
using BookHub.LoanService.Domain.Ports;
using BookHub.Shared.DTOs;

namespace BookHub.LoanService.Application.Services;

public class LoanService : ILoanService
{
    private readonly ILoanRepository _repository;
    private readonly ICatalogServiceClient _catalogClient;
    private readonly IUserServiceClient _userClient;

    public LoanService(
        ILoanRepository repository,
        ICatalogServiceClient catalogClient,
        IUserServiceClient userClient)
    {
        _repository = repository;
        _catalogClient = catalogClient;
        _userClient = userClient;
    }

    public async Task<LoanDto> CreateLoanAsync(CreateLoanDto dto, CancellationToken cancellationToken = default)
    {
        var book = await _catalogClient.GetBookAsync(dto.BookId, cancellationToken);
        if (book == null || book.AvailableCopies <= 0)
            throw new InvalidOperationException("Le livre n'est pas disponible pour l'emprunt.");

        var user = await _userClient.GetUserAsync(dto.UserId, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException("L'utilisateur spécifié est introuvable. Vérifiez que vous êtes enregistré et connecté.");
        }
        
        if (await _repository.GetActiveLoansCountByUserAsync(dto.UserId) >= Loan.MaxActiveLoansPerUser)
            throw new InvalidOperationException("Vous avez atteint le nombre maximum d'emprunts actifs.");
        
        if (await _repository.GetActiveByBookIdAndUserIdAsync(dto.BookId, dto.UserId, cancellationToken) != null)
            throw new InvalidOperationException("Vous avez déjà un emprunt actif pour ce livre.");

        var loan = Loan.Create(
            dto.UserId,
            dto.BookId,
            book.Title,
            user.Email
        );

        await _repository.AddAsync(loan, cancellationToken);

        await _catalogClient.DecrementAvailabilityAsync(dto.BookId, cancellationToken);
        
        return MapToDto(loan);
    }

    public async Task<LoanDto?> ReturnLoanAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var loan = await _repository.GetByIdAsync(id, cancellationToken);
        if (loan == null) return null;

        loan.Return();

        await _repository.UpdateAsync(loan, cancellationToken);

        await _catalogClient.IncrementAvailabilityAsync(loan.BookId, cancellationToken);

        return MapToDto(loan);
    }

    public async Task<IEnumerable<LoanDto>> GetAllLoansAsync(CancellationToken cancellationToken = default)
        => (await _repository.GetAllAsync(cancellationToken)).Select(MapToDto);

    public async Task<LoanDto?> GetLoanByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var loan = await _repository.GetByIdAsync(id, cancellationToken);
        return loan != null ? MapToDto(loan) : null;
    }

    public async Task<IEnumerable<LoanDto>> GetLoansByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => (await _repository.GetByUserIdAsync(userId, cancellationToken)).Select(MapToDto);

    public async Task<IEnumerable<LoanDto>> GetOverdueLoansAsync(CancellationToken cancellationToken = default)
    {
        var loans = await _repository.GetAllAsync(cancellationToken);
    
        return loans
            .Where(l => l.IsOverdue) 
            .Select(MapToDto);
    }

    private static LoanDto MapToDto(Loan loan) => new(
        loan.Id,
        loan.UserId,
        loan.BookId,
        loan.BookTitle,
        loan.UserEmail,
        loan.LoanDate,
        loan.DueDate,
        loan.ReturnDate,
        loan.Status,
        loan.PenaltyAmount
    );
    
    public async Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct = default)
    {
        var allLoans = await _repository.GetAllAsync(ct);
        var overdueLoans = await _repository.GetOverdueLoansAsync(ct);

        int totalBooks = 0;
        int totalUsers = 0;

        try 
        {
            totalBooks = await _catalogClient.GetBooksCountAsync(ct); 
            totalUsers = await _userClient.GetUsersCountAsync(ct); 
        }
        catch (Exception)
        {
        }

        return new DashboardStatsDto(
            TotalBooks: totalBooks,
            ActiveCount: allLoans.Count(l => l.Status == LoanStatus.Active),
            OverdueCount: overdueLoans.Count(),
            TotalUsers: totalUsers
        );
    }
}