using Api1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft;
using Api1.Repositories;
using System.Runtime.CompilerServices;

namespace Api1.Services
{
    public class ProdukServices
    {
        private readonly DataContext db;
        public ProdukServices(DataContext db)
        {
            this.db = db;
        }
        public Produk Get(int id)
        {
            return db.produk.Find(id);
        }

        public List<Produk> GetList()
        {
            return db.produk.ToList();
        }

        public Produk Create(Produk produk)
        {
            db.produk.Add(produk);
            db.SaveChanges();
            return produk;
        }

        public Produk Update(Produk produk)
        {
            db.produk.Update(produk);
            db.SaveChanges();
            return produk;
        }

        public void Delete(int id)
        {
            var produk = db.produk.Find(id);
            db.produk.Remove(produk);
            db.SaveChanges();
        }
    }
}
