using LMS.Data;
using LMS.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ChuDeController : Controller
    {
        private readonly LmsDbContext _db;

        public ChuDeController(LmsDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index(string? q, int page = 1, int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;
            if (pageSize > 50) pageSize = 50;

            q = string.IsNullOrWhiteSpace(q) ? null : q.Trim();

            var query = _db.ChuDe.AsNoTracking().AsQueryable();

            if (q != null)
                query = query.Where(x => x.TenChuDe.Contains(q));

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.MaChuDe)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new LMS.Models.ViewModels.ChuDe.ChuDeIndexVM
            {
                Q = q,
                Page = page,
                PageSize = pageSize,
                TotalItems = total,
                Items = items
            };

            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var cd = await _db.ChuDe.AsNoTracking().FirstOrDefaultAsync(x => x.MaChuDe == id);
            if (cd == null) return NotFound();
            return View(cd);
        }

        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        [HttpGet]
        public IActionResult Create(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ChuDe model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            model.TenChuDe = model.TenChuDe.Trim();
            _db.ChuDe.Add(model);
            await _db.SaveChangesAsync();

            TempData["success"] = "Thêm chủ đề thành công!";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Edit(int id)
        {
            var cd = await _db.ChuDe.FindAsync(id);
            if (cd == null) return NotFound();
            return View(cd);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ChuDe model)
        {
            if (id != model.MaChuDe) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var cd = await _db.ChuDe.FindAsync(id);
            if (cd == null) return NotFound();

            cd.TenChuDe = model.TenChuDe.Trim();
            await _db.SaveChangesAsync();

            TempData["success"] = "Cập nhật chủ đề thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var cd = await _db.ChuDe.FindAsync(id);
            if (cd == null)
            {
                TempData["error"] = "Không tìm thấy chủ đề.";
                return RedirectToAction(nameof(Index));
            }

            var used = await _db.Sach.AnyAsync(s => s.MaChuDe == id);
            if (used)
            {
                TempData["error"] = "Không thể xóa: Chủ đề đang được sử dụng trong bảng Sách.";
                return RedirectToAction(nameof(Index));
            }

            _db.ChuDe.Remove(cd);
            await _db.SaveChangesAsync();

            TempData["success"] = "Xóa chủ đề thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}