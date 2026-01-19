using LMS.Models.Entities;

namespace LMS.Models.ViewModels.ChuDe
{
    public class ChuDeIndexVM
    {
        public string? Q { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalItems { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

        public List<Entities.ChuDe> Items { get; set; } = new();
    }
}
