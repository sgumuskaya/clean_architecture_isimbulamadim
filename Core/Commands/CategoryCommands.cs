using Core.Authorization;
using Core.DTOs;
using Core.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Commands;

public record AddCategoryCommand(UserClaims User, AddCategoryDTO input) : IRequest<Category>;  
