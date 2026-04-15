using Korp.Faturamento.API.Data;
using Korp.Faturamento.API.Repositories;
using Korp.Faturamento.API.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient<NotaFiscalService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:Estoque"]!);
});

builder.Services.AddScoped<NotaFiscalRepository>();
builder.Services.AddScoped<NotaFiscalService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();