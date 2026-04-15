using System.ComponentModel.DataAnnotations;

namespace Korp.Faturamento.API.Models;

public class NotaFiscal
{
    [Key]
    public int Numero { get; set; }
    public string Status { get; set; } = "Aberta";
    public DateTime DataEmissao { get; set; } = DateTime.UtcNow;
    public List<ItemNotaFiscal> Itens { get; set; } = new List<ItemNotaFiscal>();
}