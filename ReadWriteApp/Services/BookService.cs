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
    public class BookService : IDisposable
    {
        private readonly ReadWriteDbContext _context;
        private bool _disposed = false;

        public BookService(ReadWriteDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public BookService() : this(new ReadWriteDbContext())
        {
        }

        public async Task<List<BookDTO>> GetBooksAsync(string searchQuery = null,
            List<int> genreIds = null, string sortBy = "title", bool descending = false,
            bool showFrozen = false)
        {
            try
            {
                var query = _context.Books.Include(b => b.Author).AsQueryable();

                if (!showFrozen)
                    query = query.Where(b => !b.IsFrozen);

                if (!string.IsNullOrWhiteSpace(searchQuery))
                {
                    searchQuery = searchQuery.ToLower();
                    query = query.Where(b =>
                        b.Title.ToLower().Contains(searchQuery) ||
                        b.Author.DisplayName.ToLower().Contains(searchQuery));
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
                        var booksWithRatings = from book in query
                                              join review in _context.Reviews on book.BookId equals review.BookId into reviews
                                              select new
                                              {
                                                  Book = book,
                                                  AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0
                                              };

                        var orderedBooks = descending
                            ? booksWithRatings.OrderByDescending(x => x.AverageRating)
                            : booksWithRatings.OrderBy(x => x.AverageRating);

                        var booksList = await orderedBooks.ToListAsync();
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
                AppLogger.LogError("Ошибка при получении списка книг", ex);
                return new List<BookDTO>();
            }
        }

        public async Task<BookDTO> GetBookByIdAsync(int bookId)
        {
            try
            {
                var book = await _context.Books
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(b => b.BookId == bookId);

                return book != null ? DTOConverter.ConvertBookToDTO(book, _context) : null;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при получении книги с ID {bookId}", ex);
                return null;
            }
        }

        public async Task<List<Genre>> GetBookGenresAsync(int bookId)
        {
            try
            {
                return await _context.BookGenres
                    .Where(bg => bg.BookId == bookId)
                    .Select(bg => bg.Genre)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при получении жанров книги с ID {bookId}", ex);
                return new List<Genre>();
            }
        }

        public async Task<double> GetAverageRatingAsync(int bookId)
        {
            try
            {
                var ratings = await _context.Reviews
                    .Where(r => r.BookId == bookId)
                    .Select(r => r.Rating)
                    .ToListAsync();

                return ratings.Any() ? ratings.Average() : 0;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при получении рейтинга книги с ID {bookId}", ex);
                return 0;
            }
        }

        public async Task<Book> CreateBookAsync(int authorId, string title, string description,
            string coverImagePath, string textContent, List<int> genreIds, List<string> errors)
        {
            errors = errors ?? new List<string>();

            try
            {
                if (string.IsNullOrWhiteSpace(title))
                    errors.Add("Название книги не может быть пустым");
                else if (title.Length > 255)
                    errors.Add("Название книги не может превышать 255 символов");

                if (!string.IsNullOrWhiteSpace(coverImagePath) && coverImagePath.Length > 500)
                    errors.Add("Путь к обложке не может превышать 500 символов");

                if (genreIds == null || genreIds.Count == 0)
                    errors.Add("Необходимо выбрать хотя бы один жанр");
                else
                {
                    foreach (var genreId in genreIds)
                    {
                        if (!await _context.Genres.AnyAsync(g => g.GenreId == genreId))
                        {
                            errors.Add($"Жанр с ID {genreId} не найден");
                            break;
                        }
                    }
                }

                var author = await _context.Users.FindAsync(authorId);
                if (author == null)
                    errors.Add("Автор не найден");

                if (errors.Count > 0)
                    return null;

                var book = new Book
                {
                    Title = title,
                    Description = description,
                    CoverImagePath = coverImagePath,
                    TextContent = textContent,
                    AuthorId = authorId,
                    CreatedDate = DateTime.Now,
                    IsFrozen = false
                };

                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                foreach (var genreId in genreIds)
                {
                    _context.BookGenres.Add(new BookGenre
                    {
                        BookId = book.BookId,
                        GenreId = genreId
                    });
                }

                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Создана новая книга: '{title}' (ID: {book.BookId})");
                return book;
            }
            catch (Exception ex)
            {
                errors.Add(string.Format(ErrorMessages.DatabaseError, ex.Message));
                AppLogger.LogError("Ошибка при создании книги", ex);
                return null;
            }
        }

        public async Task<bool> UpdateBookAsync(int bookId, string title, string description,
            string coverImagePath, string textContent, List<int> genreIds, List<string> errors)
        {
            errors = errors ?? new List<string>();

            try
            {
                var book = await _context.Books.FindAsync(bookId);
                if (book == null)
                {
                    errors.Add(ErrorMessages.BookNotFound);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(title))
                    errors.Add("Название книги не может быть пустым");
                else if (title.Length > 255)
                    errors.Add("Название книги не может превышать 255 символов");

                if (!string.IsNullOrWhiteSpace(coverImagePath) && coverImagePath.Length > 500)
                    errors.Add("Путь к обложке не может превышать 500 символов");

                if (genreIds == null || genreIds.Count == 0)
                    errors.Add("Необходимо выбрать хотя бы один жанр");
                else
                {
                    foreach (var genreId in genreIds)
                    {
                        if (!await _context.Genres.AnyAsync(g => g.GenreId == genreId))
                        {
                            errors.Add($"Жанр с ID {genreId} не найден");
                            break;
                        }
                    }
                }

                if (errors.Count > 0)
                    return false;

                book.Title = title;
                book.Description = description;
                book.CoverImagePath = coverImagePath;
                book.TextContent = textContent;

                var existingGenres = _context.BookGenres.Where(bg => bg.BookId == bookId);
                _context.BookGenres.RemoveRange(existingGenres);

                foreach (var genreId in genreIds)
                {
                    _context.BookGenres.Add(new BookGenre
                    {
                        BookId = bookId,
                        GenreId = genreId
                    });
                }

                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Обновлена книга с ID {bookId}");
                return true;
            }
            catch (Exception ex)
            {
                errors.Add(string.Format(ErrorMessages.DatabaseError, ex.Message));
                AppLogger.LogError($"Ошибка при обновлении книги с ID {bookId}", ex);
                return false;
            }
        }

        public async Task<bool> SetBookFrozenStatusAsync(int bookId, bool isFrozen)
        {
            try
            {
                var book = await _context.Books.FindAsync(bookId);
                if (book == null)
                    return false;

                book.IsFrozen = isFrozen;
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Книга с ID {bookId} {(isFrozen ? "заморожена" : "разморожена")}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при изменении статуса заморозки книги с ID {bookId}", ex);
                return false;
            }
        }

        public async Task<List<BookDTO>> GetBooksByAuthorAsync(int authorId, bool includeFrozen = false)
        {
            try
            {
                var query = _context.Books
                    .Include(b => b.Author)
                    .Where(b => b.AuthorId == authorId);

                if (!includeFrozen)
                    query = query.Where(b => !b.IsFrozen);

                var books = await query.ToListAsync();
                return books.Select(b => DTOConverter.ConvertBookToDTO(b, _context)).ToList();
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при получении книг автора с ID {authorId}", ex);
                return new List<BookDTO>();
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
