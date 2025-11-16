using Azure.Core;
using Core.Authorization;
using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.DTOs;
using Core.Entities;
using Core.Enums;
using Core.Errors;
using Core.Queries.AccountQueries;
using Core.QueryParams;
using Core.Responses;
using Core.ServiceInterfaces;
using Core.Specifications.AccountSpecifications;
using Core.Specifications.DSEPSpecifications;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2016.Excel;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly IRepository _repository;
        private readonly IConfiguration _configuration;

        public UserService(IRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }
        public async Task<ServiceResponse<PagedResponse<UserDTO>>> GetAllUsers(UserQueryParams queryParams)
        {
            var Users = await _repository.PageAsync(queryParams, new GetUserSpec(queryParams));
            return ServiceResponse<PagedResponse<UserDTO>>.ForSuccess(UserDTO.FromObject(Users));
        }
        public async Task<ServiceResponse<UserDTO>> GetByIdAsync(Guid id, UserClaims? user = null)
        {
            var User = await _repository.GetByIdAsync(new GetUserByIdSpec(id));
            if (User == null)
            {
                return ServiceResponse<UserDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"User with ID {id} does not exist!"));
            }

            var userDTO = UserDTO.FromObject(User);


            return ServiceResponse<UserDTO>.ForSuccess(userDTO);
        }
        public async Task<ServiceResponse<UserDTO>> GetUserByEmailVerifyCodeAsync(string EmailVerifyCode, UserClaims? user = null)
        {
            var User = await _repository.GetByIdAsync(new GetUserByEmailVerifyCodeSpec(EmailVerifyCode));
            if (User == null)
            {
                return ServiceResponse<UserDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"User with verify code {EmailVerifyCode} does not exist!"));
            }

            var userDTO = UserDTO.FromObject(User);


            return ServiceResponse<UserDTO>.ForSuccess(userDTO);
        }
        public async Task<ServiceResponse<UserDTO>> GetMyUserDetailAsync(User user)
        {
            if (user == null)
            {
                return ServiceResponse<UserDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"User does not exist!"));
            }

            var userDTO = UserDTO.FromObject(user);


            return ServiceResponse<UserDTO>.ForSuccess(userDTO);
        }
        public async Task<ServiceResponse<UserDTO>> UpdateUserDetail(UpdateUserDTO input, UserClaims? user = null)
        {
            var User = await _repository.GetByIdAsync(new GetAccountByEmailSpec(user.Email));
           

            if (User == null)
            {
                return ServiceResponse<UserDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"User not found!"));
            }
            User.Name = input.Name;
            User.Surname = input.Surname;
            User.Language = input.Language;
            await _repository.UpdateAsync(User);

            var userDTO = UserDTO.FromObject(User);
            return ServiceResponse<UserDTO>.ForSuccess(userDTO);
        }
        public async Task<ServiceResponse> SendEmailVerifyCode(string emailVerifyCodeInput, UserClaims? user = null)
        {
            var User = await _repository.GetByIdAsync(new GetAccountByEmailSpec(user.Email));
            if (User == null)
            {
                User = await _repository.GetByIdAsync(new GetUserByEmailVerifyCodeSpec(emailVerifyCodeInput));
            }

            if (User == null)
            {
                return ServiceResponse<UserDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"User not found!"));
            }
            Methods methods = new Methods();
            User.emailVerifyCode = methods.sha256(DateTime.Now.ToString()+"-"+ User.Id);
            User.emailVerifySendDate = DateTime.UtcNow;
            User.isEmailVerified = false;
           
            await _repository.UpdateAsync(User);

            //Send Email
            //*** Send email
            string mailSubject = "";
            switch (User.Language)
            {
                case LanguageEnum.EN:
                    mailSubject = "Kidory — Verify your email address";
                    break;
                case LanguageEnum.TR:
                    mailSubject = "Kidory — E-posta doğrulama";
                    break;
            }

            var webSiteUrl = _configuration.GetValue<string>("web_site_url");
          
            string mailTo = User.Email;
            string urlTmp = webSiteUrl + "/Content/EmailTemplateNewEmailVerificationCode?verify-code=" + User.emailVerifyCode;
            string mailBody = Methods.getHtmlFromUrlStatic(urlTmp);
            Methods.sendMail(mailTo, mailSubject, mailBody, "","",_configuration);
            //*** Send email
            //Send Email

            var userDTO = UserDTO.FromObject(User);
            return ServiceResponse<UserDTO>.ForSuccess(userDTO);
        }
        public async Task<ServiceResponse> VerifyEmailVerifyCode(string emailVerifyCodeInput, UserClaims? user = null)
        {
            var User = await _repository.GetByIdAsync(new GetUserByEmailVerifyCodeSpec(emailVerifyCodeInput));
            

            if (User == null)
            {
                return ServiceResponse<UserDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                    $"User not found!"));
            }
            Methods methods = new Methods();
            User.isEmailVerified = true;
            User.emailVerifiedDate = DateTime.UtcNow;

            await _repository.UpdateAsync(User);

            
            var userDTO = UserDTO.FromObject(User);
            return ServiceResponse<UserDTO>.ForSuccess(userDTO);
        }
    }
}
