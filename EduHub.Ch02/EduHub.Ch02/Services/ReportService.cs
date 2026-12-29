using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Services
{
    internal class ReportService : IReportService
    {
        private readonly IClubReader _clubs;
        private readonly IMemberRepository _members;
        private readonly IEventRepository _events;

        public ReportService(IClubReader clubs, IMemberRepository members, IEventRepository events)
        {
            _clubs = clubs;
            _members = members;
            _events = events;
        }

        public string Generate(IReportStrategy strategy)
        {
            var stats = _clubs.GetAll().Select(club =>
            {
                var members = _members.GetByClub(club.Id);
                var events = _events.GetByClub(club.Id);
                var registered = events.Sum(e => e.RegisteredMemberIds.Count);
                var checkedIn = events.Sum(e => e.CheckedInMemberIds.Count);

                return new ClubStat(club.Name, members.Count, events.Count, registered, checkedIn);
            }).ToList();

            return strategy.Render(stats);
        }
    }
}
