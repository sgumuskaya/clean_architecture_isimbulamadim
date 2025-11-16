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
public record GetArtistsQuery(GetArtistsDTO input) : IRequest<List<Artist>>;
public record GetArtistTranslationsQuery(GetArtistTranslationsDTO input, PaginationQueryParams Pagination) : IRequest<PagedResponse<ArtistTranslation>>;
