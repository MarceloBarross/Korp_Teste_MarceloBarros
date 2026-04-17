using Korp.Faturamento.API.DTOs;
using Korp.Faturamento.API.Mappers;
using Korp.Faturamento.API.Models;
using Korp.Faturamento.API.Repositories;
using Korp.Faturamento.API.Exceptions;

namespace Korp.Faturamento.API.Service;

public class NotaFiscalService
{
    private readonly NotaFiscalRepository _repository;
    private readonly HttpClient _httpClient;

    public NotaFiscalService(NotaFiscalRepository repository, HttpClient httpClient)
    {
        _repository = repository;
        _httpClient = httpClient;
    }

    public async Task<List<NotaFiscalResponseDTO>> ListarTodos()
    {
        List<NotaFiscal> notas = await _repository.ListarTodos();
        return NotaFiscalMapper.ToResponseList(notas);
    }

    public async Task<NotaFiscalResponseDTO?> BuscarPorNumero(int numero)
    {
        NotaFiscal? nota = await _repository.BuscarPorNumero(numero);
        if (nota == null) throw new NotFoundException("Nota fiscal não encontrada.");
        return NotaFiscalMapper.ToResponse(nota);
    }

    public async Task<NotaFiscalResponseDTO> Criar(NotaFiscalRequestDTO dto)
    {
        foreach (ItemNotaFiscalRequestDTO item in dto.Itens)
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"api/produtos/{item.CodigoProduto}");

            if (!response.IsSuccessStatusCode)
                throw new NotFoundException($"Produto com código {item.CodigoProduto} não encontrado no Estoque.");
        }

        NotaFiscal nota = NotaFiscalMapper.ToEntity(dto);
        NotaFiscal criada = await _repository.Criar(nota);
        return NotaFiscalMapper.ToResponse(criada);
    }

    public async Task<NotaFiscalResponseDTO> Imprimir(int numero)
    {
        NotaFiscal? nota = await _repository.BuscarPorNumero(numero);

        if (nota == null)
            throw new NotFoundException("Nota fiscal não encontrada.");

        if (nota.Status != "Aberta")
            throw new NotaAbertaException("Apenas notas com status Aberta podem ser impressas.");

        List<ItemNotaFiscal> itensProcessados = new List<ItemNotaFiscal>();

        foreach (ItemNotaFiscal item in nota.Itens)
        {
            string url = $"api/produtos/{item.CodigoProduto}/saldo?quantidade=-{item.Quantidade}";

            try
            {
                HttpResponseMessage response = await _httpClient.PatchAsync(url, null);

                if (!response.IsSuccessStatusCode)
                {
                    string erro = await response.Content.ReadAsStringAsync();

                    await ReverterSaldos(itensProcessados);

                    throw new ErroSaldoProdutoException($"Erro ao atualizar saldo do produto {item.CodigoProduto}: {erro}");
                }

                itensProcessados.Add(item);
            }
            catch (HttpRequestException)
            {
                await ReverterSaldos(itensProcessados);
                throw new ServicoIndisponivelException("Serviço de Estoque indisponível. Tente novamente mais tarde.");
            }
            catch (Polly.CircuitBreaker.BrokenCircuitException)
            {
                await ReverterSaldos(itensProcessados);
                throw new ServicoIndisponivelException("Serviço de Estoque temporariamente indisponível. Aguarde alguns instantes.");
            }
        }

        nota.Status = "Fechada";
        NotaFiscal atualizada = await _repository.Atualizar(nota);
        return NotaFiscalMapper.ToResponse(atualizada);
    }

    private async Task ReverterSaldos(List<ItemNotaFiscal> itensProcessados)
    {
        foreach (ItemNotaFiscal item in itensProcessados)
        {
            string urlReversao = $"api/produtos/{item.CodigoProduto}/saldo?quantidade={item.Quantidade}";

            try
            {
                await _httpClient.PatchAsync(urlReversao, null);
                Console.WriteLine($"Saldo do produto {item.CodigoProduto} revertido com sucesso.");
            }
            catch (Exception)
            {
                Console.WriteLine($"Falha ao reverter saldo do produto {item.CodigoProduto}. Intervenção manual necessária.");
            }
        }
    }
}