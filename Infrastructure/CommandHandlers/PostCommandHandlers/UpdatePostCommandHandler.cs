using Core.BaseInterfaces;
using Core.Commands;

//using Core.Commands.NotificationCommands;
using Core.Entities;
//using Core.Entities.DSEP;
using Core.Errors;
using Core.Queries.AccountQueries;
using Core.QueryParams;
using Core.ServiceInterfaces;
using Core.Specifications;
using Core.Specifications.DSEPSpecifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.CommandHandlers.PostCommandHandlers
{


    public class UpdatePostCommandHandler : IRequestHandler<UpdatePostCommand, Post>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;
        private readonly IPostService _iPostService;
        private readonly IUserService _iUserService;
        public UpdatePostCommandHandler(IRepository repository, IMediator mediator, IPostService iPostService, IUserService iUserService)
        {
            _repository = repository;
            Mediator = mediator;
            _iPostService = iPostService;
            _iUserService = iUserService;
        }

        public async Task<Post> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
        {
            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));
            
            if (!user.Roles.Contains(Role.Admin))
            {
                throw new ForbiddenException($"Forbidden!");
            }

            if (request.input.PostTitle == "")
            {
                throw new MissingFieldException($"Title is missing!");
            }

            

            var PostEntity = await _repository.GetByIdAsync(new GetGetPostDetailSpec(request.input.Id, null, null,null));
            if (PostEntity == null
                || PostEntity.Id == Guid.Empty)
            {
                throw new NotFoundException($"Not Found!"); ;
            }

            var Translation = PostEntity.Translations.Where(x => x.Id == request.input.TranslationId);

            PostEntity.Translations.FirstOrDefault().PostTitle = request.input.PostTitle;
            PostEntity.Translations.FirstOrDefault().PostSummary = request.input.PostSummary;
            PostEntity.Translations.FirstOrDefault().PostContent = request.input.PostContent;
           
            PostEntity.Translations.FirstOrDefault().UpdatedAt = DateTime.UtcNow;
            PostEntity.Translations.FirstOrDefault().UpdatedBy = user.Id;

            //Admin
            //var Status = PostEntity.Status;
            //if (PostEntity.Status == StatusEnum.WaitingApproval)
            //{
            //    PostEntity = await _repository.GetByIdAsync(new GetPostByIdSpec(PostEntity.ReferenceId));
            //}


            PostEntity.Image = request.input.Image;
            PostEntity.Status = request.input.Status;



            PostEntity.Status = request.input.Status;

            PostEntity.UpdatedBy = user.Id;
            PostEntity.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(PostEntity);

          
            return PostEntity;
        }
    }
}

