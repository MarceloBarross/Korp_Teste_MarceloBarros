using Korp.Estoque.API.Data;
using Korp.Estoque.API.Repositories;
using Korp.Estoque.API.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ProdutosRepository>();
builder.Services.AddScoped<ProdutosService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();