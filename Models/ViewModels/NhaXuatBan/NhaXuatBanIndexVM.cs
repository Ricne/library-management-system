namespace LMS.Models.ViewModels.NhaXuatBan
{
    public class NhaXuatBanIndexVM
    {
        public string? Q { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int TotalItems { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

        public List<Entities.NhaXuatBan> Items { get; set; } = new();
    }
}
