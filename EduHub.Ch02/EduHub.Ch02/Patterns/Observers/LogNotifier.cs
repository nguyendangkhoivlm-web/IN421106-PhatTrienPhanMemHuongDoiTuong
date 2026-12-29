using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Patterns.Observers
{
    internal class LogNotifier : IEventObserver
    {
        private readonly IAppLogger _logger;

        public LogNotifier(IAppLogger logger) => _logger = logger;

        public void OnEventCreated(Event ev, Club club)
        {
            Console.WriteLine($"[LOG] Event created: '{ev.Title}' ({club.Name})");
            _logger.Info($"Observer logged event '{ev.Title}' for '{club.Name}'");
        }
    }
}
