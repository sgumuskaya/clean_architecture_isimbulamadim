using Azure.Core;
using ClosedXML.Excel;
using Core.Authorization;
using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.DTOs;
using Core.Entities;
using Core.Errors;
using Core.QueryParams;
using Core.Responses;
using Core.ServiceInterfaces;
using Core.Specifications;
using Core.Specifications.AccountSpecifications;
using Core.Specifications.DSEPSpecifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.Services.BookServices;
public class BookService : IBookService
{
    private readonly IRepository _repository;
    private readonly IConfiguration _configuration;
    public BookService(IRepository repository, IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }
    public async Task<ServiceResponse<PagedResponse<CountyDTO>>> GetAllCountiesAsync(CountyQueryParams queryParams)
    {
        var Books = await _repository.PageAsync(queryParams, new GetCountySpec(queryParams));
        return ServiceResponse<PagedResponse<CountyDTO>>.ForSuccess(CountyDTO.FromObject(Books));
    }
    public async Task<ServiceResponse<PagedResponse<BookDTO>>> GetAllBooksAsync(BookQueryParams queryParams)
    {
        var Books = await _repository.PageAsync(queryParams, new GetBookSpec(queryParams));
        return ServiceResponse<PagedResponse<BookDTO>>.ForSuccess(BookDTO.FromObject(Books));
    }
    public async Task<ServiceResponse<BookDetailDTO>> GetByIdAsync(Guid id, UserClaims? user = null)
    {
        BookDetailDTO bookDetailDTO = new BookDetailDTO();
        try
        {


            var Book = await _repository.GetByIdAsync(new GetBookByIdSpec(id));
            if (Book == null)
            {
                return ServiceResponse<BookDetailDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Book with ID {id} does not exist!"));
            }

            bookDetailDTO = BookDetailDTO.FromObject(Book);




        }
        catch (Exception ex)
        {

        }

        return ServiceResponse<BookDetailDTO>.ForSuccess(bookDetailDTO);
    }
    public async Task<ServiceResponse> SeedCountiesAsync()
    {
        var workbook = new XLWorkbook("c:\\temp\\counties.xlsx");
        // İlk sayfayı al
        var worksheet = workbook.Worksheets.Worksheet(1);

        int rowCount = worksheet.RowCount();
        int colCount = worksheet.ColumnCount();


        for (int row = 2; row <= rowCount; row++)
        {
            if (worksheet.Cell(row, 2).Value.ToString() != "")
            {
                County country = new County();
                country.CountyType = Core.Enums.CountyTypeEnum.Country;
                country.Deleted = false;
                var newCountry = await _repository.AddAsync(country);

                //TR
                CountyTranslation countyTranslation = new CountyTranslation();
                countyTranslation.CountyId=newCountry.Id;
                countyTranslation.LanguageCode = Core.Enums.LanguageEnum.TR;
                countyTranslation.Deleted = false;
                countyTranslation.CountyName = worksheet.Cell(row, 1).Value.ToString();

                var newCountryTranslation = await _repository.AddAsync(countyTranslation);


                //EN
                countyTranslation = new CountyTranslation();
                countyTranslation.CountyId = newCountry.Id;
                countyTranslation.LanguageCode = Core.Enums.LanguageEnum.EN;
                countyTranslation.Deleted = false;
                countyTranslation.CountyName = worksheet.Cell(row, 2).Value.ToString();

                newCountryTranslation = await _repository.AddAsync(countyTranslation);
            }
        }



        return ServiceResponse.ForSuccess();
    }

