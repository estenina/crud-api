using CalendarApi.Interfaces;
using CalendarApi.Models;

namespace CalendarApi.Data
{
    public class MockEventRepository : IEventRepository
    {
        // 1. Static list to hold mock data (in-memory)
        private static readonly List<Event> _events = new List<Event>
        {
            new Event { Id = 1, Title = "Team Standup", StartTime = DateTime.Now.AddHours(1), EndTime = DateTime.Now.AddHours(1.5), Description = "Daily sync", Location = "Zoom" },
            new Event { Id = 2, Title = "Angular Review", StartTime = DateTime.Now.AddDays(1), EndTime = DateTime.Now.AddDays(1).AddHours(2), Description = "Front-end code review", Location = "Office A" }
        };
        private static int _nextId = 3; 
        // 2. Implement Create (C)
        public Event Add(Event newEvent)
        {
            newEvent.Id = _nextId++;
            _events.Add(newEvent);
            return newEvent;
        }
        // 3. Implement Read (R)
        public IEnumerable<Event> GetAll() => _events;

        public Event? GetById(int id) => _events.FirstOrDefault(e => e.Id == id);

        // 4. Implement Update (U)
        public Event? Update(Event updatedEvent)
        {
            var existingEvent = GetById(updatedEvent.Id);
            if (existingEvent == null) return null;

            existingEvent.Title = updatedEvent.Title;
            existingEvent.Description = updatedEvent.Description;
            existingEvent.StartTime = updatedEvent.StartTime;
            existingEvent.EndTime = updatedEvent.EndTime;
            existingEvent.Location = updatedEvent.Location;

            return existingEvent;
        }
        // 5. Implement Delete (D)
        public bool Delete(int id)
        {
            var eventToDelete = GetById(id);
            if (eventToDelete == null) return false;

            _events.Remove(eventToDelete);
            return true;
        }
        // 6. Implement Read by Range (For Calendar View)
        public IEnumerable<Event> GetEventsByRange(DateTime start, DateTime end)
        {
            return _events.Where(e => e.StartTime < end && e.EndTime > start);
        }
    }
}
