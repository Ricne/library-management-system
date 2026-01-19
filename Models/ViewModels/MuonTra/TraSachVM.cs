using System.ComponentModel.DataAnnotations;

namespace LMS.Models.ViewModels.MuonTra
{
    public class TraSachVM
    {
        [Required]
        public int SoPhieu { get; set; }

        [Required, StringLength(12)]
        public string CCCD { get; set; } = string.Empty;

        public string? Error { get; set; }
    }
}