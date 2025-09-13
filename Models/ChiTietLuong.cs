using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyLuong.Models;

public partial class ChiTietLuong
{
    public int MaChiTietLuong { get; set; }

    public int MaBangLuong { get; set; }

    public int MaNv { get; set; }



    [Display(Name = "Lương cơ bản")]
    public decimal LuongCoBan { get; set; }

    [Display(Name = "Phụ cấp")]
    public decimal? PhuCap { get; set; }

    [Display(Name = "Thưởng")]
    public decimal? Thuong { get; set; }

    [Display(Name = "Khấu trừ BHXH")]
    public decimal? KhauTruBhxh { get; set; }

    [Display(Name = "Khấu trừ Thuế TNCN")]
    public decimal? KhauTruThueTncn { get; set; }


//public decimal? TongLuong { get; set; }

//public virtual BangLuong BangLuong { get; set; } = null!;

// public virtual NhanVien NhanVien { get; set; } = null!;
// Navigation properties -> cho phép null
[ForeignKey("MaBangLuong")]
    public virtual BangLuong? BangLuong { get; set; }

    [ForeignKey("MaNv")]
    public virtual NhanVien? NhanVien { get; set; }
    [NotMapped] // <- Bỏ qua EF mapping
    public decimal TongLuong => LuongCoBan
                            + (Thuong ?? 0)
                            + (PhuCap ?? 0)
                            - (KhauTruBhxh ?? 0)
                            - (KhauTruThueTncn ?? 0);

}