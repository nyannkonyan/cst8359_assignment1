using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using assignment1.Data;
using assignment1.Models;

namespace assignment1.Controllers
{
    public class PetProfilesController : Controller
    {
        private readonly ClinicContext _context;

        public PetProfilesController(ClinicContext context)
        {
            _context = context;
        }

        // GET: PetProfiles
        public async Task<IActionResult> Index()
        {
            var clinicContext = _context.PetProfiles.Include(p => p.Pet);
            return View(await clinicContext.ToListAsync());
        }

        // GET: PetProfiles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var petProfile = await _context.PetProfiles
                .Include(p => p.Pet)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (petProfile == null)
            {
                return NotFound();
            }

            return View(petProfile);
        }

        // GET: PetProfiles/Create
        public IActionResult Create()
        {
            ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name");
            return View();
        }

        // POST: PetProfiles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,PetId,VetNotes")] PetProfile petProfile)
        {
            if (ModelState.IsValid)
            {
                _context.Add(petProfile);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name", petProfile.PetId);
            return View(petProfile);
        }

        // GET: PetProfiles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var petProfile = await _context.PetProfiles.FindAsync(id);
            if (petProfile == null)
            {
                return NotFound();
            }
            ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name", petProfile.PetId);
            return View(petProfile);
        }

        // POST: PetProfiles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PetId,VetNotes")] PetProfile petProfile)
        {
            if (id != petProfile.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(petProfile);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PetProfileExists(petProfile.Id))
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
            ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name", petProfile.PetId);
            return View(petProfile);
        }

        // GET: PetProfiles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var petProfile = await _context.PetProfiles
                .Include(p => p.Pet)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (petProfile == null)
            {
                return NotFound();
            }

            return View(petProfile);
        }

        // POST: PetProfiles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var petProfile = await _context.PetProfiles.FindAsync(id);
            if (petProfile != null)
            {
                _context.PetProfiles.Remove(petProfile);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PetProfileExists(int id)
        {
            return _context.PetProfiles.Any(e => e.Id == id);
        }
    }
}
