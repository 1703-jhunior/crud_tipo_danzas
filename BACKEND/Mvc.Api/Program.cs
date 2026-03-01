using DbModel.demoDb;
using Microsoft.EntityFrameworkCore;
using Mvc.Bussnies.DanzaB;
using Mvc.Bussnies.DanzaTipoB;
using Mvc.Repository.DanzaRepo.Contratos;
using Mvc.Repository.DanzaRepo.Implementacion;
using Mvc.Repository.DanzaTipoRepo.Contratos;
using Mvc.Repository.DanzaTipoRepo.Implementacion;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<_demoContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("demoDb");
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

builder.Services.AddScoped<IDanzaRepository, DanzaRepository>();
builder.Services.AddScoped<IDanzaBussnies, DanzaBussnies>();

builder.Services.AddScoped<IDanzaTipoRepository, DanzaTipoRepository>();
builder.Services.AddScoped<IDanzaTipoBussnies, DanzaTipoBussnies>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();