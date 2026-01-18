using Clientes.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Configuración de servicios
var cn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ClientesDbContext>(options =>
{
    options.UseSqlServer(cn);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 🔹 Configuración del pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // habilita servir HTML, CSS, JS
app.UseAuthorization();

app.MapControllers();

app.Run();

