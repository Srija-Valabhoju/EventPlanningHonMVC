using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class Repository : IRepository
    {
        public readonly EventDbContext _db;
        public Repository(EventDbContext db)
        {
            _db = db;
        }
        public List<Event> ViewAllEvents()
        {
            return _db.Event.ToList();
        }
        public Event? ViewEventById(int EventId)
        {
            return _db.Event.Find(EventId);
        }
        public bool CreateEvent(Event events)
        {
            if (events == null) { return false; }
            _db.Event.Add(events);
            _db.SaveChanges();
            return true;
        }
        public bool UpdateEvent(Event events)
        {
            if (events == null) { return false; }
            _db.Event.Update(events);
            _db.SaveChanges();
            return true;
        }
    }
}
