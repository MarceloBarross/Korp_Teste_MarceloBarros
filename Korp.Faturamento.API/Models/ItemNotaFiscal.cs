using System.ComponentModel.DataAnnotations;

namespace Korp.Faturamento.API.Models;

public class ItemNotaFiscal
{
    [Key]
    public int Id { get; set; }
    public int NotaFiscalNumero { get; set; }
    public int CodigoProduto { get; set; }
    public decimal Quantidade { get; set; }

    public NotaFiscal NotaFiscal { get; set; } = null!;
}