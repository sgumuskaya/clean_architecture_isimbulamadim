using Azure.Core;
using ClosedXML.Excel;
using Core.Authorization;
using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.DTOs;
using Core.Entities;
using Core.Enums;
using Core.Errors;
using Core.Queries.AccountQueries;
using Core.QueryParams;
using Core.Responses;
using Core.ServiceInterfaces;
using Core.Specifications;
using Core.Specifications.DSEPSpecifications;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2013.Excel;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infrastructure.Services.PostServices;
public class PostService : IPostService
{
    private readonly IRepository _repository;
    public PostService(IRepository repository)
    {
        _repository = repository;
    }

    public static string ConvertUrlsToLinks(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        string pattern = @"(http[s]?://[^\s]+)";
        string replacement = "<a href=\"$1\" target=\"_blank\">$1</a>";

        return Regex.Replace(input, pattern, replacement);
    }
    public async Task<ServiceResponse<PagedResponse<PostDTO>>> GetAllAsync(PostQueryParams queryParams)
    {
        var Posts = await _repository.PageAsync(queryParams, new GetPostSpec(queryParams));
        return ServiceResponse<PagedResponse<PostDTO>>.ForSuccess(PostDTO.FromObject(Posts));
    }
     public async Task<ServiceResponse<PostDTO>> GetDetailAsync(Guid? id, string? url, string? postType, LanguageEnum? language, UserClaims? user = null)
    {
        PostDTO postDetailDTO = new PostDTO();
        try
        {


            var Post = await _repository.GetByIdAsync(new GetGetPostDetailSpec(id, url, postType,language));
            if (Post == null)
            {
                return ServiceResponse<PostDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"İçerik bulunamadı!"));
            }

            postDetailDTO = PostDTO.FromObject(Post);

            if (!string.IsNullOrEmpty(url))
            {
                var translationTmp = postDetailDTO.Translations.Where(x => x.Url == url).FirstOrDefault();
                postDetailDTO.Url = url;
                postDetailDTO.PostTitle = translationTmp.PostTitle;
                postDetailDTO.PostSummary = translationTmp.PostSummary;
                postDetailDTO.PostContent = translationTmp.PostContent;
                postDetailDTO.LanguageCode = translationTmp.LanguageCode;
            }else if (language!=null )
            {
                var translationTmp = postDetailDTO.Translations.Where(x => x.LanguageCode==language).FirstOrDefault();
                postDetailDTO.Url = url;
                postDetailDTO.PostTitle = translationTmp.PostTitle;
                postDetailDTO.PostSummary = translationTmp.PostSummary;
                postDetailDTO.PostContent = translationTmp.PostContent;
                postDetailDTO.LanguageCode = translationTmp.LanguageCode;
            }

