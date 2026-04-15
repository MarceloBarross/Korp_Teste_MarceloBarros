using Korp.Faturamento.API.Data;
using Korp.Faturamento.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Korp.Faturamento.API.Repositories;

public class NotaFiscalRepository
{
    private readonly AppDbContext _context;

    public NotaFiscalRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<NotaFiscal>> ListarTodos()
    {
        return await _context.NotasFiscais
            .Include(n => n.Itens)
            .ToListAsync();
    }

    public async Task<NotaFiscal?> BuscarPorNumero(int numero)
    {
        return await _context.NotasFiscais
            .Include(n => n.Itens)
            .FirstOrDefaultAsync(n => n.Numero == numero);
    }

    public async Task<NotaFiscal> Criar(NotaFiscal nota)
    {
        _context.NotasFiscais.Add(nota);
        await _context.SaveChangesAsync();
        return nota;
    }

    public async Task<NotaFiscal> Atualizar(NotaFiscal nota)
    {
        _context.NotasFiscais.Update(nota);
        await _context.SaveChangesAsync();
        return nota;
    }
}