using Korp.Faturamento.API.Data;
using Korp.Faturamento.API.Repositories;
using Korp.Faturamento.API.Service;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.Extensions.Http;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient<NotaFiscalService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:Estoque"]!);
})
.AddPolicyHandler(ObterPoliticaRetry())
.AddPolicyHandler(ObterPoliticaCircuitBreaker());

builder.Services.AddScoped<NotaFiscalRepository>();

var app = builder.Build();

app.UseCors("PermitirAngular");
//app.UseHttpsRedirection();
app.UseMiddleware<ExceptionMiddleware>();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        if (context.Database.GetPendingMigrations().Any())
        {
            context.Database.Migrate();
            Console.WriteLine("Migrations aplicadas com sucesso!");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro ao aplicar migrations: {ex.Message}");
    }
}

app.Run();

static IAsyncPolicy<HttpResponseMessage> ObterPoliticaRetry()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: tentativa => TimeSpan.FromSeconds(tentativa),
            onRetry: (resultado, tempo, tentativa, contexto) =>
            {
                Console.WriteLine($"Tentativa {tentativa} falhou. Aguardando {tempo} antes de tentar novamente.");
            }
        );
}

static IAsyncPolicy<HttpResponseMessage> ObterPoliticaCircuitBreaker()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(
            handledEventsAllowedBeforeBreaking: 5,
            durationOfBreak: TimeSpan.FromSeconds(30),
            onBreak: (resultado, tempo) =>
            {
                Console.WriteLine($"Circuito ABERTO! Serviço de Estoque indisponível. Aguardando {tempo}.");
            },
            onReset: () =>
            {
                Console.WriteLine("Circuito FECHADO! Serviço de Estoque disponível novamente.");
            }
        );
}