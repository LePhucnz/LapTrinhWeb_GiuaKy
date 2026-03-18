using System.ComponentModel.DataAnnotations;

namespace QLSinhVien.Models
{
    public class SinhVien
    {
        [Key]
        public string? MaSV { get; set; }

        public string? HoTen { get; set; }
        public string? GioiTinh { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? Hinh { get; set; }
        public string? MaNganh { get; set; }

        public NganhHoc? NganhHoc { get; set; }
    }
}