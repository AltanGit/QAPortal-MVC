// Dosya: Models/Entities/AppUser.cs
using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.Entities
{
    public class AppUser : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Role { get; set; } = "User"; // "Admin" veya "User"

        [MaxLength(300)]
        public string? AvatarUrl { get; set; }

        [MaxLength(500)]
        public string? Bio { get; set; }

        public int ReputationScore { get; set; } = 0;

        // Navigation Properties
        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<Answer> Answers { get; set; } = new List<Answer>();
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}