using System.Text.RegularExpressions;

namespace Backend.Models
{
    public static class EmailValidator
    {
        private static readonly Regex SimpleEmailRegex =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static bool IsValidEmail_RegexSimple(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return SimpleEmailRegex.IsMatch(email.Trim());
        }
    }
}
