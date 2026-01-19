using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class DocGia
    {
        [Key, StringLength(12)]
        public string CCCD { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string DiaChi { get; set; } = string.Empty;

        public ICollection<PhieuMuonSach> PhieuMuons { get; set; } = new List<PhieuMuonSach>();
    }
}
