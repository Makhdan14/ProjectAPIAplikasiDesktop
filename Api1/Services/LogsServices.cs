using Api1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft;
using Api1.Repositories;
using System.Runtime.CompilerServices;

namespace Api1.Services
{
    public class LogsServices
    {
        private readonly DataContext db;
        public LogsServices(DataContext db)
        {
            this.db = db;
        }
        public Logs Get(int id)
        {
            return db.logs.Find(id);
        }

        public List<Logs> GetList()
        {
            return db.logs.ToList();
        }

        public Logs Create(Logs logs)
        {
            db.logs.Add(logs);
            db.SaveChanges();
            return logs ;
        }

        public Logs Update(Logs logs)
        {
            db.logs.Update(logs);
            db.SaveChanges();
            return logs;
        }

        public void Delete(int id)
        {
            var logs = db.logs.Find(id);
            db.logs.Remove(logs);
            db.SaveChanges();
        }
    }
}
