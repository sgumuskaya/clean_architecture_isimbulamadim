using Core.BaseEntities;
using Core.DTOs;
using Core.Entities;
using Core.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Queries;
public record GetPostsQuery(LanguageEnum language) : IRequest<List<Post>>;
//public record GetPostTranslationsQuery(GetPostTranslationsDTO input) : IRequest<List<PostTranslation>>;
public record GetPostTranslationsQuery(GetPostTranslationsDTO input, PaginationQueryParams Pagination) : IRequest<PagedResponse<PostTranslation>>;

