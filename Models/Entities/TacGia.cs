using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class TacGia
    {
        [Key]
        public int MaTG { get; set; }

        [Required, StringLength(50)]
        public string TenTG { get; set; } = string.Empty;

        public ICollection<Sach> Sach { get; set; } = new List<Sach>();
    }
}
