using EduHub.Ch02.Domain;
using EduHub.Ch02.Patterns.Observers;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Services
{
    internal interface IEventService
    {
        void Subscribe(IEventObserver observer);
        void Unsubscribe(IEventObserver observer);
        Event CreateEvent(Guid clubId, string title, DateTime date, int capacity = Event.DefaultCapacity);
        void Register(Guid eventId, Guid memberId);
        void CheckIn(Guid eventId, Guid memberId);
    }
}

