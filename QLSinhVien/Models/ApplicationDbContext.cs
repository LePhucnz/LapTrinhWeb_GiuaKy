using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace QLSinhVien.Models;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
       : base(options)
    {
    }
    public DbSet<SinhVien> SinhViens { get; set; }
    public DbSet<NganhHoc> NganhHocs { get; set; }
    public DbSet<HocPhan> HocPhans { get; set; }

}