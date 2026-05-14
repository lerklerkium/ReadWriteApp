using System;

namespace ReadWriteApp.Validators
{
    public static class PasswordValidator
    {
        private const int MinPasswordLength = 8;

        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            return password.Length >= MinPasswordLength;
        }

        public static string GetPasswordValidationError(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Пароль не может быть пустым";

            if (password.Length < MinPasswordLength)
                return $"Пароль должен содержать минимум {MinPasswordLength} символов";

            return null;
        }
    }
}
