using System;
using System.ComponentModel.DataAnnotations;

namespace PRG4_Latihan_Quiz_003.Models
{
    public class MobilModel
    {
        public int Id { get; set; } // Id Mobil otomatis

        [Required(ErrorMessage = "Nama Mobil Wajib diisi.")]
        [MaxLength(100, ErrorMessage = "Nama Mobil maksimal 100 karakter.")]
        public string NamaMobil { get; set; }

        [Required(ErrorMessage = "Jenis Mobil Wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Jenis Mobil maksimal 50 karakter.")]
        public string JenisMobil { get; set; }

        [Required(ErrorMessage = "Tanggal Produksi wajib diisi.")]
        [DataType(DataType.Date)]
        public DateTime TanggalProduksi { get; set; }

        [Required(ErrorMessage = "Merk Mobil Wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Merk Mobil maksimal 50 karakter.")]
        public string MerkMobil { get; set; }

        [Required(ErrorMessage = "Stok Wajib diisi.")]
        [Range(0, int.MaxValue, ErrorMessage = "Stok tidak boleh kurang dari 0.")]
        public int Stok { get; set; }

        [Required(ErrorMessage = "Harga Wajib diisi.")]
        [Range(0, int.MaxValue, ErrorMessage = "Harga tidak boleh kurang dari 0.")]
        public int Harga { get; set; }

        [Required(ErrorMessage = "Status Wajib diisi.")]
        [MaxLength(20, ErrorMessage = "Status maksimal 20 karakter.")]
        public string Status { get; set; } = "Aktif";
    }
}
