using Api1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft;
using Api1.Repositories;
using System.Runtime.CompilerServices;

namespace Api1.Services
{
    public class UserServices
    {
        private readonly DataContext db;
        public UserServices(DataContext db)
        {
            this.db = db;
        }
        public userss Get (int id)
        {
            return db.userss.Find(id);
        }

        public List<userss> GetList()
        {
            return db.userss.ToList();
        }

        public userss Create (userss user)
        {
            db.userss.Add(user);
            db.SaveChanges();
            return user;
        }

        public userss Update(userss user)
        {
            db.userss.Update(user);
            db.SaveChanges();
            return user;
        }

        public void Delete (int id)
        {
            var user = db.userss.Find(id);
            db.userss.Remove(user);
            db.SaveChanges();
        }
    }
}
