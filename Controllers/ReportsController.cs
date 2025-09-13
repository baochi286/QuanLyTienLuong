using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyLuong.Models;

namespace QuanLyLuong.Controllers
{
    public class ReportsController : Controller
    {
        private readonly QuanLyLuongContext _context;

        public ReportsController(QuanLyLuongContext context)
        {
            _context = context;
        }

        // GET: /Reports
        public IActionResult Index()
        {
            ViewData["NhanVienList"] = new SelectList(_context.NhanViens, "MaNv", "HoTen");
            return View();
        }

        // GET: /Reports/Payslip?maNv=1&thang=8&nam=2025
        public async Task<IActionResult> Payslip(int maNv, int thang, int nam)
        {
            // Lấy chi tiết lương cho nhân viên trong tháng-năm
            var chi = await _context.ChiTietLuongs
                .Include(c => c.NhanVien)
                .Include(c => c.BangLuong)
                .Where(c => c.MaNv == maNv && c.BangLuong.Thang == thang && c.BangLuong.Nam == nam)
                .FirstOrDefaultAsync();

            if (chi == null)
                return NotFound();

            return PartialView("_Payslip", chi); // trả partial view
        }

        // GET: /Reports/MonthlyReport?thang=8&nam=2025
        public async Task<IActionResult> MonthlyReport(int thang, int nam)
        {
            var data = await _context.ChiTietLuongs
                .Include(c => c.NhanVien)
                .Include(c => c.BangLuong)
                .Where(c => c.BangLuong.Thang == thang && c.BangLuong.Nam == nam)
                .Select(c => new
                {
                    c.MaChiTietLuong,
                    c.MaNv,
                    HoTen = c.NhanVien.HoTen,
                    c.LuongCoBan,
                    c.PhuCap,
                    c.Thuong,
                    KhauTru = (c.KhauTruBhxh ?? 0) + (c.KhauTruThueTncn ?? 0),
                    Tong = (c.LuongCoBan + (c.PhuCap ?? 0) + (c.Thuong ?? 0) - ((c.KhauTruBhxh ?? 0) + (c.KhauTruThueTncn ?? 0)))
                })
                .ToListAsync();

            return Json(data); // trả JSON cho DataTable/chart (hoặc bạn có thể trả View nếu muốn)
        }

        // GET: /Reports/ByDepartment?thang=8&nam=2025
        public async Task<IActionResult> ByDepartment(int thang, int nam)
        {
            var report = await _context.ChiTietLuongs
                .Include(c => c.NhanVien)
                .Include(c => c.BangLuong)
                .Where(c => c.BangLuong.Thang == thang && c.BangLuong.Nam == nam)
                .GroupBy(c => c.NhanVien.PhongBan)
                .Select(g => new
                {
                    PhongBan = g.Key,
                    SoNhanVien = g.Count(),
                    TongChiPhi = g.Sum(x => x.LuongCoBan + (x.PhuCap ?? 0) + (x.Thuong ?? 0) - ((x.KhauTruBhxh ?? 0) + (x.KhauTruThueTncn ?? 0))) // nếu TongLuong là tính động, EF sẽ không biết; bạn có thể sum components
                })
                .ToListAsync();

            return Json(report);
        }
    }
}