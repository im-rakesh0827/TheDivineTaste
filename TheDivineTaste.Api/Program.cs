using TheDivineTaste.Core.Interfaces;
using TheDivineTaste.Infrastructure.Services;
using System.Data;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Enable CORS (VERY IMPORTANT for HTML/JS frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// Dependency Injection (Best Practice)
builder.Services.AddScoped<IAboutService, AboutService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IEventService, EventService>();


// builder.Services.AddTransient<IDbConnection>(sp =>
//     new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));


// ✅ DEBUG LINE (ADD THIS)
var conn = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine($"Connection String: {conn}");

// Existing DB registration
builder.Services.AddTransient<IDbConnection>(sp =>
    new SqlConnection(conn));


builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNameCaseInsensitive = false);

var app = builder.Build();

var port = Environment.GetEnvironmentVariable("PORT") ?? "5089";
app.Urls.Add($"http://0.0.0.0:{port}");

// Development tools
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Use CORS
app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
