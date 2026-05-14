using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Models;
using ReadWriteApp.DTOs;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Services
{
    public class BookUnfreezeRequestService : IDisposable
    {
        private readonly ReadWriteDbContext _context;
        private bool _disposed = false;

        public BookUnfreezeRequestService(ReadWriteDbContext context)
        {
            _context = context;
        }

        public BookUnfreezeRequestService() : this(new ReadWriteDbContext()) { }

        public async Task<AuthorRoleRequest> CreateBookUnfreezeRequestAsync(int userId, int bookId, string bookTitle, string requestText, List<string> errors)
        {
            errors = errors ?? new List<string>();

            try
            {
                var existingRequest = await _context.AuthorRoleRequests
                    .FirstOrDefaultAsync(r => r.UserId == userId && !r.IsProcessed && r.RequestText.StartsWith("[BOOK_UNFREEZE]"));

                if (existingRequest != null)
                {
                    errors.Add("У вас уже есть активная заявка на разморозку книги");
                    return null;
                }

                var request = new AuthorRoleRequest
                {
                    UserId = userId,
                    RequestText = $"[BOOK_UNFREEZE] BookId:{bookId} Title:{bookTitle}\n{requestText}",
                    RequestDate = DateTime.Now,
                    IsProcessed = false
                };

                _context.AuthorRoleRequests.Add(request);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Пользователь {userId} подал заявку на разморозку книги {bookId}");
                return request;
            }
            catch (Exception ex)
            {
                errors.Add(string.Format(ErrorMessages.DatabaseError, ex.Message));
                AppLogger.LogError("Ошибка при создании заявки на разморозку книги", ex);
                return null;
            }
        }

        public async Task<List<BookUnfreezeRequestDTO>> GetPendingBookUnfreezeRequestsAsync()
        {
            try
            {
                var requests = await _context.AuthorRoleRequests
                    .Include(r => r.User)
                    .Where(r => !r.IsProcessed && r.RequestText.StartsWith("[BOOK_UNFREEZE]"))
                    .OrderByDescending(r => r.RequestDate)
                    .ToListAsync();

                var result = new List<BookUnfreezeRequestDTO>();

                foreach (var req in requests)
                {
                    int bookId = 0;
                    string bookTitle = "Неизвестно";
                    var lines = req.RequestText.Split('\n');
                    if (lines.Length > 0 && lines[0].Contains("BookId:"))
                    {
                        var parts = lines[0].Split(' ');
                        foreach (var part in parts)
                        {
                            if (part.StartsWith("BookId:"))
                                int.TryParse(part.Substring(7), out bookId);
                            if (part.StartsWith("Title:"))
                                bookTitle = part.Substring(6);
                        }
                    }

                    result.Add(new BookUnfreezeRequestDTO
                    {
                        RequestId = req.RequestId,
                        BookId = bookId,
                        BookTitle = bookTitle,
                        UserId = req.UserId,
                        UserDisplayName = req.User?.DisplayName,
                        RequestText = lines.Length > 1 ? string.Join("\n", lines.Skip(1)) : req.RequestText,
                        RequestDate = req.RequestDate,
                        IsProcessed = req.IsProcessed
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении заявок на разморозку книг", ex);
                return new List<BookUnfreezeRequestDTO>();
            }
        }

        public async Task<bool> ProcessBookUnfreezeRequestAsync(int requestId, bool approve)
        {
            try
            {
                var request = await _context.AuthorRoleRequests.FindAsync(requestId);
                if (request == null) return false;

                if (approve)
                {
                    int bookId = 0;
                    var lines = request.RequestText.Split('\n');
                    if (lines.Length > 0 && lines[0].Contains("BookId:"))
                    {
                        var parts = lines[0].Split(' ');
                        foreach (var part in parts)
                        {
                            if (part.StartsWith("BookId:"))
                                int.TryParse(part.Substring(7), out bookId);
                        }
                    }

                    if (bookId > 0)
                    {
                        var book = await _context.Books.FindAsync(bookId);
                        if (book != null)
                        {
                            book.IsFrozen = false;
                            AppLogger.LogInfo($"Книга {bookId} разморожена по заявке {requestId}");
                        }
                    }
                }

                request.IsProcessed = true;
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Заявка на разморозку книги {requestId} обработана (одобрена: {approve})");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при обработке заявки на разморозку книги {requestId}", ex);
                return false;
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing) _context?.Dispose();
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}