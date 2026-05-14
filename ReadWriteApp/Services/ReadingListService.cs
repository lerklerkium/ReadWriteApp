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
    public class ReadingListService : IDisposable
    {
        private readonly ReadWriteDbContext _context;
        private bool _disposed = false;

        public ReadingListService(ReadWriteDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public ReadingListService() : this(new ReadWriteDbContext())
        {
        }

        public async Task<List<BookDTO>> GetBooksInReadingListAsync(int userId, string statusName,
            string? searchQuery = null, List<int>? genreIds = null,
            string sortBy = "title", bool descending = false)
        {
            try
            {
                var status = await _context.ReadingListStatuses
                    .FirstOrDefaultAsync(s => s.StatusName == statusName);

                if (status == null)
                    return new List<BookDTO>();

                var query = _context.ReadingLists
                    .Include(rl => rl.Book!)
                        .ThenInclude(b => b.Author)
                    .Where(rl => rl.UserId == userId && rl.StatusId == status.StatusId)
                    .Select(rl => rl.Book!);

                if (!string.IsNullOrWhiteSpace(searchQuery))
                {
                    searchQuery = searchQuery.ToLower();
                    query = query.Where(b =>
                        b.Title.ToLower().Contains(searchQuery) ||
                        (b.Author != null && b.Author.DisplayName.ToLower().Contains(searchQuery)));
                }

                if (genreIds != null && genreIds.Count > 0)
                {
                    var bookIdsWithGenres = await _context.BookGenres
                        .Where(bg => genreIds.Contains(bg.GenreId))
                        .Select(bg => bg.BookId)
                        .Distinct()
                        .ToListAsync();

                    query = query.Where(b => bookIdsWithGenres.Contains(b.BookId));
                }

                switch (sortBy.ToLower())
                {
                    case "title":
                        query = descending
                            ? query.OrderByDescending(b => b.Title)
                            : query.OrderBy(b => b.Title);
                        break;

                    case "rating":
                        var booksWithRating = from book in query
                                              join review in _context.Reviews on book.BookId equals review.BookId into reviews
                                              select new
                                              {
                                                  Book = book,
                                                  AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0
                                              };

                        var sortedByRating = descending
                            ? booksWithRating.OrderByDescending(x => x.AverageRating)
                            : booksWithRating.OrderBy(x => x.AverageRating);

                        var booksList = await sortedByRating.ToListAsync();
                        return booksList.Select(x => DTOConverter.ConvertBookToDTO(x.Book, _context)).ToList();

                    default:
                        query = query.OrderBy(b => b.Title);
                        break;
                }

                var books = await query.ToListAsync();
                return books.Select(b => DTOConverter.ConvertBookToDTO(b, _context)).ToList();
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при получении списка чтения пользователя {userId}", ex);
                return new List<BookDTO>();
            }
        }

        public async Task<(bool Success, string? Error)> AddToReadingListAsync(int userId, int bookId, string statusName)
        {
            try
            {
                var status = await _context.ReadingListStatuses
                    .FirstOrDefaultAsync(s => s.StatusName == statusName);

                if (status == null)
                {
                    return (false, "Статус не найден");
                }

                var existingEntry = await _context.ReadingLists
                    .FirstOrDefaultAsync(rl => rl.UserId == userId && rl.BookId == bookId);

                if (existingEntry != null)
                {
                    existingEntry.StatusId = status.StatusId;
                    existingEntry.AddedDate = DateTime.Now;
                }
                else
                {
                    _context.ReadingLists.Add(new ReadingList
                    {
                        UserId = userId,
                        BookId = bookId,
                        StatusId = status.StatusId,
                        AddedDate = DateTime.Now
                    });
                }

                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Пользователь {userId} добавил книгу {bookId} в список '{statusName}'");
                return (true, null);
            }
            catch (Exception ex)
            {
                string error = string.Format(ErrorMessages.DatabaseError, ex.Message);
                AppLogger.LogError("Ошибка при добавлении книги в список чтения", ex);
                return (false, error);
            }
        }

        public async Task<bool> RemoveFromReadingListAsync(int userId, int bookId)
        {
            try
            {
                var entry = await _context.ReadingLists
                    .FirstOrDefaultAsync(rl => rl.UserId == userId && rl.BookId == bookId);

                if (entry == null)
                    return false;

                _context.ReadingLists.Remove(entry);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Пользователь {userId} удалил книгу {bookId} из списка чтения");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при удалении книги из списка чтения", ex);
                return false;
            }
        }

        public async Task<List<ReadingListStatus>> GetAllStatusesAsync()
        {
            try
            {
                return await _context.ReadingListStatuses.ToListAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении списка статусов", ex);
                return new List<ReadingListStatus>();
            }
        }

        public async Task<string?> GetBookStatusAsync(int userId, int bookId)
        {
            try
            {
                var entry = await _context.ReadingLists
                    .Include(rl => rl.Status)
                    .FirstOrDefaultAsync(rl => rl.UserId == userId && rl.BookId == bookId);

                return entry?.Status?.StatusName;
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении статуса книги", ex);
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