namespace LMS.Models.ViewModels.Sach
{
    public class SachTraCuuItemVM
    {
        public int MaSach { get; set; }
        public string TenSach { get; set; } = string.Empty;

        public string TenNXB { get; set; } = string.Empty;
        public string TenTG { get; set; } = string.Empty;

        public string? TenChuDe { get; set; }
        public string? NgonNgu { get; set; }

        public int SoLuong { get; set; }
        public string? HinhAnh { get; set; }

        public int TotalBorrowed { get; set; }
    }
}
