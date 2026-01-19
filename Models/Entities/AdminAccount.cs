using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class AdminAccount
    {
        [Key]
        public int AdminId { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(100)]
        public string? HoTen { get; set; }

        [StringLength(200)]
        public string? DiaChi { get; set; }
    }
}