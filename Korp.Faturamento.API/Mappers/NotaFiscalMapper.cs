using Korp.Faturamento.API.DTOs;
using Korp.Faturamento.API.Models;

namespace Korp.Faturamento.API.Mappers;

public static class NotaFiscalMapper
{
    public static NotaFiscal ToEntity(NotaFiscalRequestDTO dto)
    {
        return new NotaFiscal
        {
            Itens = dto.Itens.Select(i => new ItemNotaFiscal
            {
                CodigoProduto = i.CodigoProduto,
                Quantidade = i.Quantidade
            }).ToList()
        };
    }

    public static NotaFiscalResponseDTO ToResponse(NotaFiscal nota)
    {
        return new NotaFiscalResponseDTO
        {
            Numero = nota.Numero,
            Status = nota.Status,
            DataEmissao = nota.DataEmissao,
            Itens = nota.Itens.Select(i => new ItemNotaFiscalResponseDTO
            {
                CodigoProduto = i.CodigoProduto,
                Quantidade = i.Quantidade
            }).ToList()
        };
    }

    public static List<NotaFiscalResponseDTO> ToResponseList(List<NotaFiscal> notas)
    {
        return notas.Select(ToResponse).ToList();
    }
}