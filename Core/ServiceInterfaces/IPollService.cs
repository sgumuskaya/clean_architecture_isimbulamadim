using Core.Authorization;
using Core.BaseEntities;
using Core.DTOs;
using Core.QueryParams;
using Core.Responses;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ServiceInterfaces;

public interface IPollService
{
    Task<ServiceResponse> AddPoll(AddPollDTO input, UserClaims userInput);
    Task<ServiceResponse> UpdatePoll(UpdatePollDTO input, UserClaims userInput);
    Task<ServiceResponse<PagedResponse<PollDTO>>> GetPollsAsync(PollQueryParams queryParams);
    Task<ServiceResponse<PollDTO>> GetPollDetailAsync(Guid id, UserClaims? user = null);
    Task<ServiceResponse> AddPollVote(AddPollVoteDTO input, UserClaims userInput);
}
