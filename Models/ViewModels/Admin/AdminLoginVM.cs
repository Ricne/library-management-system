using System.ComponentModel.DataAnnotations;

namespace LMS.Models.ViewModels.Admin
{
    public class AdminLoginVM
    {
        [Required]
        public string Username { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public string? Error { get; set; }
    }
}
