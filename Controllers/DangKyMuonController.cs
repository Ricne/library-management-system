using LMS.Data;
using LMS.Models.ViewModels.MuonTra;
using LMS.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    public class DangKyMuonController : Controller
    {
        private readonly LmsDbContext _db;
        private readonly ILoanService _loan;

        public DangKyMuonController(LmsDbContext db, ILoanService loan)
        {
            _db = db;
            _loan = loan;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? maSach)
        {
            var vm = new DangKyMuonVM();

            if (maSach.HasValue)
                vm.Items.Add(new MuonItemVM { MaSach = maSach.Value, SoLuongMuon = 1 });

            ViewBag.SachList = await _db.Sach.AsNoTracking()
                .OrderBy(s => s.TenSach)
                .Select(s => new { s.MaSach, s.TenSach, s.SoLuong })
                .ToListAsync();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(DangKyMuonVM vm)
        {
            ViewBag.SachList = await _db.Sach.AsNoTracking()
                .OrderBy(s => s.TenSach)
                .Select(s => new { s.MaSach, s.TenSach, s.SoLuong })
                .ToListAsync();

            if (!ModelState.IsValid) return View(vm);

            if (vm.Items == null || vm.Items.Count == 0)
            {
                vm.Error = "Bạn chưa chọn sách để mượn.";
                return View(vm);
            }

            var items = vm.Items
                .Where(x => x.MaSach > 0 && x.SoLuongMuon > 0)
                .Select(x => (x.MaSach, x.SoLuongMuon))
                .ToList();

            if (items.Count == 0)
            {
                vm.Error = "Danh sách mượn không hợp lệ.";
                return View(vm);
            }

            var docGia = await _db.DocGia.AsNoTracking().FirstOrDefaultAsync(d => d.CCCD == vm.CCCD);

            if (docGia == null)
            {
                if (string.IsNullOrWhiteSpace(vm.HoTen) || string.IsNullOrWhiteSpace(vm.DiaChi))
                {
                    vm.Error = "Mượn lần đầu: cần nhập Họ tên và Địa chỉ.";
                    return View(vm);
                }
            }

            try
            {
                var soPhieu = await _loan.MuonSachAsync(vm.CCCD, vm.HoTen, vm.DiaChi, items);
                TempData["success"] = $"Mượn sách thành công! Số phiếu: {soPhieu}";
                return RedirectToAction("Phieu", new { id = soPhieu });
            }
            catch (Exception ex)
            {
                vm.Error = ex.Message;
                return View(vm);
            }
        }

        public async Task<IActionResult> Phieu(int id)
        {
            var pms = await _db.PhieuMuonSach
                .AsNoTracking()
                .Include(p => p.DocGia)
                .Include(p => p.ChiTiet)
                    .ThenInclude(ct => ct.Sach)
                .FirstOrDefaultAsync(p => p.SoPhieu == id);

            if (pms == null) return NotFound();
            return View(pms);
        }
    }
}
