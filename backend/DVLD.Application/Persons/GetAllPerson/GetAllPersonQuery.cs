using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.Contracts.Persons;
using DVLD.Application.Abstractions;
using DVLD.Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Application.Persons.GetAllPerson
{
    public sealed record GetAllPersonQuery : IQuery<PagedList<GetAllPersonResponse>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchTerm { get; init; }
        public Gender? Gender { get; init; }
    }
}
