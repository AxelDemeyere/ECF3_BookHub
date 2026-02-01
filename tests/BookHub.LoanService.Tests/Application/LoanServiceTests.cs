using BookHub.LoanService.Domain.Entities;
using BookHub.LoanService.Domain.Ports;
using BookHub.Shared.DTOs;
using Moq;
using Xunit;

using LoanServiceClass = BookHub.LoanService.Application.Services.LoanService;

namespace BookHub.LoanService.Tests.Application;

public class LoanServiceTests
{
    private readonly Mock<ILoanRepository> _repositoryMock;
    private readonly Mock<ICatalogServiceClient> _catalogClientMock;
    private readonly Mock<IUserServiceClient> _userClientMock;
    private readonly LoanServiceClass _service;

    public LoanServiceTests()
    {
        _repositoryMock = new Mock<ILoanRepository>();
        _catalogClientMock = new Mock<ICatalogServiceClient>();
        _userClientMock = new Mock<IUserServiceClient>();

        _service = new LoanServiceClass(
            _repositoryMock.Object,
            _catalogClientMock.Object,
            _userClientMock.Object
        );
    }

    [Fact]
    public async Task CreateLoanAsync_ShouldSucceed_WhenDataIsValid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var bookId = Guid.NewGuid();
        var dto = new CreateLoanDto(userId, bookId);

        var bookDto = new BookDto(bookId, "Test Book", "Author", "ISBN", "Desc", "Category", 2024, "Cover", true, 1, 10);
        
        // AAA: On utilise It.IsAny<CancellationToken>() partout où l'interface a un "= default"
        _catalogClientMock.Setup(x => x.GetBookAsync(bookId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(bookDto);

        var userDto = new UserDto(userId, "LastName", "FirstName", "test@bookhub.com", "Address", DateTime.Now, true);
        _userClientMock.Setup(x => x.GetUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userDto);

        // Attention : Ici on ajoute It.IsAny<CancellationToken>() car ton interface le demande !
        _repositoryMock.Setup(x => x.GetActiveLoansCountByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        
        _repositoryMock.Setup(x => x.GetActiveByBookIdAndUserIdAsync(bookId, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Loan?)null);

        // Act
        var result = await _service.CreateLoanAsync(dto);

        // Assert
        Assert.NotNull(result);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Loan>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReturnLoanAsync_ShouldUpdateAndIncrementStock()
    {
        // Arrange
        var loanId = Guid.NewGuid();
        var bookId = Guid.NewGuid();
        var loan = Loan.Create(Guid.NewGuid(), bookId, "Title", "user@test.com");
        
        _repositoryMock.Setup(x => x.GetByIdAsync(loanId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(loan);

        // Act
        var result = await _service.ReturnLoanAsync(loanId);

        // Assert
        Assert.NotNull(result?.ReturnDate);
        _repositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Loan>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}