using BookHub.LoanService.Application.Services;
using BookHub.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BookHub.LoanService.Api.Controllers;

/// <summary>
/// Gestion des emprunts de livres
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    /// <summary>
    /// Récupère tous les emprunts
    /// </summary>
    /// <returns>Liste de tous les emprunts</returns>
    /// <response code="200">Retourne la liste des emprunts</response>
    [HttpGet]
    [SwaggerOperation(
        Summary = "Récupère tous les emprunts",
        Description = "Retourne la liste complète de tous les emprunts enregistrés dans le système",
        Tags = new[] { "Loans" }
    )]
    [ProducesResponseType(typeof(IEnumerable<LoanDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetAll(CancellationToken cancellationToken)
    {
        var loans = await _loanService.GetAllLoansAsync(cancellationToken);
        return Ok(loans);
    }

    /// <summary>
    /// Récupère un emprunt par son identifiant
    /// </summary>
    /// <param name="id">Identifiant unique de l'emprunt</param>
    /// <returns>Détails de l'emprunt</returns>
    /// <response code="200">Retourne l'emprunt demandé</response>
    /// <response code="404">L'emprunt n'existe pas</response>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(
        Summary = "Récupère un emprunt par ID",
        Description = "Retourne les détails complets d'un emprunt spécifique",
        Tags = new[] { "Loans" }
    )]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoanDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var loan = await _loanService.GetLoanByIdAsync(id, cancellationToken);
        if (loan == null) return NotFound();
        return Ok(loan);
    }

    /// <summary>
    /// Récupère tous les emprunts d'un utilisateur
    /// </summary>
    /// <param name="userId">Identifiant de l'utilisateur</param>
    /// <returns>Liste des emprunts de l'utilisateur</returns>
    /// <response code="200">Retourne la liste des emprunts de l'utilisateur</response>
    [HttpGet("user/{userId:guid}")]
    [SwaggerOperation(
        Summary = "Récupère les emprunts d'un utilisateur",
        Description = "Retourne l'historique complet des emprunts (actifs et passés) pour un utilisateur donné",
        Tags = new[] { "Loans" }
    )]
    [ProducesResponseType(typeof(IEnumerable<LoanDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetByUserId(Guid userId, CancellationToken cancellationToken)
    {
        var loans = await _loanService.GetLoansByUserIdAsync(userId, cancellationToken);
        return Ok(loans);
    }

    /// <summary>
    /// Crée un nouvel emprunt
    /// </summary>
    /// <param name="dto">Données de l'emprunt à créer</param>
    /// <returns>Emprunt créé</returns>
    /// <response code="201">L'emprunt a été créé avec succès</response>
    /// <response code="400">Données invalides ou règles métier non respectées</response>
    /// <remarks>
    /// Exemple de requête :
    /// 
    ///     POST /api/loans
    ///     {
    ///        "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    ///        "bookId": "3fa85f64-5717-4562-b3fc-2c963f66afa7"
    ///     }
    /// 
    /// Règles métier appliquées :
    /// - L'utilisateur ne peut pas avoir plus de 5 emprunts actifs
    /// - Le livre doit être disponible
    /// - L'utilisateur ne peut pas emprunter deux fois le même livre
    /// - Durée de l'emprunt : 21 jours
    /// </remarks>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Crée un nouvel emprunt",
        Description = "Enregistre un nouvel emprunt de livre pour un utilisateur. Vérifie les règles métier (limite de 5 emprunts, disponibilité du livre, pas de doublon)",
        Tags = new[] { "Loans" }
    )]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LoanDto>> Create([FromBody] CreateLoanDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var loan = await _loanService.CreateLoanAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = loan.Id }, loan);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Retourne un livre emprunté
    /// </summary>
    /// <param name="id">Identifiant de l'emprunt</param>
    /// <returns>Emprunt mis à jour avec la date de retour et les éventuelles pénalités</returns>
    /// <response code="200">Le retour a été enregistré avec succès</response>
    /// <response code="404">L'emprunt n'existe pas</response>
    /// <remarks>
    /// Cette opération :
    /// - Enregistre la date de retour
    /// - Calcule les pénalités de retard (0.50 EUR/jour)
    /// - Met à jour le statut de l'emprunt
    /// - Incrémente la disponibilité du livre
    /// </remarks>
    [HttpPut("{id:guid}/return")]
    [SwaggerOperation(
        Summary = "Retourne un livre emprunté",
        Description = "Enregistre le retour d'un livre. Calcule automatiquement les pénalités en cas de retard (0.50 EUR/jour)",
        Tags = new[] { "Loans" }
    )]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoanDto>> Return(Guid id, CancellationToken cancellationToken)
    {
        var loan = await _loanService.ReturnLoanAsync(id, cancellationToken);
        if (loan == null) return NotFound();
        return Ok(loan);
    }

    /// <summary>
    /// Récupère tous les emprunts en retard
    /// </summary>
    /// <returns>Liste des emprunts dont la date de retour est dépassée</returns>
    /// <response code="200">Retourne la liste des emprunts en retard</response>
    /// <remarks>
    /// Un emprunt est considéré en retard si :
    /// - Son statut est "Active"
    /// - La date actuelle dépasse la date de retour prévue (21 jours après l'emprunt)
    /// </remarks>
    [HttpGet("overdue")]
    [SwaggerOperation(
        Summary = "Récupère les emprunts en retard",
        Description = "Retourne la liste de tous les emprunts actifs dont la date de retour est dépassée",
        Tags = new[] { "Loans" }
    )]
    [ProducesResponseType(typeof(IEnumerable<LoanDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetOverdue(CancellationToken cancellationToken)
    {
        var overdueLoans = await _loanService.GetOverdueLoansAsync(cancellationToken);
        return Ok(overdueLoans);
    }
    
    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats(CancellationToken ct)
    {
        var stats = await _loanService.GetDashboardStatsAsync(ct);
        return Ok(stats);
    }
}
