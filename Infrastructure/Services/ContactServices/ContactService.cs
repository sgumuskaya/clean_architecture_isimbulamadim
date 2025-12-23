using Azure.Core;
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
//using DocumentFormat.OpenXml.Spreadsheet;
using ExcelLibrary.SpreadSheet;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IContactServices;
public class ContactService : IContactService
{
    private readonly IRepository _repository;
    private readonly IConfiguration _configuration;
    public ContactService(IRepository repository, IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }
    public async Task<ServiceResponse<PagedResponse<ContactDTO>>> GetAllAsync(ContactQueryParams queryParams)
    {
        var Contacts = await _repository.PageAsync(queryParams, new GetContactSpec(queryParams));
        return ServiceResponse<PagedResponse<ContactDTO>>.ForSuccess(ContactDTO.FromObject(Contacts));
    }
    public async Task<ServiceResponse<ContactDTO>> GetDetailAsync(Guid id, UserClaims? user = null)
    {
        ContactDTO contactDetailDTO = new ContactDTO();
        try
        {


            var Contact = await _repository.GetByIdAsync(new GetContactDetailSpec(id));
            if (Contact == null)
            {
                return ServiceResponse<ContactDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"İçerik bulunamadı!"));
            }

            contactDetailDTO = ContactDTO.FromObject(Contact);



        }
        catch (Exception ex)
        {

        }

        return ServiceResponse<ContactDTO>.ForSuccess(contactDetailDTO);
    }

    public async Task<ServiceResponse<ContactDTO>> UpdateReadStatus(UpdateContactReadStatusDTO input, UserClaims? user = null)
    {
        ContactDTO contactDetailDTO = new ContactDTO();
        try
        {


            var Contact = await _repository.GetByIdAsync(new GetContactDetailSpec(input.Id));
            if (Contact == null)
            {
                return ServiceResponse<ContactDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"İçerik bulunamadı!"));
            }
            Contact.ContactStatus = input.ContactStatus;
            await _repository.UpdateAsync(Contact);
            contactDetailDTO = ContactDTO.FromObject(Contact);



        }
        catch (Exception ex)
        {

        }

        return ServiceResponse<ContactDTO>.ForSuccess(contactDetailDTO);
    }
    public async Task<ServiceResponse<ContactDTO>> AddContact(AddContactDTO input, UserClaims? user = null)
    {
        ContactDTO contactDetailDTO = new ContactDTO();
        try
        {


            Methods methods = new Methods();
            switch (input.ContactType)
            {
                case ContactTypeEnum.ContactForm:
                    {
                        if (input.Name == "")
                        {
                            return ServiceResponse<ContactDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Please enter your name on the form."));
                           

                        }
                        if (input.Email == "" || !methods.IsValidEmail(input.Email))
                        {
                            return ServiceResponse<ContactDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Please enter your email on the form."));
 
                        }
                        if (input.Message == "")
                        {
                            return ServiceResponse<ContactDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"Please enter your message."));
              
                        }
                        input.Message = input.Message.Replace("\n", "<br/>");
                        break;
                    }

            }


            var newContactInput = new Contact
            {
                Name = input.Name,
                Email = input.Email,
                Subject = input.Subject,
                Message = input.Message,
                CountyId = input.CountyId,
                //InstitutionId = input.InstitutionId,
                //AgeRange = input.AgeRange,
                AgeRange="",
                ContactType = input.ContactType,
                Status = StatusEnum.Active,
                ContactStatus = ContactStatusEnum.NotRead,
                CreatedAt = DateTime.UtcNow,
                EditorNote = "",
                //CreatedBy = user.Id,
                IpAddress = input.IpAddress,
            };
            var newRecord = await _repository.AddAsync(newContactInput);
            var newId = newRecord.Id;

            var webSiteUrl = _configuration.GetValue<string>("web_site_url");
            switch (input.ContactType)
            {
                case ContactTypeEnum.ContactForm:
                    {
                        //*** Send email
                        var enUs = new CultureInfo("en-US");
                        string mailSubject = "Kidory New Message - " + DateTime.Now.ToString("d MMMM yyyy H:mm", enUs);

                        //string webSiteUrl = "https://beta.genclikbilgilendirmeservisi.com";
                        string mailTo = _configuration.GetValue<string>("mail_editor").ToString();
                        //string urlTmp = input.WebSiteUrl + "/Content/EmailTemplateNewEditor?param1=" + newUserRecord.Id;
                        //string mailBody = Methods.getHtmlFromUrlStatic(urlTmp);
                        string mailBody = "<strong>Name:</strong> " + newContactInput.Name + "<br/><br/>";
                        mailBody += "<strong>Email:</strong> " + newContactInput.Email + "<br/><br/>";
                        mailBody += "<strong>Subject:</strong> " + newContactInput.Subject + "<br/><br/>";
                        mailBody += "<strong>Message:</strong> " + newContactInput.Message + "<br/><br/>";
                        Methods.sendMail(mailTo, mailSubject, mailBody, "", "", _configuration);
                        //*** Send email
                        break;
                    }

            }



        }
        catch (Exception ex)
        {

        }

        return ServiceResponse<ContactDTO>.ForSuccess(contactDetailDTO);
    }
    public async Task<ServiceResponse<ContactDTO>> UpdateContact(UpdateContactDTO input, UserClaims? user = null)
    {
        ContactDTO contactDetailDTO = new ContactDTO();
        try
        {


            var Contact = await _repository.GetByIdAsync(new GetContactDetailSpec(input.Id));
            if (Contact == null)
            {
                return ServiceResponse<ContactDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"İçerik bulunamadı!"));
            }
            Contact.ContactStatus = input.ContactStatus;
            Contact.EditorNote = input.EditorNote;
            Contact.Status = input.Status;
            Contact.UpdatedAt = DateTime.Now;
            await _repository.UpdateAsync(Contact);
            contactDetailDTO = ContactDTO.FromObject(Contact);



        }
        catch (Exception ex)
        {

        }

        return ServiceResponse<ContactDTO>.ForSuccess(contactDetailDTO);
    }
    public async Task<ServiceResponse<string>> ExcelAllAsync(ContactQueryParams queryParams, IConfiguration _config)
    {
        string returnMessage = "";
        var Contacts = await _repository.PageAsync(queryParams, new GetContactSpec(queryParams));

        Methods methods = new Methods();

        string fileName = "contact_" + methods.sha256(System.DateTime.Now.ToString()) + ".xls";

        //switch (queryParams.ContactType)
        //{
        //    case Core.Enums.ContactTypeEnum.NewQuestionForm:
        //        {
        //            fileName = "gensen_sor_geri_bildirim_" + methods.sha256(System.DateTime.Now.ToString()) + ".xls";
        //            break;
        //        }
        //}

        var web_site_path = _config.GetValue<string>("web_site_path");
        var web_site_url = _config.GetValue<string>("web_site_url");
        var files_path = _config.GetValue<string>("files_path");

        string file = web_site_path + files_path + fileName;
        Workbook workbook = new Workbook();
        Worksheet xlWorkSheet = new Worksheet("First Sheet");

        int jTmp = 0;
        int i = 0;

        xlWorkSheet.Cells[0, jTmp] = new Cell("id");
        jTmp++;
        xlWorkSheet.Cells[0, jTmp] = new Cell("Type");
        jTmp++;
        xlWorkSheet.Cells[0, jTmp] = new Cell("Status");
        jTmp++;
        xlWorkSheet.Cells[0, jTmp] = new Cell("Subject");
        jTmp++;
        xlWorkSheet.Cells[0, jTmp] = new Cell("Message");
        jTmp++;
        xlWorkSheet.Cells[0, jTmp] = new Cell("Name");
        jTmp++;
        xlWorkSheet.Cells[0, jTmp] = new Cell("Email");
        jTmp++;
        xlWorkSheet.Cells[0, jTmp] = new Cell("County");
        jTmp++;
        //xlWorkSheet.Cells[0, jTmp] = new Cell("Yaş Aralığı");
        //jTmp++;
        //xlWorkSheet.Cells[0, jTmp] = new Cell("Kurum");
        //jTmp++;
        xlWorkSheet.Cells[0, jTmp] = new Cell("Datetime");
        jTmp++;



        string contacStatus = "Okunmadı";
        string contactType = "İletişim";
        foreach (var item in Contacts.Data)
        {
            switch (item.ContactStatus)
            {
                case Core.Enums.ContactStatusEnum.NotRead: { contacStatus = "NotRead"; break; }
                case Core.Enums.ContactStatusEnum.Read: { contacStatus = "Read"; break; }
                case Core.Enums.ContactStatusEnum.Replied: { contacStatus = "Replied"; break; }
            }
            switch (item.ContactType)
            {
                case Core.Enums.ContactTypeEnum.ContactForm: { contactType = "Contact"; break; }
                //case Core.Enums.ContactTypeEnum.NewQuestionForm: { contactType = "GençSen Sor Geri Bildirim"; break; }
            }

            jTmp = 0;
            xlWorkSheet.Cells[i + 1, jTmp] = new Cell(item.Id.ToString());
            jTmp++;
            xlWorkSheet.Cells[i + 1, jTmp] = new Cell(contactType);
            jTmp++;
            xlWorkSheet.Cells[i + 1, jTmp] = new Cell(contacStatus);
            jTmp++;
            xlWorkSheet.Cells[i + 1, jTmp] = new Cell(item.Subject.ToString());
            jTmp++;
            xlWorkSheet.Cells[i + 1, jTmp] = new Cell(item.Message.ToString());
            jTmp++;
            xlWorkSheet.Cells[i + 1, jTmp] = new Cell(item.Name.ToString());
            jTmp++;
            xlWorkSheet.Cells[i + 1, jTmp] = new Cell(item.Email.ToString());
            jTmp++;
            xlWorkSheet.Cells[i + 1, jTmp] = new Cell((item.County == null ? "" : item.County.Translations[0].CountyName.ToString()));
            jTmp++;
            //xlWorkSheet.Cells[i + 1, jTmp] = new Cell(item.AgeRange.ToString());
            //jTmp++;
            //xlWorkSheet.Cells[i + 1, jTmp] = new Cell((item.Institution == null || item.ContactType == Core.Enums.ContactTypeEnum.ContactForm ? "" : item.Institution.InstitutionName.ToString()));
            //jTmp++;
            xlWorkSheet.Cells[i + 1, jTmp] = new Cell(item.CreatedAt.ToString("d MMMM yyyy HH:mm"));
            jTmp++;



            i++;
        }

        workbook.Worksheets.Add(xlWorkSheet);
        workbook.Save(file);

        returnMessage = "Ok#" + web_site_url + "/" + files_path.Replace("wwwroot/", "").Replace("\\", "/") + fileName;


        return ServiceResponse<string>.ForSuccess(returnMessage);
    }
}