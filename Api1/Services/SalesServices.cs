using Api1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft;
using Api1.Repositories;
using System.Runtime.CompilerServices;

namespace Api1.Services
{
    public class SalesServices
    {
        private readonly DataContext db;
        public SalesServices(DataContext db)
        {
            this.db = db;
        }
        public Sales Get(int id)
        {
            return db.saless.Find(id);
        }

        public List<Sales> GetList()
        {
            return db.saless.ToList();
        }

        public Sales Create(Sales sales)
        {
            db.saless.Add(sales);
            db.SaveChanges();
            return sales;
        }

        public Sales Update(Sales sales)
        {
            db.saless.Update(sales);
            db.SaveChanges();
            return sales;
        }

        public void Delete(int id)
        {
            var sales = db.saless.Find(id);
            db.saless.Remove(sales);
            db.SaveChanges();
        }
    }
}
