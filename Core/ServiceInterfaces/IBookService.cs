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
public interface IBookService
{
    Task<ServiceResponse<PagedResponse<BookDTO>>> GetAllBooksAsync(BookQueryParams queryParams);
    Task<ServiceResponse<PagedResponse<CountyDTO>>> GetAllCountiesAsync(CountyQueryParams queryParams);
    Task<ServiceResponse<BookDetailDTO>> GetByIdAsync(Guid id, UserClaims? user = null);
    Task<ServiceResponse> SeedCountiesAsync();
    Task<ServiceResponse<BookPageDTO>> UpdateBookPageTemplate(UpdateBookPageTemplateDTO input, IConfiguration _config, UserClaims? user = null);
    Task<ServiceResponse<BookDTO>> UpdateBookCoverPageTemplate(UpdateBookCoverPageTemplateDTO input, IConfiguration _config, UserClaims? user = null);
    Task<ServiceResponse<BookPageDTO>> GetBookPageByIdAsync(Guid id, UserClaims? user = null);
    Task<ServiceResponse<BookDetailDTO>> UpdateBookTemplate(UpdateBookDTO input, UserClaims? user = null);
    Task<ServiceResponse<BookPageDTO>> InsertBookPageTemplate(InsertBookPageTemplateDTO input, IConfiguration _config, UserClaims? user = null);
    Task<ServiceResponse<BookDTO>> InsertBookTemplate(AddBookDTO input, IConfiguration _config, UserClaims? user = null);
    Task<ServiceResponse<AssetDTO>> AddAsset(AddAssetDTO input, IConfiguration _config, UserClaims? user = null);
    Task<ServiceResponse<AssetDTO>> DeleteAsset(DeleteAssetDTO input, IConfiguration _config, UserClaims? user = null);
    Task<ServiceResponse<PagedResponse<AssetDTO>>> GetAssetsAsync(AssetQueryParams queryParams);
    Task<ServiceResponse> UpdateAssets(UpdateAssetsContainerDTO input, IConfiguration _config, UserClaims? user = null);
}