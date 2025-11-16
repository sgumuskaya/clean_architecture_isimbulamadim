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
public record GetSponsorsQuery(GetSponsorsDTO input) : IRequest<List<Sponsor>>;
//public record GetSponsorTranslationsQuery(GetSponsorTranslationsDTO input) : IRequest<List<SponsorTranslation>>;
public record GetSponsorTranslationsQuery(GetSponsorTranslationsDTO input, PaginationQueryParams Pagination) : IRequest<PagedResponse<SponsorTranslation>>;

