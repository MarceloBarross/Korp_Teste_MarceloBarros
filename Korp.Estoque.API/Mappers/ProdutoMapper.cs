using Korp.Estoque.API.DTOs;
using Korp.Estoque.API.Models;

namespace Korp.Estoque.API.Mappers;

public static class ProdutoMapper
{
    public static Produto ToEntity(ProdutoRequestDTO dto)
    {
        return new Produto
        {
            Descricao = dto.Descricao,
            Saldo = dto.Saldo
        };
    }

    public static ProdutoResponseDTO ToResponse(Produto produto)
    {
        return new ProdutoResponseDTO
        {
            Codigo = produto.Codigo,
            Descricao = produto.Descricao,
            Saldo = produto.Saldo
        };
    }

    public static List<ProdutoResponseDTO> ToResponseList(List<Produto> produtos)
    {
        return produtos.Select(ToResponse).ToList();
    }
}