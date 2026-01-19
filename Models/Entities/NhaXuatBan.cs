using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class NhaXuatBan
    {
        [Key]
        public int MaNXB { get; set; }

        [Required, StringLength(100)]
        public string TenNXB { get; set; } = string.Empty;

        public ICollection<Sach> Sach { get; set; } = new List<Sach>();
    }
}
