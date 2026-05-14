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
    public class AdminService : IDisposable
    {
        private readonly ReadWriteDbContext _context;
        private bool _disposed = false;

        public AdminService(ReadWriteDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public AdminService() : this(new ReadWriteDbContext())
        {
        }

        public async Task<List<RequestDTO>> GetPendingAuthorRequestsAsync()
        {
            try
            {
                var requests = await _context.AuthorRoleRequests
                    .Include(r => r.User)
                    .Where(r => !r.IsProcessed)
                    .OrderByDescending(r => r.RequestDate)
                    .ToListAsync();

                return requests.Select(r => DTOConverter.ConvertAuthorRequestToDTO(r)).ToList();
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении заявок на роль автора", ex);
                return new List<RequestDTO>();
            }
        }

        public async Task<bool> ProcessAuthorRequestAsync(int requestId, bool approve)
        {
            try
            {
                var request = await _context.AuthorRoleRequests.FindAsync(requestId);
                if (request == null)
                    return false;

                if (approve)
                {
                    var user = await _context.Users.FindAsync(request.UserId);
                    var authorRole = await _context.Roles
                        .FirstOrDefaultAsync(r => r.RoleName == RoleNames.Author);

                    if (user != null && authorRole != null)
                    {
                        user.RoleId = authorRole.RoleId;
                        AppLogger.LogInfo($"Пользователю {user.Login} назначена роль Автор");
                    }
                }

                request.IsProcessed = true;
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Заявка на роль автора {requestId} обработана (одобрена: {approve})");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при обработке заявки на роль автора {requestId}", ex);
                return false;
            }
        }

        public async Task<List<RequestDTO>> GetPendingUnfreezeRequestsAsync()
        {
            try
            {
                var requests = await _context.UnfreezeRequests
                    .Include(r => r.User)
                    .Where(r => !r.IsProcessed)
                    .OrderByDescending(r => r.RequestDate)
                    .ToListAsync();

                return requests.Select(r => DTOConverter.ConvertUnfreezeRequestToDTO(r)).ToList();
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении заявок на разморозку", ex);
                return new List<RequestDTO>();
            }
        }

        public async Task<bool> ProcessUnfreezeRequestAsync(int requestId, bool approve)
        {
            try
            {
                var request = await _context.UnfreezeRequests.FindAsync(requestId);
                if (request == null)
                    return false;

                if (approve)
                {
                    var user = await _context.Users.FindAsync(request.UserId);
                    if (user != null)
                    {
                        user.IsFrozen = false;
                        AppLogger.LogInfo($"Пользователь {user.Login} разморожен");
                    }
                }

                request.IsProcessed = true;
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Заявка на разморозку {requestId} обработана (одобрена: {approve})");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при обработке заявки на разморозку {requestId}", ex);
                return false;
            }
        }

        public async Task<List<UserDTO>> GetAllUsersAsync()
        {
            try
            {
                var users = await _context.Users
                    .Include(u => u.Role)
                    .ToListAsync();

                return users.Select(u => DTOConverter.ConvertUserToDTO(u)).ToList();
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении списка пользователей", ex);
                return new List<UserDTO>();
            }
        }

        public async Task<List<UserDTO>> GetFrozenUsersAsync()
        {
            try
            {
                var users = await _context.Users
                    .Include(u => u.Role)
                    .Where(u => u.IsFrozen)
                    .ToListAsync();

                return users.Select(u => DTOConverter.ConvertUserToDTO(u)).ToList();
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении списка замороженных пользователей", ex);
                return new List<UserDTO>();
            }
        }

        public async Task<bool> ChangeUserRoleAsync(int userId, int newRoleId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                user.RoleId = newRoleId;
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Роль пользователя {userId} изменена на {newRoleId}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при изменении роли пользователя {userId}", ex);
                return false;
            }
        }

        public async Task<bool> ChangeUserPasswordAsync(int userId, string newPassword)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                user.Password = PasswordHasher.HashPassword(newPassword);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Пароль пользователя {userId} изменён");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при изменении пароля пользователя {userId}", ex);
                return false;
            }
        }

        public async Task<bool> SetUserFrozenStatusAsync(int userId, bool isFrozen)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                user.IsFrozen = isFrozen;
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Пользователь {userId} {(isFrozen ? "заморожен" : "разморожен")}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при изменении статуса заморозки пользователя {userId}", ex);
                return false;
            }
        }

        public async Task<List<BookDTO>> GetFrozenBooksAsync()
        {
            try
            {
                var books = await _context.Books
                    .Include(b => b.Author)
                    .Where(b => b.IsFrozen)
                    .ToListAsync();

                return books.Select(b => DTOConverter.ConvertBookToDTO(b, _context)).ToList();
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении списка замороженных книг", ex);
                return new List<BookDTO>();
            }
        }

        public async Task<List<Role>> GetAllRolesAsync()
        {
            try
            {
                return await _context.Roles.ToListAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении списка ролей", ex);
                return new List<Role>();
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
