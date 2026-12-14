using System.Text.Json.Serialization;
using ChessTournament.Api.Data;
using ChessTournament.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddSingleton<PairingService>();
builder.Services.AddScoped<StandingsService>();
builder.Services.AddScoped<TournamentService>();
builder.Services.AddScoped<PlayerService>();
builder.Services.AddScoped<RoundService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<AppExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await SampleData.SeedAsync(db, scope.ServiceProvider.GetRequiredService<PairingService>());
}

app.Run();
