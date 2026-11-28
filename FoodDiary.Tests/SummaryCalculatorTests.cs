using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using FoodDiary.Data;
using FoodDiary.Models;
using FoodDiary.Services;

namespace FoodDiary.Tests;

public class SummaryCalculatorTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly FoodDiaryContext _db;

    public SummaryCalculatorTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<FoodDiaryContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new FoodDiaryContext(options);
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private static MealEntry CreateMeal(
        string dishName,
        MealCategory category,
        FoodPlace place,
        int calories,
        DateOnly eatenOn,
        MealType mealType = MealType.Lunch,
        int? targetCalories = null,
        bool isBalanced = false)
    {
        return new MealEntry
        {
            DishName = dishName,
            DishNameSearch = dishName.Trim().ToLowerInvariant(),
            MealType = mealType,
            MealCategory = category,
            FoodPlace = place,
            Calories = calories,
            TargetCalories = targetCalories,
            EatenOn = eatenOn,
            IsBalanced = isBalanced
        };
    }

    [Fact]
    public async Task ByCategoryForEmptySetReturnsEmptyResult()
    {
        var result = await SummaryCalculator.ByCategoryAsync(_db.MealEntries);

        Assert.Empty(result);
    }

    [Fact]
    public async Task SingleMealEntryReturnsSingleRowWithCountOne()
    {
        var category = new MealCategory { Name = "Основна страва" };
        var place = new FoodPlace { Name = "В дома" };
        _db.MealCategories.Add(category);
        _db.FoodPlaces.Add(place);

        _db.MealEntries.Add(CreateMeal("Борщ", category, place, 500, new DateOnly(2026, 11, 28)));
        await _db.SaveChangesAsync();

        var result = await SummaryCalculator.ByCategoryAsync(_db.MealEntries);

        var row = Assert.Single(result);
        Assert.Equal(1, row.Count);
        Assert.Equal(500, row.TotalCalories);
    }

    [Fact]
    public async Task SameCategoryEntriesMergeIntoSingleRowAndSumCalories()
    {
        var category = new MealCategory { Name = "Основна страва" };
        var place = new FoodPlace { Name = "В дома" };
        _db.MealCategories.Add(category);
        _db.FoodPlaces.Add(place);

        _db.MealEntries.AddRange(
            CreateMeal("Борщ", category, place, 500, new DateOnly(2026, 11, 28), MealType.Dinner),
            CreateMeal("Вівсянка", category, place, 300, new DateOnly(2026, 11, 28), MealType.Breakfast)
        );
        await _db.SaveChangesAsync();

        var result = await SummaryCalculator.ByCategoryAsync(_db.MealEntries);

        var row = Assert.Single(result);
        Assert.Equal(2, row.Count);
        Assert.Equal(800, row.TotalCalories);
    }

    [Fact]
    public async Task DifferentCategoriesProduceSeparateRows()
    {
        var mainCategory = new MealCategory { Name = "Основна страва" };
        var dessertCategory = new MealCategory { Name = "Десерт" };
        var place = new FoodPlace { Name = "В кафе" };
        _db.MealCategories.AddRange(mainCategory, dessertCategory);
        _db.FoodPlaces.Add(place);

        _db.MealEntries.AddRange(
            CreateMeal("Салат", mainCategory, place, 300, new DateOnly(2026, 11, 12)),
            CreateMeal("Маффін", dessertCategory, place, 367, new DateOnly(2026, 10, 27), MealType.Snack)
        );
        await _db.SaveChangesAsync();

        var result = await SummaryCalculator.ByCategoryAsync(_db.MealEntries);

        Assert.Equal(2, result.Count);
        Assert.Equal(667, result.Sum(x => x.TotalCalories));
    }

    [Fact]
    public async Task DifferentPeriodsProduceSeparateRows()
    {
        var category = new MealCategory { Name = "Десерт" };
        var place = new FoodPlace { Name = "В дорозі" };
        _db.MealCategories.Add(category);
        _db.FoodPlaces.Add(place);

        _db.MealEntries.AddRange(
            CreateMeal("Печиво", category, place, 200, new DateOnly(2026, 10, 15)),
            CreateMeal("Тістечко", category, place, 350, new DateOnly(2026, 11, 15))
        );
        await _db.SaveChangesAsync();

        var result = await SummaryCalculator.ByMonthAsync(_db.MealEntries);

        Assert.Equal(2, result.Count);
        Assert.Equal("10.2026", result[0].Name);
        Assert.Equal(200, result[0].TotalCalories);
        Assert.Equal("11.2026", result[1].Name);
        Assert.Equal(350, result[1].TotalCalories);
    }
}