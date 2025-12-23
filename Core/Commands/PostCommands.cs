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
public record AddPostCommand(UserClaims User, AddPostDTO input) : IRequest<Post>;
public record UpdatePostCommand(UserClaims User, UpdatePostDTO input) : IRequest<Post>;

