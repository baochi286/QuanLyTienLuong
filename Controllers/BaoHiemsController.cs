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
    public class BaoHiemsController : Controller
    {
        private readonly QuanLyLuongContext _context;

        public BaoHiemsController(QuanLyLuongContext context)
        {
            _context = context;
        }

        // GET: BaoHiems
        public async Task<IActionResult> Index()
        {
            var quanLyLuongContext = _context.BaoHiems.Include(b => b.MaNvNavigation);
            return View(await quanLyLuongContext.ToListAsync());
        }

        // GET: BaoHiems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var baoHiem = await _context.BaoHiems
                .Include(b => b.MaNvNavigation)
                .FirstOrDefaultAsync(m => m.MaBh == id);
            if (baoHiem == null)
            {
                return NotFound();
            }

            return View(baoHiem);
        }

        // GET: BaoHiems/Create
        // GET: BaoHiems/Create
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


        // POST: BaoHiems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaNv,LoaiBaoHiem,MucDong")] BaoHiem baoHiem) //MaBh,
        {
            // --- DEBUG: kiểm tra ModelState ---
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                throw new Exception("ModelState invalid: " + errors);
            }
            // --- END DEBUG ---
            if (ModelState.IsValid)
            {
                _context.Add(baoHiem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaNv"] = new SelectList(
                _context.NhanViens
                    .Select(nv => new { nv.MaNv, Display = nv.MaNv + " - " + nv.HoTen })
                    .ToList(),
                "MaNv", "Display", baoHiem.MaNv);

            return View(baoHiem);
        }

        // GET: BaoHiems/Edit/5
        // GET: BaoHiems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var baoHiem = await _context.BaoHiems.FindAsync(id);
            if (baoHiem == null)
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

            ViewData["MaNv"] = new SelectList(nhanViens, "MaNv", "Display", baoHiem.MaNv);
            return View(baoHiem);
        }


        // POST: BaoHiems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaBh,MaNv,LoaiBaoHiem,MucDong")] BaoHiem baoHiem)
        {
            if (id != baoHiem.MaBh)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(baoHiem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BaoHiemExists(baoHiem.MaBh))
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
            ViewData["MaNv"] = new SelectList(
                _context.NhanViens
                    .Select(nv => new { nv.MaNv, Display = nv.MaNv + " - " + nv.HoTen })
                    .ToList(),
                "MaNv", "Display", baoHiem.MaNv);

            return View(baoHiem);
        }

        // GET: BaoHiems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var baoHiem = await _context.BaoHiems
                .Include(b => b.MaNvNavigation)
                .FirstOrDefaultAsync(m => m.MaBh == id);
            if (baoHiem == null)
            {
                return NotFound();
            }

            return View(baoHiem);
        }

        // POST: BaoHiems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var baoHiem = await _context.BaoHiems.FindAsync(id);
            if (baoHiem != null)
            {
                _context.BaoHiems.Remove(baoHiem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BaoHiemExists(int id)
        {
            return _context.BaoHiems.Any(e => e.MaBh == id);
        }
    }
}