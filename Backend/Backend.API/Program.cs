using Backend.Application;
using Backend.Infraestructure;
using Backend.Infraestructure.Persistence;
using Backend.Infraestructure.Seeder;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();

builder.Services.AddInfraestructureService(builder.Configuration);
builder.Services.AddApplicationServices();

builder.Services.AddCors(o => o.AddPolicy("CORS", builder =>
    builder.AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader()
));

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

app.UseAuthentication();

app.UseCors("CORS");

using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider;
    var loggerFactory = service.GetRequiredService<ILoggerFactory>();
    try
    {
        var context = service.GetRequiredService<UniversityDbContext>();
        await context.Database.MigrateAsync();
        await DatabaseSeeder.SeedAsync(service);
    }
    catch (Exception ex)
    {
        var logger = loggerFactory.CreateLogger(nameof(Program));
        logger.LogError(ex, "Migration error");
    }
}

app.UseAuthorization();

app.MapControllers();

app.Run();
