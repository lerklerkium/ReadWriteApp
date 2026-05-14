using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Models;
using ReadWriteApp.DTOs;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Services
{
    public class UserService : IDisposable
    {
        private readonly ReadWriteDbContext _context;
        private bool _disposed = false;

        public UserService(ReadWriteDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public UserService() : this(new ReadWriteDbContext())
        {
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            try
            {
                return await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при получении пользователя с ID {userId}", ex);
                return null;
            }
        }

        public async Task<AuthorRoleRequest> CreateAuthorRoleRequestAsync(int userId,
            string requestText, List<string> errors)
        {
            errors = errors ?? new List<string>();

            try
            {
                var existingRequest = await _context.AuthorRoleRequests
                    .FirstOrDefaultAsync(r => r.UserId == userId && !r.IsProcessed);

                if (existingRequest != null)
                {
                    errors.Add("У вас уже есть активная заявка на роль автора");
                    return null;
                }

                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user != null && user.Role != null && user.Role.RoleName == RoleNames.Author)
                {
                    errors.Add("Вы уже являетесь автором");
                    return null;
                }

                var request = new AuthorRoleRequest
                {
                    UserId = userId,
                    RequestText = requestText,
                    RequestDate = DateTime.Now,
                    IsProcessed = false
                };

                _context.AuthorRoleRequests.Add(request);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Пользователь {userId} подал заявку на роль автора");
                return request;
            }
            catch (Exception ex)
            {
                errors.Add(string.Format(ErrorMessages.DatabaseError, ex.Message));
                AppLogger.LogError("Ошибка при создании заявки на роль автора", ex);
                return null;
            }
        }

        public async Task<UnfreezeRequest> CreateUnfreezeRequestAsync(int userId,
            string requestText, List<string> errors)
        {
            errors = errors ?? new List<string>();

            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !user.IsFrozen)
                {
                    errors.Add("Ваш аккаунт не заморожен");
                    return null;
                }

                var existingRequest = await _context.UnfreezeRequests
                    .FirstOrDefaultAsync(r => r.UserId == userId && !r.IsProcessed);

                if (existingRequest != null)
                {
                    errors.Add("У вас уже есть активная заявка на разморозку");
                    return null;
                }

                if (string.IsNullOrWhiteSpace(requestText))
                {
                    errors.Add("Текст заявки не может быть пустым");
                    return null;
                }

                var request = new UnfreezeRequest
                {
                    UserId = userId,
                    RequestText = requestText,
                    RequestDate = DateTime.Now,
                    IsProcessed = false
                };

                _context.UnfreezeRequests.Add(request);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Пользователь {userId} подал заявку на разморозку");
                return request;
            }
            catch (Exception ex)
            {
                errors.Add(string.Format(ErrorMessages.DatabaseError, ex.Message));
                AppLogger.LogError("Ошибка при создании заявки на разморозку", ex);
                return null;
            }
        }

        public async Task<bool> IsAdminAsync(int userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null || user.Role == null)
                    return false;

                return user.Role.RoleName == RoleNames.Administrator;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при проверке прав администратора для пользователя {userId}", ex);
                return false;
            }
        }

        public async Task<bool> IsAuthorAsync(int userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null || user.Role == null)
                    return false;

                return user.Role.RoleName == RoleNames.Author;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при проверке прав автора для пользователя {userId}", ex);
                return false;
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
