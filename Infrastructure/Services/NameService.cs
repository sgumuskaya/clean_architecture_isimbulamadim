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

public class NameService : INameService
{
    private readonly IRepository _repository;
    public NameService(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServiceResponse> AddName(AddNameDTO input, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if(user==null
            || !user.Roles.Contains(Role.Admin))
        {
            return ServiceResponse<NameDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Bu işlem için yetkiniz yok!"));
        }

        Post PostTmp = new Post();
        if (System.String.IsNullOrEmpty(input.NameTitle))
        {
            return ServiceResponse<NameDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Name Title is missing!"));

        }
        var UrlTmp = methods.GenerateUrl(input.Url);
        if (String.IsNullOrEmpty(UrlTmp))
        {
            UrlTmp = methods.GenerateUrl(input.NameTitle);
        }
        
        var NewNameInput = new Name
        {
            NameTitle = input.NameTitle,
            NameDesc = input.NameDesc,
            ShortDesc = input.ShortDesc,    
            LikeCount = 0,  
            DislikeCount = 0,   
            CommentCount = 0,   
            FavoriteCount = 0,  
            Genders = input.Genders,
            Origins = input.Origins,
            Keywords = input.Keywords,
            Status = input.Status,
            Url = UrlTmp,
            CreatedBy = user.Id
        };


        var NewName = await _repository.AddAsync(NewNameInput);
        var nameDTO = NameDTO.FromObject(NewName);
        return ServiceResponse<NameDTO>.ForSuccess(nameDTO);
    }
    public async Task<ServiceResponse<NameDetailDTO>> GetDetailAsync(Guid? id, string? url, UserClaims? user = null)
    {
        NameDetailDTO nameDetailDTO = new NameDetailDTO();
        try
        {


            var Name = await _repository.GetByIdAsync(new GetGetNameDetailSpec(id, url));
            if (Name == null)
            {
                return ServiceResponse<NameDetailDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"İsim bulunamadı!"));
            }

            nameDetailDTO = NameDetailDTO.FromObject(Name);


        }
        catch (Exception ex)
        {

        }

