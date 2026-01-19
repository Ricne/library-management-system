using LMS.Data;
using LMS.Models.ViewModels.Admin;   
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly LmsDbContext _db;
        public DashboardController(LmsDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var now = DateTime.Now;

            var totalBooks = await _db.Sach.SumAsync(s => (int?)s.SoLuong) ?? 0;
            var totalMembers = await _db.DocGia.CountAsync();

            var borrowingNow = await _db.PhieuMuonSach.CountAsync(p => p.NgayTra == null);

            const int borrowLimitDays = 14;
            var overdue = await _db.PhieuMuonSach.CountAsync(p =>
                p.NgayTra == null && EF.Functions.DateDiffDay(p.NgayMuon, now) > borrowLimitDays
            );

            var fromMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-11);

            var rawMonthly = await _db.PhieuMuonSach
                .Where(p => p.NgayMuon >= fromMonth)
                .GroupBy(p => new { p.NgayMuon.Year, p.NgayMuon.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                .ToListAsync();

            var borrowMonthly = new int[12];
            var monthLabels = new string[12];

            for (int i = 0; i < 12; i++)
            {
                var m = fromMonth.AddMonths(i);
                monthLabels[i] = $"{m.Month:D2}/{m.Year}";
                borrowMonthly[i] = rawMonthly
                    .Where(x => x.Year == m.Year && x.Month == m.Month)
                    .Select(x => x.Count)
                    .FirstOrDefault();
            }

            var returned = await _db.PhieuMuonSach.CountAsync(p => p.NgayTra != null);
            var status = new[] { borrowingNow, overdue, returned };

            var topBooks = await _db.CT_PMS
                .Join(_db.Sach,
                    ct => ct.MaSach,
                    s => s.MaSach,
                    (ct, s) => new { ct, s })
                .GroupBy(x => new { x.s.MaSach, x.s.TenSach })
                .Select(g => new TopBookRow
                {
                    MaSach = g.Key.MaSach,
                    TenSach = g.Key.TenSach,
                    LuotMuon = g.Sum(x => x.ct.SoLuongMuon)
                })
                .OrderByDescending(x => x.LuotMuon)
                .Take(10)
                .ToListAsync();

            var topReaders = await _db.PhieuMuonSach
                .Join(_db.DocGia,
                    p => p.CCCD,
                    d => d.CCCD,
                    (p, d) => new { p, d })
                .GroupBy(x => new { x.d.CCCD, x.d.HoTen })
                .Select(g => new TopReaderRow
                {
                    CCCD = g.Key.CCCD,
                    HoTen = g.Key.HoTen,
                    SoPhieu = g.Count()
                })
                .OrderByDescending(x => x.SoPhieu)
                .Take(8)
                .ToListAsync();

            var vm = new DashboardVM
            {
                TotalBooks = totalBooks,
                TotalMembers = totalMembers,
                BorrowingNow = borrowingNow,
                Overdue = overdue,
                BorrowLimitDays = borrowLimitDays,
                BorrowMonthly = borrowMonthly,
                MonthLabels = monthLabels,
                Status = status,
                TopBooks = topBooks,
                TopReaders = topReaders
            };

            return View(vm);
        }
    }
}