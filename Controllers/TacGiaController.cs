using LMS.Data;
using LMS.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TacGiaController : Controller
    {
        private readonly LmsDbContext _db;

        public TacGiaController(LmsDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? q)
        {
            var query = _db.TacGia.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(x => x.TenTG.Contains(q));
            }

            var data = await query.OrderByDescending(x => x.MaTG).ToListAsync();
            ViewBag.Q = q;
            return View(data);
        }

        public async Task<IActionResult> Details(int id)
        {
            var tg = await _db.TacGia.AsNoTracking().FirstOrDefaultAsync(x => x.MaTG == id);
            if(tg == null)
            {
                return NotFound();
            }
            return View(tg);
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
        public async Task<IActionResult> Create(TacGia model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            model.TenTG = model.TenTG.Trim();
            _db.TacGia.Add(model);
            await _db.SaveChangesAsync();

            TempData["success"] = "Thêm tác giả thành công!";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }


        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Edit(int id)
        {
            var tg = await _db.TacGia.FindAsync(id);
            if(tg == null)
            {
                return NotFound();
            }
            return View(tg);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TacGia model)
        {
            if(id != model.MaTG)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var tg = await _db.TacGia.FindAsync(id);
            if(tg == null)
            {
                return NotFound();
            }

            tg.TenTG = model.TenTG.Trim();
            await _db.SaveChangesAsync();

            TempData["success"] = "Cập nhật tác giả thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var tg = await _db.TacGia.FindAsync(id);
            if (tg == null)
            {
                TempData["error"] = "Không tìm thấy tác giả.";
                return RedirectToAction(nameof(Index));
            }

            var used = await _db.Sach.AnyAsync(s => s.MaTG == id);
            if (used)
            {
                TempData["error"] = "Không thể xóa: Tác giả đang được sử dụng trong bảng Sách.";
                return RedirectToAction(nameof(Index));
            }

            _db.TacGia.Remove(tg);
            await _db.SaveChangesAsync();

            TempData["success"] = "Xóa tác giả thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}
