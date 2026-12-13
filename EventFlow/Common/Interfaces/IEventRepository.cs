using Common.Models;

namespace Common.Interfaces
{
    public interface IEventRepository
    {
        IQueryable<Event> GetEvents();
        Event? GetEvent(int id);
        void AddEvent(Event eventItem);
        void AddSession(int eventId, Session session);
        IQueryable<Session> GetSessions(int eventId);
    }
}