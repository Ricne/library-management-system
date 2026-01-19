using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LMS.Models.Entities
{
    public class Sach
    {
        [Key]
        public int MaSach { get; set; }

        [Required, StringLength(100)]
        public string TenSach { get; set; } = string.Empty;

        // FK bắt buộc
        [Required]
        public int MaNXB { get; set; }
        [ForeignKey(nameof(MaNXB))]
        public NhaXuatBan? NhaXuatBan { get; set; }

        [Required]
        public int MaTG { get; set; }
        [ForeignKey(nameof(MaTG))]
        public TacGia? TacGia { get; set; }

        // FK nullable
        public int? MaChuDe { get; set; }
        [ForeignKey(nameof(MaChuDe))]
        public ChuDe? ChuDe { get; set; }

        public int? MaVT { get; set; }
        [ForeignKey(nameof(MaVT))]
        public ViTri? ViTri { get; set; }

        [StringLength(500)]
        public string? MoTa { get; set; }

        [StringLength(100)]
        public string? HinhAnh { get; set; }

        [StringLength(50)]
        public string? NgonNgu { get; set; }

        [Range(0, int.MaxValue)]
        public int SoLuong { get; set; } = 0;

        public ICollection<CT_PMS> ChiTietMuon { get; set; } = new List<CT_PMS>();
    }
}
