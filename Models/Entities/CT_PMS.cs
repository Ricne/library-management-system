using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class CT_PMS
    {
        public int SoPhieu { get; set; }
        public PhieuMuonSach? PhieuMuonSach { get; set; }

        public int MaSach { get; set; }
        public Sach? Sach { get; set; }

        [Range(1, int.MaxValue)]
        public int SoLuongMuon { get; set; }
    }
}