            if (postDetailDTO != null)
            {
                PostQueryParams postQueryParams = new PostQueryParams();
                //questionAnswerQueryParams.QuestionCode = "GSB36";// questionAnswerDetailDTO.ReferenceQuestionCodes;
                postQueryParams.Status = StatusEnum.Active;
                postQueryParams.PageSize = 10000;
                postQueryParams.Page = 1;

                Task<ServiceResponse<PagedResponse<PostDTO>>> serviceResponse = GetAllAsync(postQueryParams);
                List<PostDTO> posts = serviceResponse.Result.Data.Data.ToList().Where(x => x.PostType == postDetailDTO.PostType).ToList();

                //ReferenceQuestionCodes
                if (posts.Count > 0)
                {
                    postDetailDTO.SimilarPosts = posts.Where(x => x.Id != postDetailDTO.Id).Take(5).ToList();
                }
            }

        }
        catch (Exception ex)
        {

        }

        return ServiceResponse<PostDTO>.ForSuccess(postDetailDTO);
    }
    public async Task<ServiceResponse> UpdateHits(UpdatePostHitsDTO input)
    {
        var Post = await _repository.GetByIdAsync(new GetGetPostDetailSpec(input.Id, input.Url, input.PostType,null));

        if (Post != null)
        {
            Post.viewHit += input.ViewHit;
            Post.uniqueHit += input.UniqueHit;

            await _repository.UpdateAsync(Post);
        }
        return ServiceResponse.ForSuccess();
    }
    public async Task<ServiceResponse> AddPost(AddPostDTO input, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        Post PostTmp = new Post();
        if (System.String.IsNullOrEmpty(input.PostTitle))
        {
            return ServiceResponse<PostDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Post Title is missing!"));

        }
        var newPostId = new Guid();
        if (!input.PostId.HasValue)
        {
            var newPostInput = new Post
            {
                PostType = input.PostType,
                Image = input.Image,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user.Id,
                Deleted = false,
            };
            PostTmp = await _repository.AddAsync(newPostInput);
            newPostId = PostTmp.Id;
        }
        else
        {
            newPostId = input.PostId.Value;
        }
        if (System.String.IsNullOrEmpty(input.Url))
        {
            input.Url = input.LanguageCode.ToString().ToLower() + "/" + methods.convertTurkishToEnglishCharacters(input.PostTitle, 75);
        }
        var NewTranslationInput = new PostTranslation
        {
            PostId = newPostId,
            PostTitle = input.PostTitle,
            PostSummary = input.PostSummary,
            PostContent = input.PostContent,
            Url = input.Url,
            Ordering = input.Ordering,
            LanguageCode = input.LanguageCode,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = user.Id,
            Deleted = false,
        };


        var NewTranslation = await _repository.AddAsync(NewTranslationInput);

        var postDTO = PostDTO.FromObject(PostTmp);


        return ServiceResponse<PostDTO>.ForSuccess(postDTO);
    }
    public async Task<ServiceResponse> UpdatePost(UpdatePostDTO input, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (!user.Roles.Contains(Role.Admin))
        {
            throw new ForbiddenException($"Forbidden!");
        }

    
        if (System.String.IsNullOrEmpty(input.PostTitle))
        {
            return ServiceResponse<PostDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
            $"Post Title is missing!"));

        }
        var PostEntity = await _repository.GetByIdAsync(new GetGetPostDetailSpec(input.Id, null, null,null));
        if (PostEntity == null
            || PostEntity.Id == Guid.Empty)
        {
            throw new NotFoundException($"Not Found!"); ;
        }
        if(!PostEntity.Translations.Any(x=> x.LanguageCode == input.LanguageCode))
        {
            PostEntity.Translations.Add(new PostTranslation()
            {
                PostId = PostEntity.Id  ,
                PostTitle = input.PostTitle,
                PostSummary = input.PostSummary,
                PostContent = input.PostContent,
                Url = input.Url,
                Ordering = input.Ordering,
                LanguageCode = input.LanguageCode,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user.Id,
                Deleted = false,
            });
            await _repository.UpdateAsync(PostEntity);
        }
        else
        {
            PostEntity.Translations.Where(x => x.LanguageCode == input.LanguageCode).FirstOrDefault().PostTitle = input.PostTitle;
            PostEntity.Translations.Where(x => x.LanguageCode == input.LanguageCode).FirstOrDefault().PostSummary = input.PostSummary;
            PostEntity.Translations.Where(x => x.LanguageCode == input.LanguageCode).FirstOrDefault().PostContent = input.PostContent;

            PostEntity.Translations.Where(x => x.LanguageCode == input.LanguageCode).FirstOrDefault().UpdatedAt = DateTime.UtcNow;
            PostEntity.Translations.Where(x => x.LanguageCode == input.LanguageCode).FirstOrDefault().UpdatedBy = user.Id;
            PostEntity.Translations.Where(x => x.LanguageCode == input.LanguageCode).FirstOrDefault().Url = input.Url;
            PostEntity.Translations.Where(x => x.LanguageCode == input.LanguageCode).FirstOrDefault().Ordering = input.Ordering;
        }


        //var Translation = PostEntity.Translations.Where(x => x.Id == input.TranslationId);

        

        PostEntity.Image = input.Image;
        PostEntity.Status = input.Status;
        PostEntity.UpdatedBy = user.Id;
        PostEntity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(PostEntity);
        var postDTO = PostDTO.FromObject(PostEntity);

        return ServiceResponse<PostDTO>.ForSuccess(postDTO);
    }
}