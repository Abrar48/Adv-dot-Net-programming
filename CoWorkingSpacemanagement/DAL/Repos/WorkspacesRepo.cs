using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class WorkspacesRepo
    {
        CoWorkingDbContext db;
        public WorkspacesRepo(CoWorkingDbContext db)
        {
            this.db = db;
        }

        public bool Create(Workspace w)
        {
            db.Workspaces.Add(w);
            return db.SaveChanges() > 0;
        }

        public List<Workspace> Get()
        {
            return db.Workspaces.ToList();
        }

        public Workspace Get(int id)
        {
            return db.Workspaces.Find(id);
        }

        public bool Update(Workspace w)
        {
            var exobj = Get(w.Id);
            db.Entry(exobj).CurrentValues.SetValues(w);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.Workspaces.Remove(exobj);
            return db.SaveChanges() > 0;
        }
    }
}