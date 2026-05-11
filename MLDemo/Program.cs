using Microsoft.EntityFrameworkCore;
using MLDemo.Components;
using MLDemo.ML;
using MLDemo.ML.Data;
using MLDemo.ML.Services;

var builder = WebApplication.CreateBuilder(args);

// EF Core
builder.Services.AddDbContextFactory<MLDemoDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ML Services
builder.Services.AddSingleton<MatchTrainingService>();
builder.Services.AddSingleton<MatchPredictionService>();

// Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<IDbContextFactory<MLDemoDbContext>>();
    using var context = await db.CreateDbContextAsync();
    await DbSeeder.SeedAsync(context);
}

app.Run();