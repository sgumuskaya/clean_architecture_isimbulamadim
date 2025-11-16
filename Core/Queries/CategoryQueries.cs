using Core.DTOs;
using Core.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Queries;
public record GetCategoriesQuery(GetCategoriesDTO input) : IRequest<List<Category>>;
public record GetCategoryTranslationsQuery(GetCategoryTranslationsDTO input) : IRequest<List<CategoryTranslation>>;

