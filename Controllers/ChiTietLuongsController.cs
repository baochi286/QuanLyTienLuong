using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyLuong.Models;

namespace QuanLyLuong.Controllers
{
    public class ChiTietLuongsController : Controller
    {
        private readonly QuanLyLuongContext _context;

        public ChiTietLuongsController(QuanLyLuongContext context)
        {
            _context = context;
        }

        // GET: ChiTietLuongs
        public async Task<IActionResult> Index()
        {
            var quanLyLuongContext = _context.ChiTietLuongs.Include(c => c.BangLuong).Include(c => c.NhanVien);
            return View(await quanLyLuongContext.ToListAsync());
        }

        // GET: ChiTietLuongs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chiTietLuong = await _context.ChiTietLuongs
                .Include(c => c.BangLuong)
                .Include(c => c.NhanVien)
                .FirstOrDefaultAsync(m => m.MaChiTietLuong == id);
            if (chiTietLuong == null)
            {
                return NotFound();
            }

            return View(chiTietLuong);
        }

        // GET: ChiTietLuongs/Create
        public IActionResult Create()
        {
            // Dropdown Bảng lương (có thể hiển thị "MaBangLuong - Tháng")
            var bangLuongs = _context.BangLuongs
                .Select(b => new
                {
                    MaBangLuong = b.MaBangLuong,
                    Display = b.MaBangLuong + " - Tháng " + b.Thang
                })
                .ToList();
            ViewData["MaBangLuong"] = new SelectList(bangLuongs, "MaBangLuong", "Display");

            // Dropdown Nhân viên (hiển thị MaNv - TenNv)
            var nhanViens = _context.NhanViens
                .Select(nv => new
                {
                    MaNv = nv.MaNv,
                    Display = nv.MaNv + " - " + nv.HoTen
                })
                .ToList();
            ViewData["MaNv"] = new SelectList(nhanViens, "MaNv", "Display");

            return View();
        }
        // POST: ChiTietLuongs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaChiTietLuong,MaBangLuong,MaNv,LuongCoBan,PhuCap,Thuong,KhauTruBhxh,KhauTruThueTncn")] ChiTietLuong chiTietLuong) //,TongLuong
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                throw new Exception("ModelState invalid: " + errors);
            }

            // Nếu hợp lệ thì thêm vào DB
            _context.Add(chiTietLuong);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


            ViewData["MaBangLuong"] = new SelectList(_context.BangLuongs, "MaBangLuong", "MaBangLuong", chiTietLuong.MaBangLuong);
            ViewData["MaNv"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", chiTietLuong.MaNv);
            return View(chiTietLuong);
        }

        // GET: ChiTietLuongs/Edit/5
        // GET: ChiTietLuongs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chiTietLuong = await _context.ChiTietLuongs.FindAsync(id);
            if (chiTietLuong == null)
            {
                return NotFound();
            }

            var bangLuongs = _context.BangLuongs
                .Select(b => new
                {
                    MaBangLuong = b.MaBangLuong,
                    Display = b.MaBangLuong + " - Tháng " + b.Thang
                })
                .ToList();
            ViewData["MaBangLuong"] = new SelectList(bangLuongs, "MaBangLuong", "Display", chiTietLuong.MaBangLuong);

            var nhanViens = _context.NhanViens
                .Select(nv => new
                {
                    MaNv = nv.MaNv,
                    Display = nv.MaNv + " - " + nv.HoTen
                })
                .ToList();
            ViewData["MaNv"] = new SelectList(nhanViens, "MaNv", "Display", chiTietLuong.MaNv);

            return View(chiTietLuong);
        }


        // POST: ChiTietLuongs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaChiTietLuong,MaBangLuong,MaNv,LuongCoBan,PhuCap,Thuong,KhauTruBhxh,KhauTruThueTncn")] ChiTietLuong chiTietLuong) //,TongLuong
        {
            if (id != chiTietLuong.MaChiTietLuong)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chiTietLuong);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChiTietLuongExists(chiTietLuong.MaChiTietLuong))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaBangLuong"] = new SelectList(_context.BangLuongs, "MaBangLuong", "MaBangLuong", chiTietLuong.MaBangLuong);
            ViewData["MaNv"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", chiTietLuong.MaNv);
            return View(chiTietLuong);
        }

        // GET: ChiTietLuongs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chiTietLuong = await _context.ChiTietLuongs
                .Include(c => c.BangLuong)
                .Include(c => c.NhanVien)
                .FirstOrDefaultAsync(m => m.MaChiTietLuong == id);
            if (chiTietLuong == null)
            {
                return NotFound();
            }

            return View(chiTietLuong);
        }

        // POST: ChiTietLuongs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chiTietLuong = await _context.ChiTietLuongs.FindAsync(id);
            if (chiTietLuong != null)
            {
                _context.ChiTietLuongs.Remove(chiTietLuong);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChiTietLuongExists(int id)
        {
            return _context.ChiTietLuongs.Any(e => e.MaChiTietLuong == id);
        }
    }
}