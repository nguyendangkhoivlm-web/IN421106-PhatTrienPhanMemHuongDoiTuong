using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Services
{
    internal class EventService : IEventService
    {
        private readonly IEventRepository _events;
        private readonly IClubReader _clubs;
        private readonly IAppLogger _logger;
        private readonly List<IEventObserver> _observers = new();

        public EventService(IEventRepository events, IClubReader clubs, IAppLogger logger)
        {
            _events = events;
            _clubs = clubs;
            _logger = logger;
        }

        public void Subscribe(IEventObserver observer)
        {
            if (!_observers.Contains(observer))
                _observers.Add(observer);
        }

        public void Unsubscribe(IEventObserver observer) => _observers.Remove(observer);

        public Event CreateEvent(Guid clubId, string title, DateTime date, int capacity = Event.DefaultCapacity)
        {
            var club = _clubs.GetById(clubId)
                ?? throw new KeyNotFoundException($"Không tìm thấy CLB có Id: {clubId}");

            var ev = Event.Create(clubId, title, date, capacity);
            _events.Add(ev);

            // Phát thông báo cho mọi Observer đã đăng ký
            foreach (var observer in _observers.ToList())
            {
                observer.OnEventCreated(ev, club);
            }

            return ev;
        }

        public void Register(Guid eventId, Guid memberId)
        {
            var ev = _events.GetById(eventId)
                ?? throw new KeyNotFoundException($"Không tìm thấy sự kiện có Id: {eventId}");

            ev.Register(memberId);
            _logger.Info($"Member {memberId} registered for '{ev.Title}'");
        }

        public void CheckIn(Guid eventId, Guid memberId)
        {
            var ev = _events.GetById(eventId)
                ?? throw new KeyNotFoundException($"Không tìm thấy sự kiện có Id: {eventId}");

            ev.CheckIn(memberId);
            _logger.Info($"Member {memberId} checked in to '{ev.Title}'");
        }
    }
}
