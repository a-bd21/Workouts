using Microsoft.EntityFrameworkCore;
using Workouts.Models;

namespace Workouts.Services;

public record SummaryRow(string Name, int Count, int Total);

public static class SummaryCalculator
{
    // Показник 1: групування за довідником (видами спорту)
    public static async Task<List<SummaryRow>> BySportAsync(IQueryable<Workout> query) =>
        await query
            .GroupBy(x => x.Sport!.Name)
            .OrderByDescending(g => g.Sum(x => x.DurationMinutes))
            .Select(g => new SummaryRow(
                g.Key,
                g.Count(),
                g.Sum(x => x.DurationMinutes)))
            .ToListAsync();

    // Показник 2: групування за періодом (місяць і рік)
    public static async Task<List<SummaryRow>> ByMonthAsync(IQueryable<Workout> query)
    {
        var raw = await query
            .GroupBy(x => new { x.PerformedOn.Year, x.PerformedOn.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                Total = g.Sum(x => x.DurationMinutes)
            })
            .ToListAsync();

        return raw
            .OrderBy(r => r.Year)
            .ThenBy(r => r.Month)
            .Select(r => new SummaryRow(
                $"{r.Month:D2}.{r.Year}",
                r.Count,
                r.Total))
            .ToList();
    }

    // Показник 3: загальний підсумок без групування
    public static async Task<SummaryRow> TotalAsync(IQueryable<Workout> query) =>
        new SummaryRow(
            "Усього",
            await query.CountAsync(),
            await query.SumAsync(x => x.DurationMinutes));
}