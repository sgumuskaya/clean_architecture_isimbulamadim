using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class ChangePasswordByForgotPasswordDTO
    {
        public string forgotPasswordEmailVerifyCode { get; set; }
        public string Password { get; set; }
        public string Password2 { get; set; }
    }
}
