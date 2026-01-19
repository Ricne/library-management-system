using LMS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PhieuMuonSachController : Controller
    {
        private readonly LmsDbContext _db;

        public PhieuMuonSachController(LmsDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? q, string? status, int page = 1, int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;
            if (pageSize > 50) pageSize = 50;

            var query = _db.PhieuMuonSach
                .AsNoTracking()
                .Include(p => p.DocGia)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(p =>
                    p.CCCD.Contains(q) ||
                    (p.DocGia != null && (p.DocGia.HoTen.Contains(q) || p.DocGia.DiaChi.Contains(q))) ||
                    p.SoPhieu.ToString().Contains(q)
                );
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status == "dangmuon") query = query.Where(p => p.TrangThai == "Đang mượn");
                if (status == "datra") query = query.Where(p => p.TrangThai == "Đã trả");
            }

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(p => p.SoPhieu)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new
                {
                    p.SoPhieu,
                    p.CCCD,
                    HoTen = p.DocGia != null ? p.DocGia.HoTen : "",
                    p.NgayMuon,
                    p.NgayTra,
                    p.TrangThai
                })
                .ToListAsync();

            ViewBag.Q = q;
            ViewBag.Status = status;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Total = total;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);

            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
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