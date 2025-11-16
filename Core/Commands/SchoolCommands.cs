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
public record GenerateNewInviteCodeCommand(UserClaims User, GenerateNewInviteCodeDTO input) : IRequest<string>;
public record AddSchoolCommand(UserClaims User, AddSchoolDTO input) : IRequest<School>;
public record AddClassRoomCommand(UserClaims User, AddClassRoomDTO input) : IRequest<ClassRoom>;