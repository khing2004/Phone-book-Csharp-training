using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PhoneBook
{
    public class ValidationHelper
    {
        private static readonly Regex EmailRegex =
            new(@"^[^@s]+@[^@s]+.[^@s]+$");

        private static readonly Regex PhoneRegex =
            // Accepts: +63 912 345 6789  or  09123456789
            new(@"^(\+63|0)\d{10}$");

        public static bool IsValidEmail(string email)
            => EmailRegex.IsMatch(email);

        public static bool IsValidPhone(string phone)
            => PhoneRegex.IsMatch(phone);
    }
}