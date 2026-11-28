using Microsoft.EntityFrameworkCore;
using FoodDiary.Models;

namespace FoodDiary.Data;

public class FoodDiaryContext : DbContext
{
    public FoodDiaryContext(DbContextOptions<FoodDiaryContext> options)
        : base(options)
    {
    }

    public DbSet<MealEntry> MealEntries => Set<MealEntry>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<MealEntry>()
            .HasIndex(x => new { x.DishName, x.MealType, x.EatenOn })
            .IsUnique();
    }
}
