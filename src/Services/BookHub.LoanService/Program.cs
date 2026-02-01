using BookHub.LoanService.Application.Services;
using BookHub.LoanService.Domain.Ports;
using BookHub.LoanService.Infrastructure.HttpClients;
using BookHub.LoanService.Infrastructure.Persistence;
using BookHub.LoanService.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BookHub Loan Service API",
        Version = "v1",
        Description = @"API de gestion des emprunts de livres pour la plateforme BookHub.

**Règles métier :**
- Un utilisateur peut emprunter jusqu'à 5 livres simultanément
- Durée maximale d'un emprunt : 21 jours
- Pénalité de retard : 0.50 EUR/jour
- Un utilisateur ne peut pas emprunter deux fois le même livre tant qu'il n'a pas rendu le premier exemplaire",
        Contact = new OpenApiContact
        {
            Name = "BookHub Support",
            Email = "support@bookhub.com"
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }

    c.EnableAnnotations();
});

builder.Services.AddDbContext<LoanDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpContextAccessor(); 

builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<ILoanService, LoanService>();

builder.Services.AddHttpClient<ICatalogServiceClient, CatalogServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:CatalogService"] ?? "http://localhost:5001");
});

builder.Services.AddHttpClient<IUserServiceClient, UserServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:UserService"] ?? "http://localhost:5002");
});

builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins(
                  "http://localhost:8080",
                  "https://localhost:8080",
                  "http://localhost:5000",
                  "http://localhost:5001",
                  "http://localhost:5002",
                  "http://localhost:5003"
              )
              .AllowCredentials()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LoanDbContext>();

    try
    {
        await db.Database.EnsureCreatedAsync();

        await Task.Delay(TimeSpan.FromSeconds(2));

        var canConnect = await db.Database.CanConnectAsync();
        if (!canConnect)
        {
            throw new Exception("Database connection failed after schema creation");
        }

    }
    catch (Exception ex)
    {
        throw ex;
    }
}

app.Run();

public partial class Program { }
