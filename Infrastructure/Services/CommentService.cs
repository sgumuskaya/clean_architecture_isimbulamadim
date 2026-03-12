using Core.Authorization;
using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.DTOs;
using Core.Entities;
using Core.Enums;
using Core.Errors;
using Core.QueryParams;
using Core.Responses;
using Core.ServiceInterfaces;
using Core.Specifications.DSEPSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class CommentService : ICommentService
{
    private readonly IRepository _repository;
    public CommentService(IRepository repository)
    {
        _repository = repository;
    }

   
    public async Task<ServiceResponse> AddComment(AddCommentDTO input, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        //if (user == null)
        //{
        //    return ServiceResponse<CommentDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
        //            $"Bu işlem için yetkiniz yok!"));
        //}
        if (user == null || !user.Roles.Contains(Role.Admin))
        {
            input.Status = StatusEnum.WaitingApproval;
        }

        if (System.String.IsNullOrEmpty(input.Content))
        {
            return ServiceResponse<CommentDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Comment is missing!"));

        }
        if (input.NameId == Guid.Empty)
        {
            return ServiceResponse<CommentDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Name is missing!"));
        }
        var Name = await _repository.GetByIdAsync(new GetGetNameDetailSpec(input.NameId, null));
        if (Name == null)
        {
            return ServiceResponse<CommentDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Name not found!"));
        }

        var NewCommentInput = new Comment
        {
            CommentTitle = input.CommentTitle,
            Content = input.Content,
            AuthorName = input.AuthorName,
            AuthorEmail = input.AuthorEmail,
            AuthorPhone = input.AuthorPhone,
            NameId = input.NameId,
            Status = input.Status,
            UserId = (user==null?null:user.Id),
            CreatedBy = (user == null ? Guid.Empty : user.Id)
        };
        


        var NewComment = await _repository.AddAsync(NewCommentInput);
        var commentDTO = CommentDTO.FromObject(NewComment);
        return ServiceResponse<CommentDTO>.ForSuccess(commentDTO);
    }
    public async Task<ServiceResponse> UpdateComment(UpdateCommentDTO input, UserClaims userInput)
    {
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (user == null)
        {
            return ServiceResponse<CommentDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Bu işlem için yetkiniz yok!"));
        }

        var Comment = await _repository.GetByIdAsync(new GetCommentDetailSpec(input.Id));
        if (Comment == null)
        {
            return ServiceResponse<CommentDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Yorum bulunamadı!"));
        }
        if (!user.Roles.Contains(Role.Admin)
            &&user.Id!=Comment.UserId)
        {
            return ServiceResponse<CommentDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                   $"Bu işlem için yetkiniz yok! Başkasının yorumunu düzenleyemezsiniz. Lütfen tekrar giriş yapın."));
        }
        if (!user.Roles.Contains(Role.Admin))
        {
            input.Status = StatusEnum.WaitingApproval;
        }
        
        Comment.AuthorEmail = input.AuthorEmail;
        Comment.AuthorPhone = input.AuthorPhone;
        Comment.AuthorName = input.AuthorName;
        Comment.CommentTitle = input.CommentTitle;
        Comment.Content = input.Content;
        Comment.Status = input.Status;
        Comment.UpdatedAt = DateTime.UtcNow;
        Comment.UpdatedBy = user.Id;

        await _repository.UpdateAsync(Comment);

        return ServiceResponse.ForSuccess();
    }
    public async Task<ServiceResponse<PagedResponse<CommentDTO>>> GetCommentsAsync(CommentQueryParams queryParams)
    {
        var Comments = await _repository.PageAsync(queryParams, new GetCommentsSpec(queryParams));
        return ServiceResponse<PagedResponse<CommentDTO>>.ForSuccess(CommentDTO.FromObject(Comments));
    }
    public async Task<ServiceResponse<CommentDTO>> GetCommentDetailAsync(Guid id, UserClaims? user = null)
    {
        CommentDTO famousPersonDTO = new CommentDTO();
        try
        {


            var Comment = await _repository.GetByIdAsync(new GetCommentDetailSpec(id));
            if (Comment == null)
            {
                return ServiceResponse<CommentDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Yorum bulunamadı!"));
            }

            famousPersonDTO = CommentDTO.FromObject(Comment);


        }
        catch (Exception ex)
        {

        }

        return ServiceResponse<CommentDTO>.ForSuccess(famousPersonDTO);
    }
}
