using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ReadWriteApp.Validators
{
    public static class EmailValidator
    {
        // ========================================================
        // Здесь можно добавить список доменов верхнего уровня
        // для дополнительной валидации. Если список пуст - проверка
        // на домены верхнего уровня не выполняется.
        // Пример использования:
        // private static List<string> allowedTLDs = new List<string> { "com", "ru", "org", "net", "info" };
        // ========================================================
        private static List<string> allowedTLDs = new List<string>();

        private static readonly string emailPattern =
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            if (!Regex.IsMatch(email, emailPattern))
                return false;

            if (allowedTLDs != null && allowedTLDs.Count > 0)
            {
                string tld = GetTopLevelDomain(email);
                if (!allowedTLDs.Contains(tld.ToLower()))
                    return false;
            }

            return true;
        }

        private static string GetTopLevelDomain(string email)
        {
            int atIndex = email.LastIndexOf('@');
            if (atIndex < 0)
                return string.Empty;

            string domain = email.Substring(atIndex + 1);
            int lastDotIndex = domain.LastIndexOf('.');
            if (lastDotIndex < 0)
                return string.Empty;

            return domain.Substring(lastDotIndex + 1);
        }

        public static string GetEmailValidationError(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return "Email не может быть пустым";

            if (!Regex.IsMatch(email, emailPattern))
                return "Неверный формат email";

            if (allowedTLDs != null && allowedTLDs.Count > 0)
            {
                string tld = GetTopLevelDomain(email);
                if (!allowedTLDs.Contains(tld.ToLower()))
                    return $"Домен верхнего уровня '{tld}' не разрешён";
            }

            return null;
        }
    }
}
