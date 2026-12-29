using EduHub.Ch02.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Patterns.Observers
{
    internal interface IEventObserver
    {
        void OnEventCreated(Event ev, Club club);
    }
}

