using Korp.Estoque.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Korp.Estoque.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Produto> Produtos { get; set; }
}