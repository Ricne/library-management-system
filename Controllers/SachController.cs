using LMS.Data;
using LMS.Models.ViewModels.Sach;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    public class SachController : Controller
    {
        private readonly LmsDbContext _db;

        public SachController(LmsDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> TraCuu(string? q, int? chuDeId, int page = 1, int pageSize = 9)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 9;
            if (pageSize > 24) pageSize = 24;

            q = string.IsNullOrWhiteSpace(q) ? null : q.Trim();

            var chuDeList = await _db.ChuDe
                .AsNoTracking()
                .OrderBy(x => x.TenChuDe)
                .ToListAsync();

            var query = _db.Sach
                .AsNoTracking()
                .Include(s => s.NhaXuatBan)
                .Include(s => s.TacGia)
                .Include(s => s.ChuDe)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(s =>
                    s.TenSach.Contains(q) ||
                    s.TacGia!.TenTG.Contains(q) ||
                    s.NhaXuatBan!.TenNXB.Contains(q) ||
                    (s.ChuDe != null && s.ChuDe.TenChuDe.Contains(q)) ||
                    (s.NgonNgu != null && s.NgonNgu.Contains(q))
                );
            }

            if (chuDeId.HasValue)
            {
                query = query.Where(s => s.MaChuDe == chuDeId.Value);
            }

            var totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(s => s.MaSach)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SachTraCuuItemVM
                {
                    MaSach = s.MaSach,
                    TenSach = s.TenSach,
                    TenNXB = s.NhaXuatBan!.TenNXB,
                    TenTG = s.TacGia!.TenTG,
                    TenChuDe = s.ChuDe != null ? s.ChuDe.TenChuDe : null,
                    NgonNgu = s.NgonNgu,
                    SoLuong = s.SoLuong,
                    HinhAnh = s.HinhAnh
                })
                .ToListAsync();

            var topBorrowed = await _db.CT_PMS
                .AsNoTracking()
                .GroupBy(ct => ct.MaSach)
                .Select(g => new { MaSach = g.Key, TotalBorrowed = g.Sum(x => x.SoLuongMuon) })
                .OrderByDescending(x => x.TotalBorrowed)
                .Take(6)
                .Join(_db.Sach.AsNoTracking()
                        .Include(s => s.TacGia)
                        .Include(s => s.NhaXuatBan),
                    t => t.MaSach,
                    s => s.MaSach,
                    (t, s) => new SachTraCuuItemVM
                    {
                        MaSach = s.MaSach,
                        TenSach = s.TenSach,
                        TenTG = s.TacGia != null ? s.TacGia.TenTG : "",
                        TenNXB = s.NhaXuatBan != null ? s.NhaXuatBan.TenNXB : "",
                        SoLuong = s.SoLuong,
                        HinhAnh = s.HinhAnh,
                        TotalBorrowed = t.TotalBorrowed
                    })
                .ToListAsync();

            var newArrivals = await _db.Sach
                .AsNoTracking()
                .Include(s => s.TacGia)
                .OrderByDescending(s => s.MaSach)
                .Take(6)
                .Select(s => new SachTraCuuItemVM
                {
                    MaSach = s.MaSach,
                    TenSach = s.TenSach,
                    TenTG = s.TacGia != null ? s.TacGia.TenTG : "",
                    SoLuong = s.SoLuong,
                    HinhAnh = s.HinhAnh
                })
                .ToListAsync();

            var vm = new SachTraCuuVM
            {
                Q = q,
                ChuDeId = chuDeId,

                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                Items = items,

                ChuDeList = chuDeList,
                TopBorrowed = topBorrowed,
                NewArrivals = newArrivals
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var s = await _db.Sach
                .AsNoTracking()
                .Include(x => x.NhaXuatBan)
                .Include(x => x.TacGia)
                .Include(x => x.ChuDe)
                .Include(x => x.ViTri)
                .FirstOrDefaultAsync(x => x.MaSach == id);

            if (s == null) return NotFound();
            return View(s);
        }
    }
}