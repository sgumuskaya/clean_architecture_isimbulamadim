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

public interface IContactService
{
    Task<ServiceResponse<ContactDTO>> AddContact(AddContactDTO input, UserClaims? user = null);
    Task<ServiceResponse<PagedResponse<ContactDTO>>> GetAllAsync(ContactQueryParams queryParams);
    Task<ServiceResponse<ContactDTO>> GetDetailAsync(Guid id, UserClaims? user = null);
    Task<ServiceResponse<ContactDTO>> UpdateReadStatus(UpdateContactReadStatusDTO input, UserClaims? user = null);
    Task<ServiceResponse<ContactDTO>> UpdateContact(UpdateContactDTO input, UserClaims? user = null);
    Task<ServiceResponse<string>> ExcelAllAsync(ContactQueryParams queryParams, IConfiguration _config);
}
