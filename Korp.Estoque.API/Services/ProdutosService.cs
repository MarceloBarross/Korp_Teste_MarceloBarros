using Korp.Estoque.API.DTOs;
using Korp.Estoque.API.Mappers;
using Korp.Estoque.API.Repositories;

namespace Korp.Estoque.API.Service;

public class ProdutosService
{
    private readonly ProdutosRepository _repository;

    public ProdutosService(ProdutosRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ProdutoResponseDTO>> ListarTodos()
    {
        var produtos = await _repository.ListarTodos();
        return ProdutoMapper.ToResponseList(produtos);
    }

    public async Task<ProdutoResponseDTO?> BuscarPorCodigo(int codigo)
    {
        var produto = await _repository.BuscarPorCodigo(codigo);
        if (produto == null) return null;
        return ProdutoMapper.ToResponse(produto);
    }

    public async Task<ProdutoResponseDTO> Criar(ProdutoRequestDTO dto)
    {
        var produto = ProdutoMapper.ToEntity(dto);
        var criado = await _repository.Criar(produto);
        return ProdutoMapper.ToResponse(criado);
    }

    public async Task<bool> AtualizarSaldo(int codigo, decimal quantidade)
    {
        var produto = await _repository.BuscarPorCodigo(codigo);

        if (produto == null) return false;

        if (produto.Saldo < quantidade)
            throw new Exception("Saldo insuficiente.");

        produto.Saldo -= quantidade;
        await _repository.Atualizar(produto);
        return true;
    }
}