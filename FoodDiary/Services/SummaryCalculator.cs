using Microsoft.EntityFrameworkCore;
using FoodDiary.Models;

namespace FoodDiary.Services;

public record SummaryRow(string Name, int Count, int TotalCalories);

public static class SummaryCalculator
{
    public static async Task<List<SummaryRow>> ByCategoryAsync(IQueryable<MealEntry> query) =>
        await query
            .GroupBy(x => x.MealCategory!.Name)
            .OrderByDescending(g => g.Sum(x => x.Calories))
            .Select(g => new SummaryRow(
                g.Key,
                g.Count(),
                g.Sum(x => x.Calories)))
            .ToListAsync();

    public static async Task<List<SummaryRow>> ByMonthAsync(IQueryable<MealEntry> query)
    {
        var raw = await query
            .GroupBy(x => new { x.EatenOn.Year, x.EatenOn.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                TotalCalories = g.Sum(x => x.Calories)
            })
            .ToListAsync();

        return raw
            .OrderBy(r => r.Year)
            .ThenBy(r => r.Month)
            .Select(r => new SummaryRow(
                $"{r.Month:D2}.{r.Year}",
                r.Count,
                r.TotalCalories))
            .ToList();
    }

    public static async Task<SummaryRow> TotalAsync(IQueryable<MealEntry> query) =>
        new(
            "Усього",
            await query.CountAsync(),
            await query.SumAsync(x => x.Calories));
}
