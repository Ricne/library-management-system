using LMS.Models.ViewModels.MuonTra;
using LMS.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Controllers
{
    public class TraSachController : Controller
    {
        private readonly ILoanService _loan;

        public TraSachController(ILoanService loan)
        {
            _loan = loan;
        }

        [HttpGet]
        public IActionResult Index() => View(new TraSachVM());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(TraSachVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            try
            {
                await _loan.TraSachAsync(vm.SoPhieu, vm.CCCD);
                TempData["success"] = "Trả sách thành công!";
                return RedirectToAction("Index", "Sach", new { action = "TraCuu" });
            }
            catch (Exception ex)
            {
                vm.Error = ex.Message;
                return View(vm);
            }
        }
    }
}
