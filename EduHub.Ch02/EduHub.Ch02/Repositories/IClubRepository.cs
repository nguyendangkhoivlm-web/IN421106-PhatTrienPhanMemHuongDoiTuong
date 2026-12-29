using EduHub.Ch02.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Repositories
{

    internal interface IClubReader
    {
        IReadOnlyList<Club> GetAll();
        Club? GetById(Guid id);
    }

    internal interface IClubRepository : IClubReader
    {
        void Add(Club club);
    }
}
