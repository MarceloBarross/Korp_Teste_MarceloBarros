using Korp.Estoque.API.Exceptions;

public class ExceptionMiddleware
{
	private readonly RequestDelegate _next;

	public ExceptionMiddleware(RequestDelegate next)
	{
		_next = next; 
	}

	public async Task InvokeAsync(HttpContext context)
	{
		try
		{
			await _next(context); 
		}
		catch (SaldoInsufucienteException ex)
		{
			context.Response.StatusCode = ex.StatusCode;
			await context.Response.WriteAsJsonAsync(new
			{
				mensagem = ex.Message
			});
		}
		catch (NotFoundException ex)
		{
			context.Response.StatusCode = ex.StatusCode;
			await context.Response.WriteAsJsonAsync(new
			{
				mensagem = ex.Message
			});
		}
		catch (Exception ex)
		{
			context.Response.StatusCode = 500;
			await context.Response.WriteAsJsonAsync(new
			{
				mensagem = "Erro interno crítico!"
			});
		}
	}
}