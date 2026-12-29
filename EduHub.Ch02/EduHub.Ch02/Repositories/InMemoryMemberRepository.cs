using EduHub.Ch02.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Repositories
{
    internal class InMemoryMemberRepository : IMemberRepository
    {
        private readonly List<Member> _members = new();

        public void Add(Member member) => _members.Add(member);
        public IReadOnlyList<Member> GetByClub(Guid clubId)
            => _members.Where(m => m.ClubId == clubId).ToList();
    }
}
