using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuanLyLuong.Models; // nơi chứa ApplicationUser, NhanVien, BangLuong...
namespace QuanLyLuong.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser> // nếu dùng Identity
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<BangLuong> BangLuongs { get; set; }
        public DbSet<ChiTietLuong> ChiTietLuongs { get; set; }
        public DbSet<BaoHiem> BaoHiems { get; set; }
        public DbSet<ThueTncn> ThueTncns { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // thiết lập khóa ngoại, index, constraints nếu cần
            builder.Entity<ChiTietLuong>()
                   .HasOne(c => c.NhanVien)
                   .WithMany(n => n.ChiTietLuongs)
                   .HasForeignKey(c => c.MaNv);

            builder.Entity<ChiTietLuong>()
                   .HasOne(c => c.BangLuong)
                   .WithMany(b => b.ChiTietLuongs)
                   .HasForeignKey(c => c.MaBangLuong);
        }
    }
}