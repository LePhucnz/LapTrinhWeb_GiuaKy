using System.ComponentModel.DataAnnotations;

namespace QLSinhVien.Models
{
    public class HocPhan
    {
        [Key]
        public string? MaHP { get; set; }
        public string? TenHP { get; set; }
        public int SoTinChi { get; set; }
    }
}
