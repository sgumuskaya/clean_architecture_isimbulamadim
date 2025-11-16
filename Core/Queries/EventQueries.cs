using Core.Authorization;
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
public record GetEventsQuery(GetEventsDTO input) : IRequest<List<Event>>;
public record GetEventTranslationsQuery(GetEventTranslationsDTO input, PaginationQueryParams Pagination) : IRequest<PagedResponse<EventTranslation>>;
public record GetEventSponsorsQuery(GetEventSponsorsDTO input) : IRequest<List<EventSponsor>>;