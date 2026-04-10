using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Api1.Models;

namespace Api1.Repositories
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions options) : base(options) { }
        public DbSet<userss> userss { get; set; }
        public DbSet<Produk> produk {  get;set; }
        public DbSet<Sales> saless { get; set; }
        public DbSet<Logs> logs { get; set; }
        public DbSet<Cart> cart { get; set; }

    }
}