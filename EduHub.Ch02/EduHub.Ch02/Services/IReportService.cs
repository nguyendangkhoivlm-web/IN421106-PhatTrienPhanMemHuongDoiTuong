using EduHub.Ch02.Patterns.Strategies;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Services
{
    internal interface IReportService
    {
        string Generate(IReportStrategy strategy);
    }
}
