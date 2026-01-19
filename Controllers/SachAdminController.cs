using LMS.Data;
using LMS.Models.Entities;
using LMS.Models.ViewModels.Sach;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SachAdminController : Controller
    {
        private readonly LmsDbContext _db;
        private readonly IWebHostEnvironment _env;

        public SachAdminController(LmsDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index(string? q, int page = 1, int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;
            if (pageSize > 50) pageSize = 50;

            var query = _db.Sach
                .AsNoTracking()
                .Include(s => s.NhaXuatBan)
                .Include(s => s.TacGia)
                .Include(s => s.ChuDe)
                .Include(s => s.ViTri)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(s =>
                    s.TenSach.Contains(q) ||
                    s.NhaXuatBan!.TenNXB.Contains(q) ||
                    s.TacGia!.TenTG.Contains(q) ||
                    (s.ChuDe != null && s.ChuDe.TenChuDe.Contains(q)) ||
                    (s.NgonNgu != null && s.NgonNgu.Contains(q))
                );
            }

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(s => s.MaSach)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SachListItemVM
                {
                    MaSach = s.MaSach,
                    TenSach = s.TenSach,
                    TenNXB = s.NhaXuatBan!.TenNXB,
                    TenTG = s.TacGia!.TenTG,
                    TenChuDe = s.ChuDe != null ? s.ChuDe.TenChuDe : null,
                    ViTriText = s.ViTri != null ? $"D{s.ViTri.SoDay}-N{s.ViTri.SoNgan}-K{s.ViTri.SoKe}" : null,
                    NgonNgu = s.NgonNgu,
                    SoLuong = s.SoLuong,
                    HinhAnh = s.HinhAnh
                })
                .ToListAsync();

            var vm = new SachIndexVM
            {
                Q = q,
                Page = page,
                PageSize = pageSize,
                TotalItems = total,
                Items = items
            };

            return View(vm);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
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

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Create()
        {
            var vm = new SachFormVM();
            await LoadDropdowns(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SachFormVM vm)
        {
            await LoadDropdowns(vm);
            if (!ModelState.IsValid) return View(vm);

            string? fileName = null;
            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                fileName = await SaveImage(vm.ImageFile);
            }

            var entity = new Sach
            {
                TenSach = vm.TenSach.Trim(),
                MaNXB = vm.MaNXB,
                MaTG = vm.MaTG,
                MaChuDe = vm.MaChuDe,
                MaVT = vm.MaVT,
                MoTa = vm.MoTa,
                HinhAnh = fileName,
                NgonNgu = vm.NgonNgu,
                SoLuong = vm.SoLuong
            };

            _db.Sach.Add(entity);
            await _db.SaveChangesAsync();

            TempData["success"] = "Thêm sách thành công!";
            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var s = await _db.Sach.FindAsync(id);
            if (s == null) return NotFound();

            var vm = new SachFormVM
            {
                MaSach = s.MaSach,
                TenSach = s.TenSach,
                MaNXB = s.MaNXB,
                MaTG = s.MaTG,
                MaChuDe = s.MaChuDe,
                MaVT = s.MaVT,
                MoTa = s.MoTa,
                NgonNgu = s.NgonNgu,
                SoLuong = s.SoLuong,
                ExistingImage = s.HinhAnh
            };

            await LoadDropdowns(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SachFormVM vm)
        {
            if (vm.MaSach != id) return BadRequest();

            await LoadDropdowns(vm);
            if (!ModelState.IsValid) return View(vm);

            var s = await _db.Sach.FindAsync(id);
            if (s == null) return NotFound();

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                s.HinhAnh = await SaveImage(vm.ImageFile);
            }

            s.TenSach = vm.TenSach.Trim();
            s.MaNXB = vm.MaNXB;
            s.MaTG = vm.MaTG;
            s.MaChuDe = vm.MaChuDe;
            s.MaVT = vm.MaVT;
            s.MoTa = vm.MoTa;
            s.NgonNgu = vm.NgonNgu;
            s.SoLuong = vm.SoLuong;

            await _db.SaveChangesAsync();

            TempData["success"] = "Cập nhật sách thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var s = await _db.Sach.FindAsync(id);
            if (s == null)
            {
                TempData["error"] = "Không tìm thấy sách.";
                return RedirectToAction(nameof(Index));
            }

            var used = await _db.CT_PMS.AnyAsync(x => x.MaSach == id);
            if (used)
            {
                TempData["error"] = "Không thể xóa: Sách đã phát sinh trong chi tiết phiếu mượn.";
                return RedirectToAction(nameof(Index));
            }

            _db.Sach.Remove(s);
            await _db.SaveChangesAsync();

            TempData["success"] = "Xóa sách thành công!";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns(SachFormVM vm)
        {
            vm.NhaXuatBanList = await _db.NhaXuatBan.AsNoTracking()
                .OrderBy(x => x.TenNXB)
                .Select(x => new SelectListItem { Value = x.MaNXB.ToString(), Text = x.TenNXB })
                .ToListAsync();

            vm.TacGiaList = await _db.TacGia.AsNoTracking()
                .OrderBy(x => x.TenTG)
                .Select(x => new SelectListItem { Value = x.MaTG.ToString(), Text = x.TenTG })
                .ToListAsync();

            vm.ChuDeList = await _db.ChuDe.AsNoTracking()
                .OrderBy(x => x.TenChuDe)
                .Select(x => new SelectListItem { Value = x.MaChuDe.ToString(), Text = x.TenChuDe })
                .ToListAsync();

            vm.ViTriList = await _db.ViTri.AsNoTracking()
                .OrderBy(x => x.MaVT)
                .Select(x => new SelectListItem
                {
                    Value = x.MaVT.ToString(),
                    Text = $"Dãy {x.SoDay} - Ngăn {x.SoNgan} - Kệ {x.SoKe}"
                })
                .ToListAsync();

            vm.ChuDeList.Insert(0, new SelectListItem { Value = "", Text = "-- (Không chọn) --" });
            vm.ViTriList.Insert(0, new SelectListItem { Value = "", Text = "-- (Không chọn) --" });
        }

        private async Task<string> SaveImage(IFormFile file)
        {
            var uploads = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            var ext = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid():N}{ext}";
            var path = Path.Combine(uploads, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }
    }
}