    public async Task<ServiceResponse<BookPageDTO>> UpdateBookPageTemplate(UpdateBookPageTemplateDTO input, IConfiguration _config, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (!user.Roles.Contains(Role.Admin))
        {
            //throw new ForbiddenException($"Forbidden!");
            return ServiceResponse<BookPageDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.Forbidden,
                    $"Forbidden!"));
        }

     
        var BookPageEntity = await _repository.GetByIdAsync(new GetBookPageByIdSpec(input.Id));
        if (BookPageEntity == null
            || BookPageEntity.Id == Guid.Empty)
        {

            return ServiceResponse<BookPageDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Not Found!"));
        }
        try
        {
            if (input.Image != null
                && input.Image.ToLower().StartsWith("data:"))
            {
                var match = Regex.Match(input.Image, @"data:image/(?<type>.+?);base64,(?<data>.+)");
                if (match.Success)
                {

                    var extension = match.Groups["type"].Value; // 'jpeg', 'png' vb.
                    var base64Data = match.Groups["data"].Value; // Saf base64 verisi
                                                                 // 3. Base64 string'i byte dizisine çevir
                    byte[] imageBytes = Convert.FromBase64String(base64Data);

                    // 4. Benzersiz bir dosya adı oluştur (GUID kullanımı en iyisidir)
                    string fileName = $"{Guid.NewGuid()}.{extension}";


                    var web_site_path = _config.GetValue<string>("web_site_path");
                    var images_path = _config.GetValue<string>("images_path");

                    // 5. Kayıt yolunu belirle (wwwroot/uploads klasörü)
                    // Klasör yoksa oluşturmayı unutma!
                    string uploadsFolder = Path.Combine(web_site_path + images_path + "templates", BookPageEntity.BookId.ToString());
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    // 6. Dosyayı diske yaz
                    System.IO.File.WriteAllBytes(filePath, imageBytes);

                    input.Image = images_path + "templates/"+ BookPageEntity.BookId.ToString()+"/" + fileName;
                }
                else
                {

                }
            }
        }
        catch (Exception ex)
        {

        }
        BookPageEntity.TextContentPosition = input.TextContentPosition;
        BookPageEntity.PageNumber = input.PageNumber;   
        BookPageEntity.Image = input.Image;
        BookPageEntity.Status = input.Status;
        if (input.Status == StatusEnum.Deleted)
        {
            BookPageEntity.Deleted = true;
        }
        BookPageEntity.UpdatedBy = user.Id;
        BookPageEntity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(BookPageEntity);
        var bookPageDTO = BookPageDTO.FromObject(BookPageEntity);

        return ServiceResponse<BookPageDTO>.ForSuccess(bookPageDTO);
    }
    public async Task<ServiceResponse<BookPageDTO>> InsertBookPageTemplate(InsertBookPageTemplateDTO input, IConfiguration _config, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (!user.Roles.Contains(Role.Admin))
        {
            //throw new ForbiddenException($"Forbidden!");
            return ServiceResponse<BookPageDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.Forbidden,
                    $"Forbidden!"));
        }


        var BookEntity = await _repository.GetByIdAsync(new GetBookByIdSpec(input.BookId));
        if (BookEntity == null
            || BookEntity.Id == Guid.Empty)
        {

            return ServiceResponse<BookPageDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Not Found!"));
        }
        try
        {
            if (input.Image != null
                && input.Image.ToLower().StartsWith("data:"))
            {
                var match = Regex.Match(input.Image, @"data:image/(?<type>.+?);base64,(?<data>.+)");
                if (match.Success)
                {

                    var extension = match.Groups["type"].Value; // 'jpeg', 'png' vb.
                    var base64Data = match.Groups["data"].Value; // Saf base64 verisi
                                                                 // 3. Base64 string'i byte dizisine çevir
                    byte[] imageBytes = Convert.FromBase64String(base64Data);

                    // 4. Benzersiz bir dosya adı oluştur (GUID kullanımı en iyisidir)
                    string fileName = $"{Guid.NewGuid()}.{extension}";


                    var web_site_path = _config.GetValue<string>("web_site_path");
                    var images_path = _config.GetValue<string>("images_path");

                    // 5. Kayıt yolunu belirle (wwwroot/uploads klasörü)
                    // Klasör yoksa oluşturmayı unutma!
                    string uploadsFolder = Path.Combine(web_site_path + images_path + "templates", input.BookId.ToString());
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    // 6. Dosyayı diske yaz
                    System.IO.File.WriteAllBytes(filePath, imageBytes);

                    input.Image = images_path + "templates/" + input.BookId.ToString() + "/" + fileName;
                }
                else
                {

                }
            }
        }
        catch (Exception ex)
        {

        }

        BookPage NewBookPage = new BookPage();

        NewBookPage.BookId = input.BookId;
        NewBookPage.TextContentPosition = input.TextContentPosition;
        NewBookPage.PageNumber = input.PageNumber;
        NewBookPage.Image = input.Image;
        NewBookPage.Status = StatusEnum.Active;
        NewBookPage.TextContent = "";
        NewBookPage.IpAddress = "";
        NewBookPage.Deleted = false;

        await _repository.AddAsync(NewBookPage);
        var bookPageDTO = BookPageDTO.FromObject(NewBookPage);

        return ServiceResponse<BookPageDTO>.ForSuccess(bookPageDTO);
    }

    public async Task<ServiceResponse<BookDTO>> UpdateBookCoverPageTemplate(UpdateBookCoverPageTemplateDTO input, IConfiguration _config, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (!user.Roles.Contains(Role.Admin))
        {
            //throw new ForbiddenException($"Forbidden!");
            return ServiceResponse<BookDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.Forbidden,
                    $"Forbidden!"));
        }


        var BookEntity = await _repository.GetByIdAsync(new GetBookByIdSpec(input.BookId));
        if (BookEntity == null
            || BookEntity.Id == Guid.Empty)
        {

            return ServiceResponse<BookDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Not Found!"));
        }



        try
        {
            if (input.Image != null
                && input.Image.ToLower().StartsWith("data:"))
            {
                var match = Regex.Match(input.Image, @"data:image/(?<type>.+?);base64,(?<data>.+)");
                if (match.Success)
                {

                    var extension = match.Groups["type"].Value; // 'jpeg', 'png' vb.
                    var base64Data = match.Groups["data"].Value; // Saf base64 verisi
                                                                 // 3. Base64 string'i byte dizisine çevir
                    byte[] imageBytes = Convert.FromBase64String(base64Data);

                    // 4. Benzersiz bir dosya adı oluştur (GUID kullanımı en iyisidir)
                    string fileName = $"{Guid.NewGuid()}.{extension}";


                    var web_site_path = _config.GetValue<string>("web_site_path");
                    var images_path = _config.GetValue<string>("images_path");

                    // 5. Kayıt yolunu belirle (wwwroot/uploads klasörü)
                    // Klasör yoksa oluşturmayı unutma!
                    string uploadsFolder = Path.Combine(web_site_path + images_path + "templates", BookEntity.Id.ToString());
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    // 6. Dosyayı diske yaz
                    System.IO.File.WriteAllBytes(filePath, imageBytes);

                    input.Image = images_path + "templates/" + BookEntity.Id.ToString() + "/" + fileName;
                }
                else
                {

                }
            }
        }
        catch (Exception ex)
        {

        }


        BookEntity.AuthorNamePosition = input.AuthorNamePosition;
        BookEntity.BookTitlePosition = input.BookTitlePosition;
        BookEntity.Guid = input.Image;
        BookEntity.Status = input.Status;
        BookEntity.UpdatedBy = user.Id;
        BookEntity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(BookEntity);
        var bookDTO = BookDTO.FromObject(BookEntity);

        return ServiceResponse<BookDTO>.ForSuccess(bookDTO);
    }
    public async Task<ServiceResponse<BookPageDTO>> GetBookPageByIdAsync(Guid id, UserClaims? user = null)
    {
        BookPageDTO bookPageDTO = new BookPageDTO();
        try
        {


            var BookPage = await _repository.GetByIdAsync(new GetBookPageByIdSpec(id));
            if (BookPage == null)
            {
                return ServiceResponse<BookPageDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Book Page with ID {id} does not exist!"));
            }

            bookPageDTO = BookPageDTO.FromObject(BookPage);




        }
        catch (Exception ex)
        {

        }

        return ServiceResponse<BookPageDTO>.ForSuccess(bookPageDTO);
    }
    public async Task<ServiceResponse<BookDetailDTO>> UpdateBookTemplate(UpdateBookDTO input, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (!user.Roles.Contains(Role.Admin))
        {
            //throw new ForbiddenException($"Forbidden!");
            return ServiceResponse<BookDetailDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.Forbidden,
                    $"Forbidden!"));
        }


        var BookEntity = await _repository.GetByIdAsync(new GetBookByIdSpec(input.Id));
        if (BookEntity == null
            || BookEntity.Id == Guid.Empty)
        {

            return ServiceResponse<BookDetailDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Not Found!"));
        }
        BookEntity.BookTitle = input.BookTitle;
        BookEntity.BookDesc = input.BookDesc;
        BookEntity.AuthorName = input.AuthorName;
        BookEntity.Status = input.Status;

        if (input.Status == StatusEnum.Deleted)
        {
            BookEntity.Deleted = true;
        }
        else
        {
            BookEntity.Deleted = false;
        }
        BookEntity.UpdatedBy = user.Id;
        BookEntity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(BookEntity);
        var bookDTO = BookDetailDTO.FromObject(BookEntity);

        return ServiceResponse<BookDetailDTO>.ForSuccess(bookDTO);
    }

    public async Task<ServiceResponse<BookDTO>> InsertBookTemplate(AddBookDTO input, IConfiguration _config, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (!user.Roles.Contains(Role.Admin))
        {
            //throw new ForbiddenException($"Forbidden!");
            return ServiceResponse<BookDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.Forbidden,
                    $"Forbidden!"));
        }


        

        Book NewBook = new Book();

        NewBook.AuthorName = input.AuthorName;
        NewBook.BookTitle = input.BookTitle;
        NewBook.BookDesc = input.BookDesc;
        NewBook.BookType = input.BookType;
        NewBook.BookVersionType = input.BookVersionType;
        
        NewBook.Status = input.Status;
        NewBook.IpAddress = "";
        NewBook.Deleted = false;

        await _repository.AddAsync(NewBook);
        var bookDTO = BookDTO.FromObject(NewBook);

        return ServiceResponse<BookDTO>.ForSuccess(bookDTO);
    }
    public async Task<ServiceResponse> UpdateAssets(UpdateAssetsContainerDTO input, IConfiguration _config, UserClaims userInput = null)
    {
        return ServiceResponse.ForSuccess();
    }
    public async Task<ServiceResponse<AssetDTO>> AddAsset(AddAssetDTO input, IConfiguration _config, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (!user.Roles.Contains(Role.Admin))
        {
            //throw new ForbiddenException($"Forbidden!");
            return ServiceResponse<AssetDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.Forbidden,
                    $"Forbidden!"));
        }


        Asset NewAsset = new Asset();

        NewAsset.AssetTitle= input.AssetTitle;
        NewAsset.BookId = input.BookId;
        NewAsset.AssetGuid= input.AssetGuid;
        NewAsset.CategoryId=input.CategoryId;
        if(input.ClassRoomId!=null)
            NewAsset.ClassRoomId=(Guid)input.ClassRoomId;
        NewAsset.Deleted = false;
        NewAsset.IpAddress = input.IpAddress;


        await _repository.AddAsync(NewAsset);
        var assetDTO = AssetDTO.FromObject(NewAsset);

        return ServiceResponse<AssetDTO>.ForSuccess(assetDTO);
    }
    public async Task<ServiceResponse<AssetDTO>> DeleteAsset(DeleteAssetDTO input, IConfiguration _config, UserClaims userInput = null)
    {
        Methods methods = new Methods();
        var user = await _repository.GetByIdAsync(new GetUserByEmailSpec(userInput.Email));

        if (!user.Roles.Contains(Role.Admin))
        {
            //throw new ForbiddenException($"Forbidden!");
            return ServiceResponse<AssetDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.Forbidden,
                    $"Forbidden!"));
        }

        var AssetEntity = await _repository.GetByIdAsync(new GetAssetByIdSpec(input.Id));
        if (AssetEntity == null) { 
            return ServiceResponse<AssetDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Not Found!"));
        }
        AssetEntity.Deleted= true;
        await _repository.UpdateAsync(AssetEntity);


        var assetDTO = AssetDTO.FromObject(AssetEntity);

        return ServiceResponse<AssetDTO>.ForSuccess(assetDTO);
    }
    public async Task<ServiceResponse<PagedResponse<AssetDTO>>> GetAssetsAsync(AssetQueryParams queryParams)
    {
        var Assets = await _repository.PageAsync(queryParams, new GetAssetSpec(queryParams));
        return ServiceResponse<PagedResponse<AssetDTO>>.ForSuccess(AssetDTO.FromObject(Assets));
    }
}