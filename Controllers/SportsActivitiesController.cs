using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TermProject.Models;

namespace TermProject.Controllers
{
    public class SportsActivitiesController : Controller
    {
        private readonly WinterContext _context;

        public SportsActivitiesController(WinterContext context)
        {
            _context = context;
        }

        // GET: SportsActivities
        public async Task<IActionResult> Index()
        {
            return View(await _context.Events.ToListAsync());
        }

        // GET: SportsActivities/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sportsActivities = await _context.Events
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sportsActivities == null)
            {
                return NotFound();
            }

            return View(sportsActivities);
        }

        // GET: SportsActivities/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SportsActivities/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SportActivity,EquipmentType,EquipmentAmount,NumberOfPlayers,NumberOfTeams,Organizations,PracticeTime")] SportsActivities sportsActivities)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sportsActivities);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sportsActivities);
        }

        // GET: SportsActivities/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sportsActivities = await _context.Events.FindAsync(id);
            if (sportsActivities == null)
            {
                return NotFound();
            }
            return View(sportsActivities);
        }

        // POST: SportsActivities/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SportActivity,EquipmentType,EquipmentAmount,NumberOfPlayers,NumberOfTeams,Organizations,PracticeTime")] SportsActivities sportsActivities)
        {
            if (id != sportsActivities.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sportsActivities);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SportsActivitiesExists(sportsActivities.Id))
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
            return View(sportsActivities);
        }

        // GET: SportsActivities/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sportsActivities = await _context.Events
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sportsActivities == null)
            {
                return NotFound();
            }

            return View(sportsActivities);
        }

        // POST: SportsActivities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sportsActivities = await _context.Events.FindAsync(id);
            if (sportsActivities != null)
            {
                _context.Events.Remove(sportsActivities);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SportsActivitiesExists(int id)
        {
            return _context.Events.Any(e => e.Id == id);
        }
    }
}
