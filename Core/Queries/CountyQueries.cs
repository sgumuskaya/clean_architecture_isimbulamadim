using Core.DTOs;
using Core.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Queries;
public record GetCountiesQuery(GetCountiesDTO input) : IRequest<List<County>>;
public record GetCountyTranslationsQuery(GetCountyTranslationsDTO input) : IRequest<List<CountyTranslation>>;

