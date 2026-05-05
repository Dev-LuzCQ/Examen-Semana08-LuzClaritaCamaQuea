using Examen_Semena08_LuzCamaQuea.Models;
using Examen_Semena08_LuzCamaQuea.Repositories;
using Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;
using Examen_Semena08_LuzCamaQuea.Services;
using Examen_Semena08_LuzCamaQuea.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =====================
// SERVICIOS
// =====================
builder.Services.AddControllers();

builder.Services.AddDbContext<ExamenDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =====================
// PIPELINE
// =====================
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();