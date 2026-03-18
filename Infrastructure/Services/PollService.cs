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

public class PollService : IPollService
{
    private readonly IRepository _repository;
    public PollService(IRepository repository)
    {
        _repository = repository;
    }


    public async Task<ServiceResponse> AddPoll(AddPollDTO input, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (user == null)
        {
            return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Bu işlem için yetkiniz yok! Lütfen tekrar giriş yapınız."));
        }
        if (user == null || !user.Roles.Contains(Role.Admin))
        {
            input.Status = StatusEnum.WaitingApproval;
        }

        if (String.IsNullOrEmpty(input.QuestionTitle))
        {
            return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Lütfen anketiniz için bir başlık giriniz!"));

        }
        if (String.IsNullOrEmpty(input.QuestionContent))
        {
            return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                     $"Lütfen anketiniz için bir açıklama giriniz!"));
        }
        if(input.PollOptions == null || input.PollOptions.Count < 2)
        {
            return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                     $"Lütfen anketiniz için en az 2 seçenek giriniz!"));
        }

        var NewPollInput = new Poll
        {
            QuestionTitle = input.QuestionTitle,
            QuestionContent = input.QuestionContent,
            Status = input.Status,
            UserId = user?.Id,
            CreatedBy=user.Id
        };
        var NewPoll = await _repository.AddAsync(NewPollInput);

        if (NewPoll != null)
        {
            foreach (var option in input.PollOptions)
            {
                var newOption = new PollOption
                {
                    Text = option.Text,
                    NameId=option.NameId,
                    PollId = NewPoll.Id,
                    Status = input.Status,
                    UserId = user?.Id,
                    CreatedBy = user.Id
                };
                await _repository.AddAsync(newOption);
            }
        }

        var pollDTO = PollDTO.FromObject(NewPoll);
        return ServiceResponse<PollDTO>.ForSuccess(pollDTO);
    }
    public async Task<ServiceResponse> UpdatePoll(UpdatePollDTO input, UserClaims userInput)
    {
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (user == null)
        {
            return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Bu işlem için yetkiniz yok! Lütfen tekrar giriş yapınız."));
        }
        if (user == null || !user.Roles.Contains(Role.Admin))
        {
            input.Status = StatusEnum.WaitingApproval;
        }

        if (String.IsNullOrEmpty(input.QuestionTitle))
        {
            return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Lütfen anketiniz için bir başlık giriniz!"));

        }
        if (String.IsNullOrEmpty(input.QuestionContent))
        {
            return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                     $"Lütfen anketiniz için bir açıklama giriniz!"));
        }
        if (input.PollOptions == null || input.PollOptions.Count < 2)
        {
            return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                     $"Lütfen anketiniz için en az 2 seçenek giriniz!"));
        }

        var Poll = await _repository.GetByIdAsync(new GetPollDetailSpec(input.Id));
        if (Poll == null)
        {
            return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Anket bulunamadı!"));
        }
        if (!user.Roles.Contains(Role.Admin)
            && user.Id != Poll.UserId)
        {
            return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                   $"Bu işlem için yetkiniz yok! Başkasının anketini düzenleyemezsiniz. Lütfen tekrar giriş yapın."));
        }
        if (!user.Roles.Contains(Role.Admin))
        {
            input.Status = StatusEnum.WaitingApproval;
        }

        Poll.QuestionTitle = input.QuestionTitle;
        Poll.QuestionContent = input.QuestionContent;
        if(input.PollOptions != null && input.PollOptions.Count >= 2)
        {
            foreach (var option in Poll.PollOptions)
            {
                option.Status = StatusEnum.Deleted;
                await _repository.UpdateAsync(option);
            }
            foreach (var option in input.PollOptions)
            {
                var newOption = new PollOption
                {
                    Text = option.Text,
                    PollId = Poll.Id,
                    Status = input.Status,
                    UserId = user?.Id
                };
                await _repository.AddAsync(newOption);
            }
        }
        Poll.Status = input.Status;
        Poll.UpdatedAt = DateTime.UtcNow;
        Poll.UpdatedBy = user.Id;

        await _repository.UpdateAsync(Poll);

        return ServiceResponse.ForSuccess();
    }
    public async Task<ServiceResponse<PagedResponse<PollDTO>>> GetPollsAsync(PollQueryParams queryParams)
    {
        var Polls = await _repository.PageAsync(queryParams, new GetPollsSpec(queryParams));
        return ServiceResponse<PagedResponse<PollDTO>>.ForSuccess(PollDTO.FromObject(Polls));
    }
    public async Task<ServiceResponse<PollDTO>> GetPollDetailAsync(Guid id, UserClaims? user = null)
    {
        PollDTO famousPersonDTO = new PollDTO();
        try
        {


            var Poll = await _repository.GetByIdAsync(new GetPollDetailSpec(id));
            if (Poll == null)
            {
                return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Yorum bulunamadı!"));
            }

            famousPersonDTO = PollDTO.FromObject(Poll);


        }
        catch (Exception ex)
        {

        }

        return ServiceResponse<PollDTO>.ForSuccess(famousPersonDTO);
    }
    public async Task<ServiceResponse> AddPollVote(AddPollVoteDTO input, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));
        Guid UserId = user != null ? user.Id : Guid.Empty;
        //if (user == null)
        //{
        //    return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
        //            $"Bu işlem için yetkiniz yok! Lütfen tekrar giriş yapınız."));
        //}
        if (user == null || !user.Roles.Contains(Role.Admin))
        {
            input.Status = StatusEnum.WaitingApproval;
        }

        
        if (input.Selections == null || input.Selections.Count < 1)
        {
            return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                     $"Lütfen en az 1 seçenek işaretleyiniz!"));
        }
        List<VoteSelection> selections = new List<VoteSelection>();
        foreach(var selection in input.Selections)
        {
            var pollOption = await _repository.GetByIdAsync<PollOption>(selection);
            if (pollOption == null)
            {
                return ServiceResponse<PollDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                     $"Seçenek bulunamadı!"));
            }

            var VoteSelection = new VoteSelection();
            VoteSelection.PollOptionId = selection;
            VoteSelection.Status = StatusEnum.Active;
            VoteSelection.IpAddress = input.IpAddress;
            if(user != null)
            {
                VoteSelection.UserId = user.Id;
                VoteSelection.CreatedBy = user.Id;
            }

            selections.Add(VoteSelection);

            //Update Vote Count
            pollOption.VoteCount++;
            await _repository.UpdateAsync(pollOption);
            //Update Vote Count
        }
        var NewPollVoteInput = new Vote
        {
            Comment = input.Comment,
            Selections = selections,
            PollId = input.PollId,
            Status = input.Status,
            IpAddress=input.IpAddress,
            
        };
        if(user != null)
        {
            NewPollVoteInput.UserId = user.Id;
            NewPollVoteInput.CreatedBy = user.Id;
        }
        var Vote = await _repository.AddAsync(NewPollVoteInput);

        //Update Poll Total Vote Count
        var Poll = await _repository.GetByIdAsync(new GetPollDetailSpec(input.PollId));
        Poll.TotalVoteCount = Poll.PollOptions.Sum(po => po.VoteCount);
        await _repository.UpdateAsync(Poll);
        //Update Poll Total Vote Count


        var voteDTO = VoteDTO.FromObject(Vote);
        return ServiceResponse<VoteDTO>.ForSuccess(voteDTO);
    }
}
