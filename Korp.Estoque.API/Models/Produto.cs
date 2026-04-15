using System.ComponentModel.DataAnnotations;

namespace Korp.Estoque.API.Models;

public class Produto
{
    [Key]
    public int Codigo { get; set; }

    public string Descricao { get; set; } = string.Empty;

    public decimal Saldo { get; set; }

    public Produto() { }

    public Produto(int codigo, string descricao, decimal saldo)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("A descrição do produto é obrigatória.", nameof(descricao));

        if (saldo < 0)
            throw new ArgumentOutOfRangeException(nameof(saldo), "O saldo não pode ser negativo.");

        Codigo = codigo;
        Descricao = descricao;
        Saldo = saldo;
    }
}