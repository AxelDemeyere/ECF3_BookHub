using BookHub.CatalogService.Application.Services;
using BookHub.CatalogService.Domain.Ports;
using BookHub.CatalogService.Infrastructure.Persistence;
using BookHub.CatalogService.Infrastructure.Persistence.Repositories;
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
        Title = "BookHub Catalog Service API",
        Version = "v1",
        Description = @"API de gestion du catalogue de livres pour la plateforme BookHub.

**Fonctionnalités :**
- Gestion complète du catalogue (CRUD)
- Recherche de livres par titre ou auteur
- Filtrage par catégorie
- Gestion des stocks et disponibilités",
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

builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IBookRepository, BookRepository>();

builder.Services.AddScoped<IBookService, BookService>();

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
    var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();

    try
    {
        
        await db.Database.EnsureCreatedAsync();

        await Task.Delay(TimeSpan.FromSeconds(2));

        var canConnect = await db.Database.CanConnectAsync();
        if (!canConnect)
        {
            throw new Exception("Database connection failed after schema creation");
        }

        await DataSeeder.SeedAsync(db);
    }
    catch (Exception ex)
    {
        throw ex;
    }
}

app.Run();
