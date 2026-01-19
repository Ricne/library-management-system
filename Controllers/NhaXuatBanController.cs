using LMS.Data;
using LMS.Models.Entities;
using LMS.Models.ViewModels.NhaXuatBan;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class NhaXuatBanController : Controller
    {
        private readonly LmsDbContext _db;

        public NhaXuatBanController(LmsDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? q, int page = 1, int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;
            if (pageSize > 50) pageSize = 50;

            q = string.IsNullOrWhiteSpace(q) ? null : q.Trim();

            var query = _db.NhaXuatBan
                .AsNoTracking()
                .AsQueryable();

            if (q != null)
            {
                query = query.Where(x => x.TenNXB.Contains(q));
            }

            var totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.MaNXB)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new NhaXuatBanIndexVM
            {
                Q = q,
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                Items = items
            };

            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var nxb = await _db.NhaXuatBan.AsNoTracking().FirstOrDefaultAsync(x => x.MaNXB == id);
            if (nxb == null) return NotFound();
            return View(nxb);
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
        public async Task<IActionResult> Create(NhaXuatBan model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            model.TenNXB = model.TenNXB.Trim();
            _db.NhaXuatBan.Add(model);
            await _db.SaveChangesAsync();

            TempData["success"] = "Thêm NXB thành công!";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var nxb = await _db.NhaXuatBan.FindAsync(id);
            if (nxb == null) return NotFound();
            return View(nxb);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Edit(int id, NhaXuatBan model)
        {
            if (id != model.MaNXB) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var nxb = await _db.NhaXuatBan.FindAsync(id);
            if (nxb == null) return NotFound();

            nxb.TenNXB = model.TenNXB.Trim();
            await _db.SaveChangesAsync();

            TempData["success"] = "Cập nhật thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var nxb = await _db.NhaXuatBan.FindAsync(id);
            if (nxb == null)
            {
                TempData["error"] = "Không tìm thấy nhà xuất bản.";
                return RedirectToAction(nameof(Index));
            }

            var used = await _db.Sach.AnyAsync(s => s.MaNXB == id);
            if (used)
            {
                TempData["error"] = "Không thể xóa: Nhà xuất bản đang được sử dụng trong bảng Sách.";
                return RedirectToAction(nameof(Index));
            }

            _db.NhaXuatBan.Remove(nxb);
            await _db.SaveChangesAsync();

            TempData["success"] = "Xóa thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}
