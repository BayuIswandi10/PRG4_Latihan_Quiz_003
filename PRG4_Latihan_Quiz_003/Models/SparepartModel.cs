using System.ComponentModel.DataAnnotations;

namespace PRG4_Latihan_Quiz_003.Models
{
    public class SparepartModel
    {
        [Key]
        [StringLength(10)]
        [Required(ErrorMessage = "Part Number harus terisi")]
        public string partNumber { get; set; }

        [StringLength(50)]
        public string partDesc { get; set; }

        [Required(ErrorMessage = "Mobil harus terisi")]
        public int idMobil { get; set; }

        [Required(ErrorMessage = "Stok harus terisi")]
        [Range(1, int.MaxValue, ErrorMessage = "Stok harus lebih dari 0")]
        public int stok { get; set; }

        [Required(ErrorMessage = "Status harus terisi")]
        [StringLength(20)]
        public string status { get; set; } = "Aktif";
    }
}
