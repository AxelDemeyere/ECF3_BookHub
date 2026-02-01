using System.Net;
using System.Net.Http.Json;
using BookHub.Shared.DTOs;
using BookHub.LoanService.Application.Services;
using Moq;
using Xunit;

namespace BookHub.LoanService.Tests.Integration;

public class LoansControllerTests : IClassFixture<LoanApiFactory>
{
    private readonly HttpClient _client;
    private readonly Mock<ILoanService> _serviceMock;

    public LoansControllerTests(LoanApiFactory factory)
    {
        _client = factory.CreateClient();
        _serviceMock = factory.LoanServiceMock;
    }

    [Fact]
    public async Task GetAll_ShouldReturnOk_WithList()
    {
        // Arrange
        var loans = new List<LoanDto> { CreateMockDto(Guid.NewGuid()) };
        _serviceMock.Setup(s => s.GetAllLoansAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(loans);

        // Act
        var response = await _client.GetAsync("/api/loans");
        var result = await response.Content.ReadFromJsonAsync<IEnumerable<LoanDto>>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Single(result);
    }

    [Fact]
    public async Task Create_ShouldReturnCreated_WhenValid()
    {
        // Arrange
        var dto = new CreateLoanDto(Guid.NewGuid(), Guid.NewGuid());
        var created = CreateMockDto(Guid.NewGuid());
        
        _serviceMock.Setup(s => s.CreateLoanAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        // Act
        var response = await _client.PostAsJsonAsync("/api/loans", dto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private static LoanDto CreateMockDto(Guid id) => new(
        id, 
        Guid.NewGuid(), 
        Guid.NewGuid(), 
        "Titre Test", 
        "user@test.com",
        DateTime.Now, 
        DateTime.Now.AddDays(14), 
        null, 
        LoanStatus.Active, 
        0);
}