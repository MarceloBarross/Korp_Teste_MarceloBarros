namespace Korp.Estoque.API.DTOs;

public class ProdutoResponseDTO
{
    public int Codigo { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
}