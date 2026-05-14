using System;
using System.Collections.Generic;
using ReadWriteApp.Models;

namespace ReadWriteApp.DTOs
{
    public class BookDTO
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CoverImagePath { get; set; }
        public string TextContent { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; }
        public bool IsFrozen { get; set; }
        public DateTime CreatedDate { get; set; }
        public double AverageRating { get; set; }
        public List<Genre> Genres { get; set; }

        public BookDTO()
        {
            Genres = new List<Genre>();
        }
    }

    public class ReviewDTO
    {
        public int ReviewId { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public int UserId { get; set; }
        public string UserDisplayName { get; set; }
        public string ReviewText { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class UserDTO
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string DisplayName { get; set; }
        public string RoleName { get; set; }
        public bool IsFrozen { get; set; }
        public DateTime RegistrationDate { get; set; }
    }

    public class ComplaintDTO
    {
        public int ComplaintId { get; set; }
        public string ComplaintType { get; set; }
        public string ComplaintText { get; set; }
        public string TargetDescription { get; set; }
        public int UserId { get; set; }
        public string UserDisplayName { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsBookComplaint { get; set; }
        public int? BookId { get; set; }
        public int? ReviewId { get; set; }
    }

    public class RequestDTO
    {
        public int RequestId { get; set; }
        public int UserId { get; set; }
        public string UserDisplayName { get; set; }
        public string RequestText { get; set; }
        public DateTime RequestDate { get; set; }
        public bool IsProcessed { get; set; }
    }

    public class BookUnfreezeRequestDTO
    {
        public int RequestId { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public int UserId { get; set; }
        public string UserDisplayName { get; set; }
        public string RequestText { get; set; }
        public DateTime RequestDate { get; set; }
        public bool IsProcessed { get; set; }
    }
}
