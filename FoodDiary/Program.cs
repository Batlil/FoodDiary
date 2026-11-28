using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Scalar.AspNetCore;
using FoodDiary.Data;
using FoodDiary.Components;
using FoodDiary.Api;
using FoodDiary.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<FoodDiaryContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddQuickGridEntityFrameworkAdapter();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddOpenApi();

var app = builder.Build();

var factory = app.Services.GetRequiredService<IDbContextFactory<FoodDiaryContext>>();
await using (var db = await factory.CreateDbContextAsync())
{
    await db.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseMigrationsEndPoint();
}
else
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseStatusCodePagesWithReExecute("/not-found");
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

var api = app.MapGroup("/api");

api.MapGet("/mealentries", async Task<Ok<List<MealEntryDto>>> (IDbContextFactory<FoodDiaryContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var data = await db.MealEntries
        .Include(x => x.MealCategory)
        .Include(x => x.FoodPlace)
        .Select(x => new MealEntryDto(
            x.Id,
            x.DishName,
            x.MealType,
            x.MealCategory != null ? x.MealCategory.Name : string.Empty,
            x.FoodPlace != null ? x.FoodPlace.Name : string.Empty,
            x.Calories,
            x.TargetCalories,
            x.EatenOn,
            x.IsBalanced))
        .ToListAsync();

    return TypedResults.Ok(data);
});

api.MapGet("/mealentries/{id:int}", async Task<Results<Ok<MealEntryDto>, NotFound>> (
    int id, IDbContextFactory<FoodDiaryContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var item = await db.MealEntries
        .Where(x => x.Id == id)
        .Select(x => new MealEntryDto(
            x.Id,
            x.DishName,
            x.MealType,
            x.MealCategory != null ? x.MealCategory.Name : string.Empty,
            x.FoodPlace != null ? x.FoodPlace.Name : string.Empty,
            x.Calories,
            x.TargetCalories,
            x.EatenOn,
            x.IsBalanced))
        .FirstOrDefaultAsync();

    return item is null
        ? TypedResults.NotFound()
        : TypedResults.Ok(item);
});

api.MapGet("/summary", async Task<Ok<List<SummaryRow>>> (IDbContextFactory<FoodDiaryContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    return TypedResults.Ok(await SummaryCalculator.ByCategoryAsync(db.MealEntries));
});

app.Run();