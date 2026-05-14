using System.Linq;
using System.Collections.Generic;
using ReadWriteApp.Models;
using ReadWriteApp.DTOs;

namespace ReadWriteApp.Helpers
{
    public static class DTOConverter
    {
        public static BookDTO ConvertBookToDTO(Book book, Services.ReadWriteDbContext context)
        {
            double avgRating = context.Reviews
                .Where(r => r.BookId == book.BookId)
                .Select(r => (double?)r.Rating)
                .Average() ?? 0;

            var genres = context.BookGenres
                .Where(bg => bg.BookId == book.BookId)
                .Select(bg => bg.Genre)
                .ToList();

            return new BookDTO
            {
                BookId = book.BookId,
                Title = book.Title,
                Description = book.Description,
                CoverImagePath = book.CoverImagePath?.StartsWith("pack:") == true ? book.CoverImagePath : $"pack://siteoforigin:,,,{book.CoverImagePath}",
                TextContent = book.TextContent,
                AuthorId = book.AuthorId,
                AuthorName = book.Author?.DisplayName,
                IsFrozen = book.IsFrozen,
                CreatedDate = book.CreatedDate,
                AverageRating = avgRating,
                Genres = genres
            };
        }

        public static ReviewDTO ConvertReviewToDTO(Review review)
        {
            return new ReviewDTO
            {
                ReviewId = review.ReviewId,
                BookId = review.BookId,
                BookTitle = review.Book?.Title,
                UserId = review.UserId,
                UserDisplayName = review.User?.DisplayName,
                ReviewText = review.ReviewText,
                Rating = review.Rating,
                CreatedDate = review.CreatedDate
            };
        }

        public static UserDTO ConvertUserToDTO(User user)
        {
            return new UserDTO
            {
                UserId = user.UserId,
                Login = user.Login,
                Email = user.Email,
                DisplayName = user.DisplayName,
                RoleName = user.Role?.RoleName,
                IsFrozen = user.IsFrozen,
                RegistrationDate = user.RegistrationDate
            };
        }

        public static ComplaintDTO ConvertBookComplaintToDTO(BookComplaint complaint)
        {
            return new ComplaintDTO
            {
                ComplaintId = complaint.ComplaintId,
                ComplaintType = complaint.ComplaintType?.TypeName,
                ComplaintText = complaint.ComplaintText,
                TargetDescription = $"Книга: {complaint.Book?.Title}",
                UserId = complaint.UserId,
                UserDisplayName = complaint.User?.DisplayName,
                CreatedDate = complaint.CreatedDate,
                IsBookComplaint = true,
                BookId = complaint.BookId
            };
        }

        public static ComplaintDTO ConvertReviewComplaintToDTO(ReviewComplaint complaint)
        {
            return new ComplaintDTO
            {
                ComplaintId = complaint.ComplaintId,
                ComplaintType = complaint.ComplaintType?.TypeName,
                ComplaintText = complaint.ComplaintText,
                TargetDescription = $"Отзыв от {complaint.Review?.User?.DisplayName} на книгу '{complaint.Review?.Book?.Title}'",
                UserId = complaint.UserId,
                UserDisplayName = complaint.User?.DisplayName,
                CreatedDate = complaint.CreatedDate,
                IsBookComplaint = false,
                ReviewId = complaint.ReviewId
            };
        }

        public static RequestDTO ConvertAuthorRequestToDTO(AuthorRoleRequest request)
        {
            return new RequestDTO
            {
                RequestId = request.RequestId,
                UserId = request.UserId,
                UserDisplayName = request.User?.DisplayName,
                RequestText = request.RequestText,
                RequestDate = request.RequestDate,
                IsProcessed = request.IsProcessed
            };
        }

        public static RequestDTO ConvertUnfreezeRequestToDTO(UnfreezeRequest request)
        {
            return new RequestDTO
            {
                RequestId = request.RequestId,
                UserId = request.UserId,
                UserDisplayName = request.User?.DisplayName,
                RequestText = request.RequestText,
                RequestDate = request.RequestDate,
                IsProcessed = request.IsProcessed
            };
        }
    }
}
