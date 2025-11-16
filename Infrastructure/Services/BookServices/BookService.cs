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
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.BookServices;
public class BookService : IBookService
{
    private readonly IRepository _repository;

    public BookService(IRepository repository)
    {
        _repository = repository;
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
        var workbook = new XLWorkbook("c:\\kidory\\counties.xlsx");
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


}