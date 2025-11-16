using Core.BaseEntities;
using Core.DTOs;
using Core.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Queries;
public record GetSchoolsQuery(GetSchoolsDTO input, PaginationQueryParams Pagination) : IRequest<PagedResponse<SchoolDTO>>;
