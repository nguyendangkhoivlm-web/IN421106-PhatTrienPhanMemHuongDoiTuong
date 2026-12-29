using EduHub.Ch02.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Repositories
{
    internal class InMemoryEventRepository : IEventRepository
    {
        private readonly List<Event> _events = new();

        public void Add(Event ev) => _events.Add(ev);
        public Event? GetById(Guid id) => _events.FirstOrDefault(e => e.Id == id);
        public IReadOnlyList<Event> GetByClub(Guid clubId)
            => _events.Where(e => e.ClubId == clubId).ToList();
    }
}

