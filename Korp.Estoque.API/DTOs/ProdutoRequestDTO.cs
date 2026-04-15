namespace Korp.Estoque.API.DTOs;

public class ProdutoRequestDTO
{
    public string Descricao { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
}