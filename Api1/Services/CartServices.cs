using Api1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft;
using Api1.Repositories;
using System.Runtime.CompilerServices;

namespace Api1.Services
{
    public class CartServices
    {
        private readonly DataContext db;
        public CartServices(DataContext db)
        {
            this.db = db;
        }
        public Cart Get(int id)
        {
            return db.cart.Find(id);
        }

        public List<Cart> GetList()
        {
            return db.cart.ToList();
        }

        public Cart Create(Cart cart)
        {
            db.cart.Add(cart);
            db.SaveChanges();
            return cart;
        }

        public Cart Update(Cart cart)
        {
            db.cart.Update(cart);
            db.SaveChanges();
            return cart;
        }

        public void Delete(int id)
        {
            var cart = db.cart.Find(id);
            db.cart.Remove(cart);
            db.SaveChanges();
        }
    }
}
