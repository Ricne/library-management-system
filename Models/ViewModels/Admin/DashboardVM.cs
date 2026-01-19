namespace LMS.Models.ViewModels.Admin
{
    public class DashboardVM
    {
        public int TotalBooks { get; set; }
        public int TotalMembers { get; set; }
        public int BorrowingNow { get; set; }
        public int Overdue { get; set; }
        public int BorrowLimitDays { get; set; }

        public int[] BorrowMonthly { get; set; } = Array.Empty<int>();
        public string[] MonthLabels { get; set; } = Array.Empty<string>();
        public int[] Status { get; set; } = Array.Empty<int>();

        public List<TopBookRow> TopBooks { get; set; } = new();
        public List<TopReaderRow> TopReaders { get; set; } = new();
    }

    public class TopBookRow
    {
        public int MaSach { get; set; }
        public string TenSach { get; set; } = "";
        public int LuotMuon { get; set; }
    }

    public class TopReaderRow
    {
        public string CCCD { get; set; } = "";
        public string HoTen { get; set; } = "";
        public int SoPhieu { get; set; }
    }
}