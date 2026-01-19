using System.ComponentModel.DataAnnotations;

namespace LMS.Models.ViewModels.MuonTra
{
    public class TraCuuPhieuRowVM
    {
        public int SoPhieu { get; set; }
        public DateTime NgayMuon { get; set; }
        public DateTime? NgayTra { get; set; }
        public string? TrangThai { get; set; }
        public int TongSoSachMuon { get; set; }
    }

    public class TraCuuPhieuVM
    {
        [Required, StringLength(12)]
        public string CCCD { get; set; } = string.Empty;

        public string? HoTen { get; set; }
        public string? DiaChi { get; set; }

        public List<TraCuuPhieuRowVM> Phieu { get; set; } = new();
        public string? Error { get; set; }
    }
}