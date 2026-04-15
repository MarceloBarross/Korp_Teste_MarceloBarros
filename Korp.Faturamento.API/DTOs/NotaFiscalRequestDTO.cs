namespace Korp.Faturamento.API.DTOs;

public class NotaFiscalRequestDTO
{
    public List<ItemNotaFiscalRequestDTO> Itens { get; set; } = new List<ItemNotaFiscalRequestDTO>();
}