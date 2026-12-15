using System.Text.Json.Serialization;
using DnDApp.Api.Data;
using DnDApp.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Adatbázis: a connection string az appsettings.Development.json-ból jön
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// Saját szolgáltatások (kérésenként egy példány)
builder.Services.AddScoped<CharacterStatsService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<ActionsService>();
builder.Services.AddScoped<ItemGeneratorService>();

// Az enumok szövegként menjenek a JSON-ban ("Body"), ne számként (7)
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Fejlesztéskor induláskor: migrációk lefuttatása + tesztadatok, ha üres az adatbázis
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DevSeeder.SeedAsync(db);
}

app.UseHttpsRedirection();

// wwwroot/index.html kiszolgálása (ideiglenes, nagyon egyszerű felület)
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
