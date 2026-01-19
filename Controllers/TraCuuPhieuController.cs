using LMS.Data;
using LMS.Models.ViewModels.MuonTra;
using LMS.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    public class TraCuuPhieuController : Controller
    {
        private readonly LmsDbContext _db;
        private readonly ILoanService _loan;

        public TraCuuPhieuController(LmsDbContext db, ILoanService loan)
        {
            _db = db;
            _loan = loan;
        }

        [HttpGet]
        public IActionResult Index() => View(new TraCuuPhieuVM());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(TraCuuPhieuVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var docGia = await _db.DocGia.AsNoTracking().FirstOrDefaultAsync(x => x.CCCD == vm.CCCD);
            if (docGia == null)
            {
                vm.Error = "Không tìm thấy độc giả với CCCD này. Nếu mượn lần đầu, hãy vào trang Đăng ký mượn.";
                return View(vm);
            }

            vm.HoTen = docGia.HoTen;
            vm.DiaChi = docGia.DiaChi;

            vm.Phieu = await _db.PhieuMuonSach
                .AsNoTracking()
                .Where(p => p.CCCD == vm.CCCD)
                .OrderByDescending(p => p.SoPhieu)
                .Select(p => new TraCuuPhieuRowVM
                {
                    SoPhieu = p.SoPhieu,
                    NgayMuon = p.NgayMuon,
                    NgayTra = p.NgayTra,
                    TrangThai = p.TrangThai,
                    TongSoSachMuon = _db.CT_PMS.Where(ct => ct.SoPhieu == p.SoPhieu).Sum(ct => ct.SoLuongMuon)
                })
                .ToListAsync();

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, string cccd)
        {
            var pms = await _db.PhieuMuonSach
                .AsNoTracking()
                .Include(p => p.DocGia)
                .Include(p => p.ChiTiet)
                    .ThenInclude(ct => ct.Sach)
                .FirstOrDefaultAsync(p => p.SoPhieu == id);

            if (pms == null) return NotFound();
            if (pms.CCCD != cccd) return Forbid();

            ViewBag.CCCD = cccd;
            return View(pms);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tra(int id, string cccd)
        {
            try
            {
                await _loan.TraSachAsync(id, cccd);
                TempData["success"] = $"Trả phiếu #{id} thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}