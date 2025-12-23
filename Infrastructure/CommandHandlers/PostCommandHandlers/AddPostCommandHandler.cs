using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;


//using Core.Commands.NotificationCommands;
using Core.Entities;
//using Core.Entities.DSEP;
using Core.Errors;
using Core.Queries.AccountQueries;
using Core.Responses;
using Core.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.CommandHandlers.PostCommandHandlers
{


    public class AddPostCommandHandler : IRequestHandler<AddPostCommand, Post>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddPostCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<Post> Handle(AddPostCommand request, CancellationToken cancellationToken)
        {

            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));

            Post PostTmp = new Post();
            if (String.IsNullOrEmpty(request.input.PostTitle))
            {
                    throw new MissingFieldException($"Title is missing!");
            }

            var newPostId = new Guid();
            if (!request.input.PostId.HasValue)
            {
                var newPostInput = new Post
                {
                    PostType = request.input.PostType,
                    Image= request.input.Image,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = user.Id,
                    Deleted = false,
                };
                PostTmp = await _repository.AddAsync(newPostInput);
                newPostId = PostTmp.Id;
            }
            else
            {
                newPostId = request.input.PostId.Value;
            }
            var NewTranslationInput = new PostTranslation
            {
                PostId = newPostId,
                PostTitle = request.input.PostTitle,
                PostSummary = request.input.PostSummary,
                PostContent = request.input.PostContent,
                Url = request.input.Url,
                Ordering = request.input.Ordering,
                LanguageCode = request.input.LanguageCode,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user.Id,
                Deleted = false,
            };


            var NewTranslation = await _repository.AddAsync(NewTranslationInput);


            return PostTmp;
        }
    }
}

