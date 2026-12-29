using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Domain
{
    public class Member
    {
        public Guid Id { get; private set; }
        public Guid ClubId { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public DateTime JoinedAt { get; private set; }

        private Member(Guid id, Guid clubId, string name, string email, DateTime joinedAt)
        {
            Id = id;
            ClubId = clubId;
            Name = name;
            Email = email;
            JoinedAt = joinedAt;
        }

        public static Member Create(Guid clubId, string name, string email)
        {
            if (clubId == Guid.Empty)
                throw new ArgumentException("ClubId không hợp lệ.", nameof(clubId));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tên thành viên không được để trống.", nameof(name));

            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new ArgumentException("Email không hợp lệ.", nameof(email));

            return new Member(Guid.NewGuid(), clubId, name.Trim(), email.Trim(), DateTime.UtcNow);
        }
    }
}
