using EduHub.Ch02.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Services
{
    internal interface IClubService
    {
        Club CreateClub(string name, string description, string presidentEmail);
        Member AddMember(Guid clubId, string name, string email);
    }
}
