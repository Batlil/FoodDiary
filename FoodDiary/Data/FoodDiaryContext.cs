using FoodDiary.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDiary.Data;

public class FoodDiaryContext(DbContextOptions<FoodDiaryContext> options) : DbContext(options)
{
    public DbSet<MealEntry> MealEntries => Set<MealEntry>();
    public DbSet<MealCategory> MealCategories => Set<MealCategory>();
    public DbSet<FoodPlace> FoodPlaces => Set<FoodPlace>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MealEntry>(b =>
        {
            b.HasIndex(e => new { e.DishName, e.MealType, e.EatenOn }).IsUnique();
        });

        modelBuilder.Entity<MealEntry>()
            .HasOne(x => x.MealCategory)
            .WithMany()
            .HasForeignKey(x => x.MealCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MealEntry>()
            .HasOne(x => x.FoodPlace)
            .WithMany()
            .HasForeignKey(x => x.FoodPlaceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}