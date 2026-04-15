using Korp.Faturamento.API.DTOs;
using Korp.Faturamento.API.Mappers;
using Korp.Faturamento.API.Models;
using Korp.Faturamento.API.Repositories;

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
        if (nota == null) return null;
        return NotaFiscalMapper.ToResponse(nota);
    }

    public async Task<NotaFiscalResponseDTO> Criar(NotaFiscalRequestDTO dto)
    {
        NotaFiscal nota = NotaFiscalMapper.ToEntity(dto);
        NotaFiscal criada = await _repository.Criar(nota);
        return NotaFiscalMapper.ToResponse(criada);
    }

    public async Task<NotaFiscalResponseDTO> Imprimir(int numero)
    {
        NotaFiscal? nota = await _repository.BuscarPorNumero(numero);

        if (nota == null)
            throw new Exception("Nota fiscal não encontrada.");

        if (nota.Status != "Aberta")
            throw new Exception("Apenas notas com status Aberta podem ser impressas.");

        foreach (ItemNotaFiscal item in nota.Itens)
        {
            HttpResponseMessage response = await _httpClient.PatchAsync(
                $"/api/produtos/{item.CodigoProduto}/saldo?quantidade={item.Quantidade}",
                null
            );

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erro ao atualizar saldo do produto {item.CodigoProduto}.");
        }

        nota.Status = "Fechada";
        NotaFiscal atualizada = await _repository.Atualizar(nota);
        return NotaFiscalMapper.ToResponse(atualizada);
    }
}