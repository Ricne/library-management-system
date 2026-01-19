using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class ChuDe
    {
        [Key]
        public int MaChuDe { get; set; }

        [Required, StringLength(100)]
        public string TenChuDe { get; set; } = string.Empty;

        public ICollection<Sach> Sach { get; set; } = new List<Sach>();
    }
}
