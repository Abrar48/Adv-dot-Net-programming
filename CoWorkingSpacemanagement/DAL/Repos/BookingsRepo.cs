using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class BookingsRepo
    {
        CoWorkingDbContext db;
        public BookingsRepo(CoWorkingDbContext db)
        {
            this.db = db;
        }

        public bool Create(Booking b)
        {
            db.Bookings.Add(b);
            return db.SaveChanges() > 0;
        }

        public List<Booking> Get()
        {
            return db.Bookings.ToList();
        }

        public Booking Get(int id)
        {
            return db.Bookings.Find(id);
        }

        public bool Update(Booking b)
        {
            var exobj = Get(b.Id);
            db.Entry(exobj).CurrentValues.SetValues(b);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.Bookings.Remove(exobj);
            return db.SaveChanges() > 0;
        }
    }
}