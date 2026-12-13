using Common.Interfaces;
using Common.Models;
using DataAccess.Context;

namespace DataAccess.Repositories
{
    public class EventDbRepository : IEventRepository
    {
        private EventFlowDbContext _context;

        public EventDbRepository(EventFlowDbContext context)
        {
            _context = context;
        }

        public IQueryable<Event> GetEvents()
        {
            return _context.Events;
        }

        public Event? GetEvent(int id)
        {
            return _context.Events.SingleOrDefault(e => e.Id == id);
        }

        public void AddEvent(Event eventItem)
        {
            _context.Events.Add(eventItem);
            _context.SaveChanges();
        }

        public void AddSession(int eventId, Session session)
        {
            session.EventId = eventId;
            _context.Sessions.Add(session);
            _context.SaveChanges();
        }

        public IQueryable<Session> GetSessions(int eventId)
        {
            return _context.Sessions
                .Where(s => s.EventId == eventId)
                .OrderBy(s => s.StartTime);
        }
    }
}