using EduHub.Ch02.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Repositories
{
    internal interface IMemberRepository
    {
        void Add(Member member);
        IReadOnlyList<Member> GetByClub(Guid clubId);
    }
}
