using Azure.Core;
using Core.BaseInterfaces;
using Core.Commands;

//using Core.Commands.NotificationCommands;
using Core.Entities;
using Core.Enums;

//using Core.Entities.DSEP;
using Core.Errors;
using Core.Queries.AccountQueries;
using Core.QueryParams;
using Core.ServiceInterfaces;
using Core.Specifications;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.CommandHandlers.ContactCommandHandlers
{


    public class AddContactCommandHandler : IRequestHandler<AddContactCommand, Contact>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;
        private readonly IConfiguration _configuration;
        //private readonly IContactService _iContactService;
        public AddContactCommandHandler(IRepository repository, IMediator mediator, IConfiguration configuration/*, IContactService iContactService*/)
        {
            _repository = repository;
            Mediator = mediator;
            _configuration = configuration;
            //_iContactService = iContactService;
        }

        public async Task<Contact> Handle(AddContactCommand request, CancellationToken cancellationToken)
        {
            //var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));
            //if (!user.Roles.Contains(Role.Admin))
            //{
            //    throw new ForbiddenException($"Forbidden!");
            //}

            try
            {

                //if (request.input.InstitutionId == null
                //    || request.input.InstitutionId == Guid.Parse("00000000-0000-0000-0000-000000000000"))
                //{
                //    request.input.InstitutionId = Guid.Parse("c97c58e2-20ab-408c-96e0-5d2c7f21c2cd");//GSB
                //}
                if (request.input.CountyId == null
                    || request.input.CountyId == Guid.Parse("00000000-0000-0000-0000-000000000000"))
                {
                    request.input.CountyId = Guid.Parse("197a9c09-f4e1-4bb0-8a93-697627e987d7");//Türkiye
                }

                Methods methods = new Methods();
                switch (request.input.ContactType)
                {
                    case ContactTypeEnum.ContactForm:
                        {
                            if (request.input.Name == "")
                            {
                                throw new NotFoundException($"Please enter your name on the form.");
                    
                                //throw new MissingFieldException($"Please enter your name on the form.");
                                
                            }
                            if (request.input.Email == "" || !methods.IsValidEmail(request.input.Email))
                            {
                                throw new MissingFieldException($"Please enter your email on the form.");
                            }
                            if (request.input.Message == "")
                            {
                                throw new MissingFieldException($"Please enter your message.");
                            }
                            break;
                        }
                    
                }


                var newContactInput = new Contact
                {
                    Name = request.input.Name,
                    Email = request.input.Email,
                    Subject = request.input.Subject,
                    Message = request.input.Message,
                    CountyId = request.input.CountyId,
                    //InstitutionId = request.input.InstitutionId,
                    //AgeRange = request.input.AgeRange,
                    ContactType = request.input.ContactType,
                    Status = StatusEnum.Active,
                    ContactStatus = ContactStatusEnum.NotRead,
                    CreatedAt = DateTime.UtcNow,
                    EditorNote = "",
                    //CreatedBy = user.Id,
                    IpAddress = request.input.IpAddress,
                };
                var newRecord = await _repository.AddAsync(newContactInput);
                var newId = newRecord.Id;

                var webSiteUrl = _configuration.GetValue<string>("web_site_url");
                switch (request.input.ContactType)
                {
                    case ContactTypeEnum.ContactForm:
                        {
                            //*** Send email

                            string mailSubject = "Kidory New Message - " + DateTime.Now.ToString("d MMMM yyyy H:mm");

                            //string webSiteUrl = "https://beta.genclikbilgilendirmeservisi.com";
                            string mailTo = _configuration.GetValue<string>("mail_from").ToString();
                            //string urlTmp = request.input.WebSiteUrl + "/Content/EmailTemplateNewEditor?param1=" + newUserRecord.Id;
                            //string mailBody = Methods.getHtmlFromUrlStatic(urlTmp);
                            string mailBody = "<strong>Name:</strong> " + newContactInput.Name + "<br/><br/>";
                            mailBody += "<strong>Email:</strong> " + newContactInput.Email + "<br/><br/>";
                            mailBody += "<strong>Subject:</strong> " + newContactInput.Subject + "<br/><br/>";
                            mailBody += "<strong>Message:</strong> " + newContactInput.Message + "<br/><br/>";
                            Methods.sendMail(mailTo, mailSubject, mailBody, "","",_configuration);
                            //*** Send email
                            break;
                        }
                    
                }


                return newRecord;
            }
            catch (Exception ex)
            {

            }




            return null;
        }
    }
}

