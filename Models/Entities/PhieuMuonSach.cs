using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class PhieuMuonSach
    {
        [Key]
        public int SoPhieu { get; set; }

        [Required]
        public DateTime NgayMuon { get; set; }

        public DateTime? NgayTra { get; set; }

        [Required, StringLength(12)]
        public string CCCD { get; set; } = string.Empty;

        [StringLength(50)]
        public string? TrangThai { get; set; }
        public DocGia? DocGia { get; set; }

        public ICollection<CT_PMS> ChiTiet { get; set; } = new List<CT_PMS>();
    }
}
