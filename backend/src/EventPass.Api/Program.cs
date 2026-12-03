using EventPass.Api.Data;
using EventPass.Api.Endpoints;
using EventPass.Api.Repositories;
using EventPass.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not set.");

builder.Services.AddDbContext<EventPassDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0))));

builder.Services.AddSingleton<IQrCodeService, QrCodeService>();
builder.Services.AddScoped<IEventRepository, EfEventRepository>();
builder.Services.AddScoped<IBookingRepository, EfBookingRepository>();
builder.Services.AddScoped<EventCatalogFacade>();
builder.Services.AddScoped<EventEngagementFacade>();
builder.Services.AddScoped<BookingFacade>();
builder.Services.AddScoped<IUserRepository, EfUserRepository>();
builder.Services.AddScoped<AuthFacade>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EventPassDbContext>();
}

app.MapEventEndpoints();
app.MapAuthEndpoints();
app.MapBookingEndpoints();

await app.RunAsync();

public partial class Program { }