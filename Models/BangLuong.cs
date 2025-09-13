using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyLuong.Models;

public partial class BangLuong
{
    [Key]
    [Display(Name = "Mã bảng lương")]
    public int MaBangLuong { get; set; }

    [Display(Name = "Tháng")]
    public int Thang { get; set; }

    [Display(Name = "Năm")]
    public int Nam { get; set; }

    [Display(Name = "Ngày tính lương")]
    public DateOnly NgayTinhLuong { get; set; }

    public virtual ICollection<ChiTietLuong> ChiTietLuongs { get; set; } = new List<ChiTietLuong>();
}
