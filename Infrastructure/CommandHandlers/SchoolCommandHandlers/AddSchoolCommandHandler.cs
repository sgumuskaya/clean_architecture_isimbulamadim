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

namespace Infrastructure.CommandHandlers.SchoolCommandHandlers
{


    public class AddSchoolCommandHandler : IRequestHandler<AddSchoolCommand, School>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddSchoolCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<School> Handle(AddSchoolCommand request, CancellationToken cancellationToken)
        {
            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));
            if (!user.Roles.Contains(Role.Admin))
            {
                throw new ForbiddenException($"Forbidden!");
            }

            var newSchoolInput = new School
            {
                SchoolName = request.input.SchoolName,
                SchoolType = request.input.SchoolType,
                Logo = request.input.Logo,
                MaxStudentCount = request.input.MaxStudentCount,
                SchoolPrincipalId = request.input.SchoolPrincipalId,
                CountyId = request.input.CountyId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user.Id,
                IpAddress = request.input.IpAddress,
                Deleted = false,
            };
            var newRecord = await _repository.AddAsync(newSchoolInput);

            return newRecord;
        }
    }
}

