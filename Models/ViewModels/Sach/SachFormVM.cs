using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace LMS.Models.ViewModels.Sach
{
    public class SachFormVM
    {
        public int? MaSach { get; set; }

        [Required, StringLength(100)]
        public string TenSach { get; set; } = string.Empty;

        [Required]
        public int MaNXB { get; set; }

        [Required]
        public int MaTG { get; set; }

        public int? MaChuDe { get; set; }
        public int? MaVT { get; set; }

        [StringLength(500)]
        public string? MoTa { get; set; }

        [StringLength(50)]
        public string? NgonNgu { get; set; }

        [Range(0, int.MaxValue)]
        public int SoLuong { get; set; } = 0;

        public IFormFile? ImageFile { get; set; }
        public string? ExistingImage { get; set; }

        public List<SelectListItem> NhaXuatBanList { get; set; } = new();
        public List<SelectListItem> TacGiaList { get; set; } = new();
        public List<SelectListItem> ChuDeList { get; set; } = new();
        public List<SelectListItem> ViTriList { get; set; } = new();
    }
}