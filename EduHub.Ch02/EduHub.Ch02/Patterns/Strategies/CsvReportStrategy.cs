using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Patterns.Strategies
{
    internal class CsvReportStrategy : IReportStrategy
    {
        public string Name => "CSV";

        public string Render(IReadOnlyList<ClubStat> stats)
        {
            var header = "Club,Members,Events,Registered,CheckedIn";
            var lines = stats.Select(s => $"\"{s.ClubName}\",{s.Members},{s.Events},{s.Registered},{s.CheckedIn}");
            return header + Environment.NewLine + string.Join(Environment.NewLine, lines);
        }
    }
}