        return ServiceResponse<NameDetailDTO>.ForSuccess(nameDetailDTO);
    }
    public async Task<ServiceResponse<PagedResponse<NameDTO>>> GetAllAsync(NameQueryParams queryParams)
    {
        var Names = await _repository.PageAsync(queryParams, new GetNamesSpec(queryParams));
        return ServiceResponse<PagedResponse<NameDTO>>.ForSuccess(NameDTO.FromObject(Names));
    }
    public async Task<ServiceResponse> UpdateViewCounts(UpdateNameViewCountsDTO input)
    {
        var Name = await _repository.GetByIdAsync(new GetGetNameDetailSpec(input.Id, input.Url));

        if (Name != null)
        {
            if (input.ViewCount < 0) input.ViewCount = 0; if (input.ViewCount > 1) input.ViewCount = 1;
            if (input.UniqueViewCount < 0) input.UniqueViewCount = 0; if (input.UniqueViewCount > 1) input.UniqueViewCount = 1;
            Name.ViewCount += input.ViewCount;
            Name.UniqueViewCount += input.UniqueViewCount;

            await _repository.UpdateAsync(Name);
        }
        return ServiceResponse.ForSuccess();
    }
    public async Task<ServiceResponse<NameDTO>> UpdateName(UpdateNameDTO input, UserClaims userInput)
    {
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (user == null
            || !user.Roles.Contains(Role.Admin))
        {
            return ServiceResponse<NameDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Bu işlem için yetkiniz yok!"));
        }

        var Name = await _repository.GetByIdAsync(new GetGetNameDetailSpec(input.Id, null));

        if (Name != null)
        {
            Name.NameTitle = input.NameTitle;
            Name.NameDesc = input.NameDesc;
            Name.ShortDesc = input.ShortDesc;
            Name.Url = input.Url;
            Name.Keywords = input.Keywords;
            Name.Origins = input.Origins;
            Name.Genders = input.Genders;
            Name.Status = input.Status;
            Name.UpdatedAt = DateTime.UtcNow;
            Name.UpdatedBy = user.Id; 

            await _repository.UpdateAsync(Name);
        }
        else
        {
            return ServiceResponse<NameDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"İsim bulunamadı!"));
        }
        var nameDTO = NameDTO.FromObject(Name);
        return ServiceResponse<NameDTO>.ForSuccess(nameDTO);
    }
    public async Task<ServiceResponse> AddFamousPerson(AddFamousPersonDTO input, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (user == null)
        {
            return ServiceResponse<NameDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Bu işlem için yetkiniz yok!"));
        }
        if (!user.Roles.Contains(Role.Admin))
        {
            input.Status = StatusEnum.WaitingApproval;
        }

 
        if (System.String.IsNullOrEmpty(input.PersonName))
        {
            return ServiceResponse<NameDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Name is missing!"));

        }
        if(input.NameId == Guid.Empty)
        {
            return ServiceResponse<NameDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"NameId is missing!"));
        }
        var Name = await _repository.GetByIdAsync(new GetGetNameDetailSpec(input.NameId, null));
        if(Name == null)
        {
            return ServiceResponse<NameDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Name not found!"));
        }

       var NewFamousPersonInput = new FamousPerson
        {
            PersonName = input.PersonName,
            Description = input.Description,
            Image = input.Image,
            NameId = input.NameId,
            Status = input.Status,
            CreatedBy = user.Id
        };


        var NewFamousPerson = await _repository.AddAsync(NewFamousPersonInput);
        var famousPersonDTO = FamousPersonDTO.FromObject(NewFamousPerson);
        return ServiceResponse<FamousPersonDTO>.ForSuccess(famousPersonDTO);
    }
    public async Task<ServiceResponse> UpdateFamousPerson(UpdateFamousPersonDTO input, UserClaims userInput)
    {
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (user == null
            || !user.Roles.Contains(Role.Admin))
        {
            return ServiceResponse<NameDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Bu işlem için yetkiniz yok!"));
        }

        var Name = await _repository.GetByIdAsync(new GetGetNameDetailSpec(input.NameId, null));

        if (Name == null)
        {
            return ServiceResponse<NameDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"İsim bulunamadı!"));
        }
        var FamousPerson = await _repository.GetByIdAsync(new GetFamousPersonDetailSpec(input.Id));
        if (FamousPerson == null)
        {
            return ServiceResponse<FamousPersonDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Ünlü kişi bulunamadı!"));
        }

        FamousPerson.PersonName = input.PersonName;
        FamousPerson.Description = input.Description;
        FamousPerson.Image = input.Image;
        FamousPerson.NameId = input.NameId;
        FamousPerson.Status = input.Status;
        FamousPerson.UpdatedAt = DateTime.UtcNow;
        FamousPerson.UpdatedBy = user.Id;

        await _repository.UpdateAsync(FamousPerson);
        
        return ServiceResponse.ForSuccess();
    }
    public async Task<ServiceResponse<PagedResponse<FamousPersonDTO>>> GetFamousPersonsAsync(FamousPersonQueryParams queryParams)
    {
        var FamousPersons = await _repository.PageAsync(queryParams, new GetFamousPersonsSpec(queryParams));
        return ServiceResponse<PagedResponse<FamousPersonDTO>>.ForSuccess(FamousPersonDTO.FromObject(FamousPersons));
    }
    public async Task<ServiceResponse<FamousPersonDTO>> GetFamousPersonDetailAsync(Guid id, UserClaims? user = null)
    {
        FamousPersonDTO famousPersonDTO = new FamousPersonDTO();
        try
        {


            var FamousPerson = await _repository.GetByIdAsync(new GetFamousPersonDetailSpec(id));
            if (FamousPerson == null)
            {
                return ServiceResponse<FamousPersonDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Ünlü kişi bilgisi bulunamadı!"));
            }

            famousPersonDTO = FamousPersonDTO.FromObject(FamousPerson);


        }
        catch (Exception ex)
        {

        }

        return ServiceResponse<FamousPersonDTO>.ForSuccess(famousPersonDTO);
    }
}
