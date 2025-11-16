using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public static class PasswordValidator
    {
        public const string PasswordRequiredMessage = "Password is required.";
        public const string PasswordMinLengthMessage = "Password must be at least 6 characters long.";
        public const string PasswordUppercaseMessage = "Password must contain at least one uppercase letter.";
        public const string PasswordLowercaseMessage = "Password must contain at least one lowercase letter.";
        public const string PasswordDigitMessage = "Password must contain at least one digit.";
        public const string PasswordCombinedMessage = "Password must be at least 6 characters and include at least one uppercase letter, one lowercase letter, and one number.";

        /// <summary>
        /// Validates the password and returns whether it's valid. Also fills errors list with messages to show to user.
        /// </summary>
        public static bool Validate(string password, out List<string> errors)
        {
            errors = new List<string>();

            if (string.IsNullOrWhiteSpace(password))
            {
                errors.Add(PasswordRequiredMessage);
                return false;
            }

            if (password.Length < 6)
                errors.Add(PasswordMinLengthMessage);

            if (!password.Any(char.IsUpper))
                errors.Add(PasswordUppercaseMessage);

            if (!password.Any(char.IsLower))
                errors.Add(PasswordLowercaseMessage);

            if (!password.Any(char.IsDigit))
                errors.Add(PasswordDigitMessage);

            return errors.Count == 0;
        }
    }
}
