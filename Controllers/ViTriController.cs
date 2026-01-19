using LMS.Data;
using LMS.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ViTriController : Controller
    {
        private readonly LmsDbContext _db;

        public ViTriController(LmsDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? q)
        {
            var query = _db.ViTri.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();

                if (int.TryParse(q, out var n))
                {
                    query = query.Where(x => x.SoDay == n || x.SoNgan == n || x.SoKe == n);
                }
                else
                {
                    query = query.Where(x =>
                        (x.SoDay + "-" + x.SoNgan + "-" + x.SoKe).Contains(q));
                }
            }

            var data = await query
                .OrderByDescending(x => x.MaVT)
                .ToListAsync();

            ViewBag.Q = q;
            return View(data);
        }

        public async Task<IActionResult> Details(int id)
        {
            var vt = await _db.ViTri.AsNoTracking().FirstOrDefaultAsync(x => x.MaVT == id);
            if (vt == null) return NotFound();
            return View(vt);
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
        public async Task<IActionResult> Create(ViTri model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            _db.ViTri.Add(model);
            await _db.SaveChangesAsync();

            TempData["success"] = "Thêm vị trí thành công!";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Edit(int id)
        {
            var vt = await _db.ViTri.FindAsync(id);
            if (vt == null) return NotFound();
            return View(vt);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ViTri model)
        {
            if (id != model.MaVT) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var vt = await _db.ViTri.FindAsync(id);
            if (vt == null) return NotFound();

            vt.SoDay = model.SoDay;
            vt.SoNgan = model.SoNgan;
            vt.SoKe = model.SoKe;

            await _db.SaveChangesAsync();
            TempData["success"] = "Cập nhật vị trí thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var vt = await _db.ViTri.FindAsync(id);
            if (vt == null)
            {
                TempData["error"] = "Không tìm thấy vị trí.";
                return RedirectToAction(nameof(Index));
            }

            var used = await _db.Sach.AnyAsync(s => s.MaVT == id);
            if (used)
            {
                TempData["error"] = "Không thể xóa: Vị trí đang được sử dụng trong bảng Sách.";
                return RedirectToAction(nameof(Index));
            }

            _db.ViTri.Remove(vt);
            await _db.SaveChangesAsync();

            TempData["success"] = "Xóa vị trí thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}