using LMS.Models.Entities;

namespace LMS.Models.ViewModels.Sach
{
    public class SachTraCuuVM
    {
        public string? Q { get; set; }
        public int? ChuDeId { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 9;

        public int TotalItems { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

        public List<SachTraCuuItemVM> Items { get; set; } = new();

        public List<LMS.Models.Entities.ChuDe> ChuDeList { get; set; } = new();
        public List<SachTraCuuItemVM> TopBorrowed { get; set; } = new();
        public List<SachTraCuuItemVM> NewArrivals { get; set; } = new();
    }
}
