using LMS.Models.ViewModels.MuonTra;

namespace LMS.Services.Interfaces
{
    public interface ILoanService
    {
        Task<int> MuonSachAsync(string cccd, string? hoTen, string? diaChi, List<(int maSach, int soLuong)> items);
        Task TraSachAsync(int soPhieu, string cccd);
    }
}