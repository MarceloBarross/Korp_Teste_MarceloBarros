
namespace Korp.Estoque.API.Exceptions;

public abstract class BaseBusinessException : Exception
{
    public int StatusCode { get; protected set;}

    protected BaseBusinessException(string mensagem, int statusCode) : base(mensagem)
    {
        StatusCode = statusCode;
    }
}

public class SaldoInsufucienteException : BaseBusinessException
{

    public SaldoInsufucienteException(string mensagem, int statusCode = 400) : base(mensagem, statusCode)
    {
        StatusCode = statusCode;
    }
}

public class NotFoundException : BaseBusinessException
{

    public NotFoundException(string mensagem, int statusCode = 404) : base(mensagem, statusCode)
    {
        StatusCode = statusCode;
    }
}