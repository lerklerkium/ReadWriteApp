using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Models;
using ReadWriteApp.Validators;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Services
{
    public class AuthenticationService : IDisposable
    {
        private readonly ReadWriteDbContext _context;
        private bool _disposed = false;

        public AuthenticationService(ReadWriteDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public AuthenticationService() : this(new ReadWriteDbContext())
        {
        }

        public async Task<User?> LoginAsync(string login, string password, List<string> errors)
        {
            errors = errors ?? new List<string>();

            try
            {
                if (string.IsNullOrWhiteSpace(login))
                    errors.Add(ErrorMessages.LoginEmpty);

                if (string.IsNullOrWhiteSpace(password))
                    errors.Add(ErrorMessages.PasswordEmpty);

                if (errors.Count > 0)
                    return null;

                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Login == login);

                if (user == null)
                {
                    errors.Add(ErrorMessages.InvalidCredentials);
                    AppLogger.LogWarning($"Неудачная попытка входа: пользователь '{login}' не найден");
                    return null;
                }

                if (!PasswordHasher.VerifyPassword(password, user.Password))
                {
                    errors.Add(ErrorMessages.InvalidCredentials);
                    AppLogger.LogWarning($"Неудачная попытка входа: неверный пароль для пользователя '{login}'");
                    return null;
                }

                AppLogger.LogInfo($"Пользователь '{login}' успешно авторизован");
                return user;
            }
            catch (Exception ex)
            {
                errors.Add(string.Format(ErrorMessages.DatabaseError, ex.Message));
                AppLogger.LogError("Ошибка при авторизации", ex);
                return null;
            }
        }

        public async Task<User?> RegisterAsync(string login, string email, string password,
            string displayName, List<string> errors)
        {
            errors = errors ?? new List<string>();

            try
            {
                if (string.IsNullOrWhiteSpace(login))
                    errors.Add(ErrorMessages.LoginEmpty);
                else if (await _context.Users.AnyAsync(u => u.Login == login))
                    errors.Add(ErrorMessages.UserAlreadyExists);

                string? emailError = EmailValidator.GetEmailValidationError(email);
                if (emailError != null)
                    errors.Add(emailError);
                else if (await _context.Users.AnyAsync(u => u.Email == email))
                    errors.Add(ErrorMessages.EmailAlreadyExists);

                string? passwordError = PasswordValidator.GetPasswordValidationError(password);
                if (passwordError != null)
                    errors.Add(passwordError);

                if (string.IsNullOrWhiteSpace(displayName))
                    displayName = login;

                if (errors.Count > 0)
                    return null;

                var readerRole = await _context.Roles
                    .FirstOrDefaultAsync(r => r.RoleName == RoleNames.Reader);

                if (readerRole == null)
                {
                    errors.Add("Ошибка системы: роль 'Читатель' не найдена");
                    AppLogger.LogError("Роль 'Читатель' не найдена в базе данных");
                    return null;
                }

                var newUser = new User
                {
                    Login = login,
                    Email = email,
                    Password = PasswordHasher.HashPassword(password),
                    DisplayName = displayName,
                    RoleId = readerRole.RoleId,
                    RegistrationDate = DateTime.Now,
                    IsFrozen = false,
                    Role = readerRole
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Зарегистрирован новый пользователь: '{login}'");
                return newUser;
            }
            catch (Exception ex)
            {
                errors.Add(string.Format(ErrorMessages.DatabaseError, ex.Message));
                AppLogger.LogError("Ошибка при регистрации", ex);
                return null;
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context?.Dispose();
                }
                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}