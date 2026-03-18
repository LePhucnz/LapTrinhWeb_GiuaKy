using System.ComponentModel.DataAnnotations;

namespace QLSinhVien.Models
{
    public class NganhHoc
    {
        [Key]
        public string? MaNganh { get; set; }
        public string? TenNganh { get; set; }

        public ICollection<SinhVien>? SinhViens { get; set; }
    }
}
