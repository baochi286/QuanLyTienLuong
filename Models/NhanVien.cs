using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyLuong.Models;

public partial class NhanVien
{
    [Key]
    public int MaNv { get; set; }

    [Display(Name = "Họ tên")]
    public string HoTen { get; set; } = null!;

    [Display(Name = "Ngày sinh")]
    public DateOnly? NgaySinh { get; set; }

    [Display(Name = "Giới tính")]
    public string? GioiTinh { get; set; }

    [Display(Name = "Địa chỉ")]
    public string? DiaChi { get; set; }

    [Display(Name = "Chức vụ")]
    public string? ChucVu { get; set; }

    [Display(Name = "Phòng ban")]
    public string? PhongBan { get; set; }

    [Display(Name = "Ngày vào làm")]
    public DateOnly? NgayVaoLam { get; set; }

    public virtual ICollection<BaoHiem> BaoHiems { get; set; } = new List<BaoHiem>();

    public virtual ICollection<ChiTietLuong> ChiTietLuongs { get; set; } = new List<ChiTietLuong>();

    public virtual ICollection<ThueTncn> ThueTncns { get; set; } = new List<ThueTncn>();
}
