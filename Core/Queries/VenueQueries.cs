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
public record GetVenuesQuery(GetVenuesDTO input) : IRequest<List<Venue>>;
//public record GetVenueTranslationsQuery(GetVenueTranslationsDTO input) : IRequest<List<VenueTranslation>>;
public record GetVenueTranslationsQuery(GetVenueTranslationsDTO input, PaginationQueryParams Pagination) : IRequest<PagedResponse<VenueTranslation>>;

