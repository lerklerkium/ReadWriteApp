using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReadWriteApp.Models
{
    // Роль пользователя
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        [StringLength(50)]
        public string RoleName { get; set; }

        [StringLength(255)]
        public string RoleDescription { get; set; }
    }

    // Пользователь
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public DateTime RegistrationDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Login { get; set; }

        [Required]
        [StringLength(255)]
        public string Password { get; set; }

        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(100)]
        public string DisplayName { get; set; }

        [Required]
        public int RoleId { get; set; }

        [Required]
        public bool IsFrozen { get; set; }

        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; }
    }

    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; }

        public string Description { get; set; }

        [StringLength(500)]
        public string CoverImagePath { get; set; }

        public string TextContent { get; set; }

        [Required]
        public int AuthorId { get; set; }

        [Required]
        public bool IsFrozen { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [ForeignKey("AuthorId")]
        public virtual User Author { get; set; }
    }

    public class Genre
    {
        [Key]
        public int GenreId { get; set; }

        [Required]
        [StringLength(100)]
        public string GenreName { get; set; }

        [StringLength(500)]
        public string GenreDescription { get; set; }
    }

    public class BookGenre
    {
        [Key]
        public int BookGenreId { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public int GenreId { get; set; }

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }

        [ForeignKey("GenreId")]
        public virtual Genre Genre { get; set; }
    }

    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public int UserId { get; set; }

        public string ReviewText { get; set; }

        [Required]
        [Range(1, 10)]
        public int Rating { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }

    public class ReadingListStatus
    {
        [Key]
        public int StatusId { get; set; }

        [Required]
        [StringLength(50)]
        public string StatusName { get; set; }
    }

    public class ReadingList
    {
        [Key]
        public int ReadingListId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public int StatusId { get; set; }

        [Required]
        public DateTime AddedDate { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }

        [ForeignKey("StatusId")]
        public virtual ReadingListStatus Status { get; set; }
    }

    public class ComplaintType
    {
        [Key]
        public int ComplaintTypeId { get; set; }

        [Required]
        [StringLength(100)]
        public string TypeName { get; set; }
    }

    public class BookComplaint
    {
        [Key]
        public int ComplaintId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public int ComplaintTypeId { get; set; }

        public string ComplaintText { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }

        [ForeignKey("ComplaintTypeId")]
        public virtual ComplaintType ComplaintType { get; set; }
    }

    public class ReviewComplaint
    {
        [Key]
        public int ComplaintId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ReviewId { get; set; }

        [Required]
        public int ComplaintTypeId { get; set; }

        public string ComplaintText { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("ReviewId")]
        public virtual Review Review { get; set; }

        [ForeignKey("ComplaintTypeId")]
        public virtual ComplaintType ComplaintType { get; set; }
    }

    public class AuthorRoleRequest
    {
        [Key]
        public int RequestId { get; set; }

        [Required]
        public int UserId { get; set; }

        public string RequestText { get; set; }

        [Required]
        public DateTime RequestDate { get; set; }

        [Required]
        public bool IsProcessed { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }

    public class UnfreezeRequest
    {
        [Key]
        public int RequestId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string RequestText { get; set; }

        [Required]
        public DateTime RequestDate { get; set; }

        [Required]
        public bool IsProcessed { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
