using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class ViTri
    {
        [Key]
        public int MaVT { get; set; }

        [Required]
        public int SoDay { get; set; }

        [Required]
        public int SoNgan { get; set; }

        [Required]
        public int SoKe { get; set; }

        public ICollection<Sach> Sach { get; set; } = new List<Sach>();
    }
}
