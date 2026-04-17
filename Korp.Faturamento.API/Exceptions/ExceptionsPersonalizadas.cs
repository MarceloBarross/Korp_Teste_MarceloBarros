
namespace Korp.Faturamento.API.Exceptions;


public abstract class BaseBusinessException : Exception
{
    public int StatusCode { get; protected set;}

    protected BaseBusinessException(string mensagem, int statusCode) : base(mensagem)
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
public class NotaAbertaException : BaseBusinessException
{
    public NotaAbertaException(string mensagem, int statusCode = 400) : base(mensagem, statusCode)
    {
        StatusCode = statusCode;
    }
}
public class ErroSaldoProdutoException : BaseBusinessException
{
    public ErroSaldoProdutoException(string mensagem, int statusCode = 400) : base(mensagem, statusCode)
    {
        StatusCode = statusCode;
    }
}

public class ServicoIndisponivelException : BaseBusinessException
{

    public ServicoIndisponivelException(string mensagem, int statusCode = 400) : base(mensagem, statusCode)
    {
        StatusCode = statusCode;
    }
}

