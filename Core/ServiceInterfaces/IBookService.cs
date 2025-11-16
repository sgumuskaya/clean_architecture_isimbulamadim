using Core.Authorization;
using Core.BaseEntities;
using Core.DTOs;
using Core.QueryParams;
using Core.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ServiceInterfaces;
public interface IBookService
{
    Task<ServiceResponse<PagedResponse<BookDTO>>> GetAllBooksAsync(BookQueryParams queryParams);
    Task<ServiceResponse<PagedResponse<CountyDTO>>> GetAllCountiesAsync(CountyQueryParams queryParams);
    Task<ServiceResponse<BookDetailDTO>> GetByIdAsync(Guid id, UserClaims? user = null);
    Task<ServiceResponse> SeedCountiesAsync();
}