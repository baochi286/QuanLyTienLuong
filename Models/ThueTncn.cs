using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyLuong.Models;

public partial class ThueTncn
{
    [Key]
    [Display(Name = "Mã thuế")]
    public int MaThue { get; set; }

    [Display(Name = "Mã nhân viên")]
    public int MaNv { get; set; }

    [Display(Name = "Thuế suất (%)")]
    public decimal ThueSuat { get; set; }

    [Display(Name = "Số tiền khấu trừ")]
    [DataType(DataType.Currency)]
    public decimal SoTienKhauTru { get; set; }

    [Display(Name = "Nhân viên")]
    public virtual NhanVien? MaNvNavigation { get; set; }
}
