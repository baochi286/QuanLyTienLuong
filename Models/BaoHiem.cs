using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyLuong.Models;

public partial class BaoHiem
{
    [Key]
    [Display(Name = "Mã bảo hiểm")]
    public int MaBh { get; set; }

    [Display(Name = "Mã nhân viên")]
    public int MaNv { get; set; }

    [Required(ErrorMessage = "Loại bảo hiểm không được để trống")]
    [Display(Name = "Loại bảo hiểm")]
    public string LoaiBaoHiem { get; set; } = null!;

    [Display(Name = "Mức đóng")]
    [DataType(DataType.Currency)]
    public decimal MucDong { get; set; }

    [Display(Name = "Nhân viên")]
    public virtual NhanVien? MaNvNavigation { get; set; }
}
