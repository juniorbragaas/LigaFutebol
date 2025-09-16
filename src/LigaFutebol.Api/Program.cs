using LigaFutebol.Core.Services;
using LigaFutebol.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Minha API LigaFutebol",
        Version = "v1",
        Description = "API para gerenciar a liga de futebol"
    });
});

builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddDbContext<LigaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=localhost;Database=LigaDb;User Id=sa;Password=Your_password123;"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Minha API LigaFutebol v1");
        c.RoutePrefix = string.Empty; // Swagger na raiz (http://localhost:5000/)
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
