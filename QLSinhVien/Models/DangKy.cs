using System.ComponentModel.DataAnnotations;

namespace QLSinhVien.Models
{
    public class DangKy
    {
        [Key]
        public string MaDK { get; set; }
        public DateTime NgayDK { get; set; }

        public string MaSV { get; set; }
        public SinhVien SinhVien { get; set; }

        public ICollection<ChiTietDangKy> ChiTietDangKys { get; set; }

    }
}
