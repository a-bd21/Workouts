using Microsoft.EntityFrameworkCore;
using Workouts.Data;
using Workouts.Components;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Workouts.Api;
using Workouts.Data;
using Workouts.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<WorkoutsContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddQuickGridEntityFrameworkAdapter();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddOpenApi();
var app = builder.Build();

var factory = app.Services.GetRequiredService<IDbContextFactory<WorkoutsContext>>();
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
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

var api = app.MapGroup("/api");

api.MapGet("/workouts", async Task<Ok<List<WorkoutDto>>> (IDbContextFactory<WorkoutsContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var data = await db.Workouts
        .OrderByDescending(x => x.PerformedOn)
        .Select(x => new WorkoutDto(
            x.Id,
            x.Title,
            x.Sport!.Name,
            x.Exercise!.Name,
            x.PerformedOn,
            x.DurationMinutes,
            x.DistanceKm))
        .ToListAsync();

    return TypedResults.Ok(data);
});

api.MapGet("/workouts/{id:int}", async Task<Results<Ok<WorkoutDto>, NotFound>> (
    int id, IDbContextFactory<WorkoutsContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var workout = await db.Workouts
        .Where(x => x.Id == id)
        .Select(x => new WorkoutDto(
            x.Id,
            x.Title,
            x.Sport!.Name,
            x.Exercise!.Name,
            x.PerformedOn,
            x.DurationMinutes,
            x.DistanceKm))
        .FirstOrDefaultAsync();

    return workout is null
        ? TypedResults.NotFound()
        : TypedResults.Ok(workout);
});

api.MapGet("/summary", async Task<Ok<List<SummaryRow>>> (IDbContextFactory<WorkoutsContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    return TypedResults.Ok(await SummaryCalculator.BySportAsync(db.Workouts));
});
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
