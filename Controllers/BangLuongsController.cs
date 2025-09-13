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
    public class BangLuongsController : Controller
    {
        private readonly QuanLyLuongContext _context;

        public BangLuongsController(QuanLyLuongContext context)
        {
            _context = context;
        }

        // GET: BangLuongs
        public async Task<IActionResult> Index()
        {
            return View(await _context.BangLuongs.ToListAsync());
        }

        // GET: BangLuongs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bangLuong = await _context.BangLuongs
                .FirstOrDefaultAsync(m => m.MaBangLuong == id);
            if (bangLuong == null)
            {
                return NotFound();
            }

            return View(bangLuong);
        }

        // GET: BangLuongs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BangLuongs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaBangLuong,Thang,Nam,NgayTinhLuong")] BangLuong bangLuong)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bangLuong);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(bangLuong);
        }

        // GET: BangLuongs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bangLuong = await _context.BangLuongs.FindAsync(id);
            if (bangLuong == null)
            {
                return NotFound();
            }
            return View(bangLuong);
        }

        // POST: BangLuongs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaBangLuong,Thang,Nam,NgayTinhLuong")] BangLuong bangLuong)
        {
            if (id != bangLuong.MaBangLuong)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bangLuong);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BangLuongExists(bangLuong.MaBangLuong))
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
            return View(bangLuong);
        }

        // GET: BangLuongs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bangLuong = await _context.BangLuongs
                .FirstOrDefaultAsync(m => m.MaBangLuong == id);
            if (bangLuong == null)
            {
                return NotFound();
            }

            return View(bangLuong);
        }

        // POST: BangLuongs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bangLuong = await _context.BangLuongs.FindAsync(id);
            if (bangLuong != null)
            {
                _context.BangLuongs.Remove(bangLuong);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BangLuongExists(int id)
        {
            return _context.BangLuongs.Any(e => e.MaBangLuong == id);
        }
    }
}
