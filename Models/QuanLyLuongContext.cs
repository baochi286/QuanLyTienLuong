using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QuanLyLuong.Models;

public partial class QuanLyLuongContext : DbContext
{
    public QuanLyLuongContext()
    {
    }

    public QuanLyLuongContext(DbContextOptions<QuanLyLuongContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BangLuong> BangLuongs { get; set; }

    public virtual DbSet<BaoHiem> BaoHiems { get; set; }

    public virtual DbSet<ChiTietLuong> ChiTietLuongs { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<ThueTncn> ThueTncns { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-J3NO6AU;Database=QuanLyLuong;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BangLuong>(entity =>
        {
            entity.HasKey(e => e.MaBangLuong).HasName("PK__BangLuon__4592D91994429F60");

            entity.ToTable("BangLuong");
        });

        modelBuilder.Entity<BaoHiem>(entity =>
        {
            entity.HasKey(e => e.MaBh).HasName("PK__BaoHiem__272475A322A85F92");

            entity.ToTable("BaoHiem");

            entity.Property(e => e.MaBh).HasColumnName("MaBH");
            entity.Property(e => e.LoaiBaoHiem).HasMaxLength(50);
            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.MucDong).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.BaoHiems)
                .HasForeignKey(d => d.MaNv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BaoHiem__MaNV__3F466844");
        });

        modelBuilder.Entity<ChiTietLuong>(entity =>
        {
            entity.HasKey(e => e.MaChiTietLuong).HasName("PK__ChiTietL__26BE623698C5AC5E");

            entity.ToTable("ChiTietLuong");

            entity.Property(e => e.KhauTruBhxh)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("KhauTruBHXH");
            entity.Property(e => e.KhauTruThueTncn)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("KhauTruThueTNCN");
            entity.Property(e => e.LuongCoBan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.PhuCap).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Thuong).HasColumnType("decimal(18, 2)");
            //entity.Property(e => e.TongLuong).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.BangLuong).WithMany(p => p.ChiTietLuongs)
                .HasForeignKey(d => d.MaBangLuong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietLu__MaBan__3B75D760");

            entity.HasOne(d => d.NhanVien).WithMany(p => p.ChiTietLuongs)
                .HasForeignKey(d => d.MaNv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietLuo__MaNV__3C69FB99");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNv).HasName("PK__NhanVien__2725D70A6CA6D32E");

            entity.ToTable("NhanVien");

            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.ChucVu).HasMaxLength(100);
            entity.Property(e => e.DiaChi).HasMaxLength(250);
            entity.Property(e => e.GioiTinh).HasMaxLength(10);
            entity.Property(e => e.HoTen).HasMaxLength(200);
            entity.Property(e => e.PhongBan).HasMaxLength(100);
        });

        modelBuilder.Entity<ThueTncn>(entity =>
        {
            entity.HasKey(e => e.MaThue).HasName("PK__ThueTNCN__9CC2FDA3A069A189");

            entity.ToTable("ThueTNCN");

            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.SoTienKhauTru).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ThueSuat).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.ThueTncns)
                .HasForeignKey(d => d.MaNv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThueTNCN__MaNV__4222D4EF");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}