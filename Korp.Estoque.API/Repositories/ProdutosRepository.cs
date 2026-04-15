using Korp.Estoque.API.Data;
using Korp.Estoque.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Korp.Estoque.API.Repositories;

public class ProdutosRepository
{
    private readonly AppDbContext _context;

    public ProdutosRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Produto>> ListarTodos()
    {
        return await _context.Produtos.ToListAsync();
    }

    public async Task<Produto?> BuscarPorCodigo(int codigo)
    {
        return await _context.Produtos.FindAsync(codigo);
    }

    public async Task<Produto> Criar(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return produto;
    }

    public async Task<Produto> Atualizar(Produto produto)
    {
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync();
        return produto;
    }
}