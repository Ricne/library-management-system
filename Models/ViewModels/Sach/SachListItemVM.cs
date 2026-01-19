namespace LMS.Models.ViewModels.Sach
{
    public class SachListItemVM
    {
        public int MaSach { get; set; }
        public string TenSach { get; set; } = "";
        public string TenNXB { get; set; } = "";
        public string TenTG { get; set; } = "";
        public string? TenChuDe { get; set; }
        public string? ViTriText { get; set; }
        public string? NgonNgu { get; set; }
        public int SoLuong { get; set; }
        public string? HinhAnh { get; set; }
    }
}