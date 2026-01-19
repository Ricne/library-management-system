namespace LMS.Models.ViewModels.Shared
{
    public class PaginationVM
    {
        public int Page { get; set; }
        public int TotalPages { get; set; }

        public string? Query { get; set; }
        public int PageSize { get; set; }
        public string BaseUrl { get; set; } = "";

        public int? ChuDeId { get; set; }
    }
}