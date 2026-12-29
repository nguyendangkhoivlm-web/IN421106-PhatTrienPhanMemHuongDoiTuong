using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Patterns.Strategies
{
    internal record ClubStat
    (
        string ClubName,
        int Members,
        int Events,
        int Registered,
        int CheckedIn
    );
}
    
