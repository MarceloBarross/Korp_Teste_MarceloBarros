namespace Korp.Faturamento.API.DTOs;

public class NotaFiscalResponseDTO
{
    public int Numero { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime DataEmissao { get; set; }
    public List<ItemNotaFiscalResponseDTO> Itens { get; set; } = new List<ItemNotaFiscalResponseDTO>();
}