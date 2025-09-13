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
    public class ThueTncnsController : Controller
    {
        private readonly QuanLyLuongContext _context;

        public ThueTncnsController(QuanLyLuongContext context)
        {
            _context = context;
        }

        // GET: ThueTncns
        public async Task<IActionResult> Index()
        {
            var quanLyLuongContext = _context.ThueTncns.Include(t => t.MaNvNavigation);
            return View(await quanLyLuongContext.ToListAsync());
        }

        // GET: ThueTncns/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thueTncn = await _context.ThueTncns
                .Include(t => t.MaNvNavigation)
                .FirstOrDefaultAsync(m => m.MaThue == id);
            if (thueTncn == null)
            {
                return NotFound();
            }

            return View(thueTncn);
        }

        // GET: ThueTncns/Create
        public IActionResult Create()
        {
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


        // POST: ThueTncns/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaThue,MaNv,ThueSuat,SoTienKhauTru")] ThueTncn thueTncn)
        {
            if (ModelState.IsValid)
            {
                _context.Add(thueTncn);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            var nhanViens = _context.NhanViens
                .Select(nv => new
                {
                    MaNv = nv.MaNv,
                    Display = nv.MaNv + " - " + nv.HoTen
                })
                .ToList();
            ViewData["MaNv"] = new SelectList(nhanViens, "MaNv", "Display", thueTncn.MaNv);

            return View(thueTncn);
        }

        // GET: ThueTncns/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thueTncn = await _context.ThueTncns.FindAsync(id);
            if (thueTncn == null)
            {
                return NotFound();
            }
            var nhanViens = _context.NhanViens
                .Select(nv => new
                {
                    MaNv = nv.MaNv,
                    Display = nv.MaNv + " - " + nv.HoTen
                })
                .ToList();
            ViewData["MaNv"] = new SelectList(nhanViens, "MaNv", "Display", thueTncn.MaNv);

            return View(thueTncn);
        }

        // POST: ThueTncns/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaThue,MaNv,ThueSuat,SoTienKhauTru")] ThueTncn thueTncn)
        {
            if (id != thueTncn.MaThue)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(thueTncn);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ThueTncnExists(thueTncn.MaThue))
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
            var nhanViens = _context.NhanViens
                .Select(nv => new
                {
                    MaNv = nv.MaNv,
                    Display = nv.MaNv + " - " + nv.HoTen
                })
                .ToList();
            ViewData["MaNv"] = new SelectList(nhanViens, "MaNv", "Display", thueTncn.MaNv);

            return View(thueTncn);
        }

        // GET: ThueTncns/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thueTncn = await _context.ThueTncns
                .Include(t => t.MaNvNavigation)
                .FirstOrDefaultAsync(m => m.MaThue == id);
            if (thueTncn == null)
            {
                return NotFound();
            }

            return View(thueTncn);
        }

        // POST: ThueTncns/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var thueTncn = await _context.ThueTncns.FindAsync(id);
            if (thueTncn != null)
            {
                _context.ThueTncns.Remove(thueTncn);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ThueTncnExists(int id)
        {
            return _context.ThueTncns.Any(e => e.MaThue == id);
        }
    }
}