using CalendarApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CalendarApi.Interfaces
{
    public interface IEventRepository
    {
        // CRUD Operations
        IEnumerable<Event> GetAll();
        Event? GetById(int id);
        Event Add(Event newEvent);
        Event? Update(Event updatedEvent);
        bool Delete(int id);
        IEnumerable<Event> GetEventsByRange(DateTime start, DateTime end);
    }
}
