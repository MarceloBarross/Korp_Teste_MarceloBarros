using System.ComponentModel.DataAnnotations;

namespace Korp.Estoque.API.Models;

public class Produto
{
    [Key]
    public int Codigo { get; set; }

    public string Descricao { get; set; } = string.Empty;

    public decimal Saldo { get; set; }
}