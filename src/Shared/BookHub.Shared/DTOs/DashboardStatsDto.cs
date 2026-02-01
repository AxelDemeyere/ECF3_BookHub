namespace BookHub.Shared.DTOs;

public record DashboardStatsDto(
    int TotalBooks,
    int ActiveCount,
    int OverdueCount,
    int TotalUsers);