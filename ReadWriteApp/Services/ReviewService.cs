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
    public class ReviewService : IDisposable
    {
        private readonly ReadWriteDbContext _context;
        private bool _disposed = false;

        public ReviewService(ReadWriteDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public ReviewService() : this(new ReadWriteDbContext())
        {
        }

        public async Task<List<ReviewDTO>> GetReviewsForBookAsync(int bookId)
        {
            try
            {
                var reviews = await _context.Reviews
                    .Include(r => r.User)
                    .Include(r => r.Book)
                    .Where(r => r.BookId == bookId)
                    .OrderByDescending(r => r.CreatedDate)
                    .ToListAsync();

                return reviews.Select(r => DTOConverter.ConvertReviewToDTO(r)).ToList();
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при получении отзывов для книги с ID {bookId}", ex);
                return new List<ReviewDTO>();
            }
        }

        public async Task<List<ReviewDTO>> GetReviewsByUserAsync(int userId)
        {
            try
            {
                var reviews = await _context.Reviews
                    .Include(r => r.User)
                    .Include(r => r.Book)
                    .Where(r => r.UserId == userId)
                    .OrderByDescending(r => r.CreatedDate)
                    .ToListAsync();

                return reviews.Select(r => DTOConverter.ConvertReviewToDTO(r)).ToList();
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при получении отзывов пользователя с ID {userId}", ex);
                return new List<ReviewDTO>();
            }
        }

        public async Task<Review> CreateReviewAsync(int userId, int bookId, string reviewText,
            int rating, List<string> errors)
        {
            errors = errors ?? new List<string>();

            try
            {
                if (rating < 1 || rating > 10)
                    errors.Add("Рейтинг должен быть от 1 до 10");

                var book = await _context.Books.FindAsync(bookId);
                if (book == null)
                    errors.Add(ErrorMessages.BookNotFound);

                var existingReview = await _context.Reviews
                    .FirstOrDefaultAsync(r => r.UserId == userId && r.BookId == bookId);

                if (existingReview != null)
                    errors.Add("Вы уже оставили отзыв на эту книгу");

                if (errors.Count > 0)
                    return null;

                var review = new Review
                {
                    UserId = userId,
                    BookId = bookId,
                    ReviewText = reviewText,
                    Rating = rating,
                    CreatedDate = DateTime.Now
                };

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Создан отзыв на книгу {bookId} от пользователя {userId}");
                return review;
            }
            catch (Exception ex)
            {
                errors.Add(string.Format(ErrorMessages.DatabaseError, ex.Message));
                AppLogger.LogError("Ошибка при создании отзыва", ex);
                return null;
            }
        }

        public async Task<bool> DeleteReviewAsync(int reviewId, int userId, bool isAdmin = false)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(reviewId);
                if (review == null)
                    return false;

                if (review.UserId != userId && !isAdmin)
                    return false;

                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Удалён отзыв с ID {reviewId}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при удалении отзыва с ID {reviewId}", ex);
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
