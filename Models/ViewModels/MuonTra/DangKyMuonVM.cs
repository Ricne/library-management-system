using System.ComponentModel.DataAnnotations;

namespace LMS.Models.ViewModels.MuonTra
{
    public class MuonItemVM
    {
        public int MaSach { get; set; }
        [Range(1, 99)]
        public int SoLuongMuon { get; set; } = 1;
    }

    public class DangKyMuonVM
    {
        [Required, StringLength(12)]
        public string CCCD { get; set; } = string.Empty;

        public string? HoTen { get; set; }
        public string? DiaChi { get; set; }

        public List<MuonItemVM> Items { get; set; } = new();
        public string? Error { get; set; }
    }
}
