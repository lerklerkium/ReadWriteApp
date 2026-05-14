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
    public class ComplaintService : IDisposable
    {
        private readonly ReadWriteDbContext _context;
        private bool _disposed = false;

        public ComplaintService(ReadWriteDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public ComplaintService() : this(new ReadWriteDbContext())
        {
        }

        public async Task<List<ComplaintType>> GetComplaintTypesAsync()
        {
            try
            {
                return await _context.ComplaintTypes.ToListAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении типов жалоб", ex);
                return new List<ComplaintType>();
            }
        }

        public async Task<BookComplaint> CreateBookComplaintAsync(int userId, int bookId,
            int complaintTypeId, string complaintText, List<string> errors)
        {
            errors = errors ?? new List<string>();

            try
            {
                var book = await _context.Books.FindAsync(bookId);
                if (book == null)
                    errors.Add(ErrorMessages.BookNotFound);

                var complaintType = await _context.ComplaintTypes.FindAsync(complaintTypeId);
                if (complaintType == null)
                    errors.Add("Тип жалобы не найден");

                if (errors.Count > 0)
                    return null;

                var complaint = new BookComplaint
                {
                    UserId = userId,
                    BookId = bookId,
                    ComplaintTypeId = complaintTypeId,
                    ComplaintText = complaintText,
                    CreatedDate = DateTime.Now
                };

                _context.BookComplaints.Add(complaint);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Создана жалоба на книгу {bookId} от пользователя {userId}");
                return complaint;
            }
            catch (Exception ex)
            {
                errors.Add(string.Format(ErrorMessages.DatabaseError, ex.Message));
                AppLogger.LogError("Ошибка при создании жалобы на книгу", ex);
                return null;
            }
        }

        public async Task<ReviewComplaint> CreateReviewComplaintAsync(int userId, int reviewId,
            int complaintTypeId, string complaintText, List<string> errors)
        {
            errors = errors ?? new List<string>();

            try
            {
                var review = await _context.Reviews.FindAsync(reviewId);
                if (review == null)
                    errors.Add(ErrorMessages.ReviewNotFound);

                var complaintType = await _context.ComplaintTypes.FindAsync(complaintTypeId);
                if (complaintType == null)
                    errors.Add("Тип жалобы не найден");

                if (errors.Count > 0)
                    return null;

                var complaint = new ReviewComplaint
                {
                    UserId = userId,
                    ReviewId = reviewId,
                    ComplaintTypeId = complaintTypeId,
                    ComplaintText = complaintText,
                    CreatedDate = DateTime.Now
                };

                _context.ReviewComplaints.Add(complaint);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Создана жалоба на отзыв {reviewId} от пользователя {userId}");
                return complaint;
            }
            catch (Exception ex)
            {
                errors.Add(string.Format(ErrorMessages.DatabaseError, ex.Message));
                AppLogger.LogError("Ошибка при создании жалобы на отзыв", ex);
                return null;
            }
        }

        public async Task<List<ComplaintDTO>> GetAllBookComplaintsAsync()
        {
            try
            {
                var complaints = await _context.BookComplaints
                    .Include(c => c.ComplaintType)
                    .Include(c => c.Book)
                    .Include(c => c.User)
                    .OrderByDescending(c => c.CreatedDate)
                    .ToListAsync();

                return complaints.Select(c => DTOConverter.ConvertBookComplaintToDTO(c)).ToList();
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении жалоб на книги", ex);
                return new List<ComplaintDTO>();
            }
        }

        public async Task<List<ComplaintDTO>> GetAllReviewComplaintsAsync()
        {
            try
            {
                var complaints = await _context.ReviewComplaints
                    .Include(c => c.ComplaintType)
                    .Include(c => c.Review.User)
                    .Include(c => c.Review.Book)
                    .Include(c => c.User)
                    .OrderByDescending(c => c.CreatedDate)
                    .ToListAsync();

                return complaints.Select(c => DTOConverter.ConvertReviewComplaintToDTO(c)).ToList();
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении жалоб на отзывы", ex);
                return new List<ComplaintDTO>();
            }
        }

        public async Task<bool> ProcessBookComplaintAsync(int complaintId, bool approve)
        {
            try
            {
                var complaint = await _context.BookComplaints.FindAsync(complaintId);
                if (complaint == null)
                    return false;

                if (approve)
                {
                    var book = await _context.Books.FindAsync(complaint.BookId);
                    if (book != null)
                    {
                        book.IsFrozen = true;
                        AppLogger.LogInfo($"Книга {complaint.BookId} заморожена по жалобе {complaintId}");
                    }
                }

                _context.BookComplaints.Remove(complaint);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Жалоба на книгу {complaintId} обработана (одобрена: {approve})");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при обработке жалобы на книгу {complaintId}", ex);
                return false;
            }
        }

        public async Task<bool> ProcessReviewComplaintAsync(int complaintId, bool approve)
        {
            try
            {
                var complaint = await _context.ReviewComplaints.FindAsync(complaintId);
                if (complaint == null)
                    return false;

                if (approve)
                {
                    var review = await _context.Reviews.FindAsync(complaint.ReviewId);
                    if (review != null)
                    {
                        _context.Reviews.Remove(review);
                        AppLogger.LogInfo($"Отзыв {complaint.ReviewId} удалён по жалобе {complaintId}");
                    }
                }

                _context.ReviewComplaints.Remove(complaint);
                await _context.SaveChangesAsync();

                AppLogger.LogInfo($"Жалоба на отзыв {complaintId} обработана (одобрена: {approve})");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при обработке жалобы на отзыв {complaintId}", ex);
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
