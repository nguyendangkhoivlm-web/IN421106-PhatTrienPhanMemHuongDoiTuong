using EduHub.Ch02.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Repositories
{
    internal interface IEventRepository
    {
        void Add(Event ev);
        Event? GetById(Guid id);
        IReadOnlyList<Event> GetByClub(Guid clubId);
    }
}
