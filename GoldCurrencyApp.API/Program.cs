using GoldCurrencyApp.API.Services;
using GoldCurrencyApp.API.Services.Background;
using GoldCurrencyApp.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddMemoryCache();
builder.Services.AddScoped<IMarketService, MarketService>();

builder.Services.AddHostedService<PriceHistoryBackgroundService>();

builder.Services.AddHttpClient("MarketClient");

var connectionString =
    builder.Configuration.GetConnectionString("NpSqlServer");

var connectionBuilder =
    new Npgsql.NpgsqlConnectionStringBuilder(connectionString);

Console.WriteLine("DATABASE DIAGNOSTIC");
Console.WriteLine($"Host: {connectionBuilder.Host}");
Console.WriteLine($"Port: {connectionBuilder.Port}");
Console.WriteLine($"Database: {connectionBuilder.Database}");
Console.WriteLine($"Username: {connectionBuilder.Username}");

builder.Services.AddDbContext<GoldCurrencyApp.API.Data.ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("NpSqlServer"));
});


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI();
    app.UseSwagger();
}

app.UseCors("FrontendPolicy");

// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
