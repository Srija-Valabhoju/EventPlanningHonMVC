using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IRepository
    {
        public List<Event> ViewAllEvents();
        public Event? ViewEventById(int EventId);
        public bool CreateEvent(Event events);
        public bool UpdateEvent(Event events);
    }
}
