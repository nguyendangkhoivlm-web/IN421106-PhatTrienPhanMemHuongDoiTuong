using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Services 
{
    internal class ClubService : IClubService
    {
        private readonly IClubRepository _clubs;
        private readonly IMemberRepository _members;
        private readonly INotificationService _notifier;
        private readonly IAppLogger _logger;

        public ClubService(
            IClubRepository clubs,
            IMemberRepository members,
            INotificationService notifier,
            IAppLogger logger)
        {
            _clubs = clubs;
            _members = members;
            _notifier = notifier;
            _logger = logger;
        }

        public Club CreateClub(string name, string description, string presidentEmail)
        {
            var club = Club.Create(name, description);
            _clubs.Add(club);
            _logger.Info($"Club created: {club.Name}");
            _notifier.Send(presidentEmail, $"Club '{club.Name}' created successfully.");
            return club;
        }

        public Member AddMember(Guid clubId, string name, string email)
        {
            var club = _clubs.GetById(clubId)
                ?? throw new KeyNotFoundException($"Không tìm thấy CLB có Id: {clubId}");

            var currentCount = _members.GetByClub(clubId).Count;
            if (!club.HasRoom(currentCount))
                throw new InvalidOperationException($"CLB '{club.Name}' đã đạt tối đa {Club.MaxMembers} thành viên.");

            var member = Member.Create(clubId, name, email);
            _members.Add(member);
            _logger.Info($"Member '{member.Name}' added to '{club.Name}'");
            _notifier.Send(member.Email, $"Welcome to {club.Name}!");
            return member;
        }
    }
}
