using Core.BaseInterfaces;
using Core.Commands;

//using Core.Commands.NotificationCommands;
using Core.Entities;
//using Core.Entities.DSEP;
using Core.Errors;
using Core.Queries.AccountQueries;
using Core.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.CommandHandlers.ClassRoomCommandHandlers
{


    public class AddClassRoomCommandHandler : IRequestHandler<AddClassRoomCommand, ClassRoom>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddClassRoomCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<ClassRoom> Handle(AddClassRoomCommand request, CancellationToken cancellationToken)
        {
            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));
            if (!user.Roles.Contains(Role.Admin))
            {
                throw new ForbiddenException($"Forbidden!");
            }
            var inviteCode = await Mediator.Send(new GenerateNewInviteCodeCommand(request.User, new Core.DTOs.GenerateNewInviteCodeDTO()));

            var newClassRoomInput = new ClassRoom
            {
                SchoolId = request.input.SchoolId,
                BranchCode = request.input.BranchCode,
                TeacherUserId = request.input.TeacherUserId,
                MaxStudentCount = request.input.MaxStudentCount,
                InviteCode= inviteCode,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user.Id,
                IpAddress = request.input.IpAddress,
                Deleted = false,
            };
            var newRecord = await _repository.AddAsync(newClassRoomInput);

            return newRecord;
        }
    }
}

