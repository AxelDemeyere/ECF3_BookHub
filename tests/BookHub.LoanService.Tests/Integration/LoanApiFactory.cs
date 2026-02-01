using BookHub.LoanService.Application.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace BookHub.LoanService.Tests.Integration;

public class LoanApiFactory : WebApplicationFactory<Program>
{
    public Mock<ILoanService> LoanServiceMock { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ILoanService));
            if (descriptor != null) services.Remove(descriptor);
            
            services.AddSingleton(LoanServiceMock.Object);
        });
    }
}