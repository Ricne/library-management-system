using LMS.Data;
using LMS.Models.Entities;
using LMS.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LMS.Services.Implementations
{
    public class LoanService : ILoanService
    {
        private readonly LmsDbContext _db;

        public LoanService(LmsDbContext db)
        {
            _db = db;
        }

        public async Task<int> MuonSachAsync(string cccd, string? hoTen, string? diaChi, List<(int maSach, int soLuong)> items)
        {
            using var tx = await _db.Database.BeginTransactionAsync();

            try
            {
                var docGia = await _db.DocGia.FirstOrDefaultAsync(x => x.CCCD == cccd);

                if (docGia == null)
                {
                    if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(diaChi))
                        throw new Exception("Mượn lần đầu cần nhập Họ tên và Địa chỉ.");

                    docGia = new DocGia
                    {
                        CCCD = cccd.Trim(),
                        HoTen = hoTen.Trim(),
                        DiaChi = diaChi.Trim()
                    };
                    _db.DocGia.Add(docGia);
                    await _db.SaveChangesAsync();
                }

                var pms = new PhieuMuonSach
                {
                    CCCD = docGia.CCCD,
                    NgayMuon = DateTime.Now,
                    TrangThai = "Đang mượn"
                };
                _db.PhieuMuonSach.Add(pms);
                await _db.SaveChangesAsync();

                foreach (var (maSach, soLuong) in items)
                {
                    var sach = await _db.Sach.FirstOrDefaultAsync(s => s.MaSach == maSach);
                    if (sach == null) throw new Exception($"Không tìm thấy sách (Mã {maSach}).");

                    if (soLuong <= 0) throw new Exception("Số lượng mượn không hợp lệ.");
                    if (sach.SoLuong < soLuong) throw new Exception($"Sách '{sach.TenSach}' không đủ số lượng.");

                    sach.SoLuong -= soLuong;

                    _db.CT_PMS.Add(new CT_PMS
                    {
                        SoPhieu = pms.SoPhieu,
                        MaSach = maSach,
                        SoLuongMuon = soLuong
                    });
                }

                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                return pms.SoPhieu;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task TraSachAsync(int soPhieu, string cccd)
        {
            using var tx = await _db.Database.BeginTransactionAsync();

            try
            {
                var pms = await _db.PhieuMuonSach
                    .Include(p => p.ChiTiet)
                    .FirstOrDefaultAsync(p => p.SoPhieu == soPhieu);

                if (pms == null) throw new Exception("Không tìm thấy phiếu mượn.");
                if (pms.CCCD != cccd) throw new Exception("CCCD không khớp với phiếu mượn.");
                if (pms.TrangThai == "Đã trả") throw new Exception("Phiếu này đã trả rồi.");

                foreach (var ct in pms.ChiTiet)
                {
                    var sach = await _db.Sach.FirstOrDefaultAsync(s => s.MaSach == ct.MaSach);
                    if (sach != null)
                        sach.SoLuong += ct.SoLuongMuon;
                }

                pms.TrangThai = "Đã trả";
                pms.NgayTra = DateTime.Now;

                await _db.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
    }
}