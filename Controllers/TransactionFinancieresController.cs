using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using G_cabinetMedical.Data;
using G_cabinetMedical.Models;
using Microsoft.AspNetCore.Authorization;

namespace G_cabinetMedical.Controllers
{
    [Authorize]

    public class TransactionFinancieresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransactionFinancieresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TransactionFinancieres
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.TransactionFinancieres.Include(t => t.Patient);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: TransactionFinancieres/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transactionFinanciere = await _context.TransactionFinancieres
                .Include(t => t.Patient)
                .FirstOrDefaultAsync(m => m.TransactionFinanciereId == id);
            if (transactionFinanciere == null)
            {
                return NotFound();
            }

            return View(transactionFinanciere);
        }

        // GET: TransactionFinancieres/Create
        public IActionResult Create()
        {
            ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "PatientId");
            return View();
        }

        // POST: TransactionFinancieres/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TransactionFinanciereId,Montant,PatientId")] TransactionFinanciere transactionFinanciere)
        {
            if (ModelState.IsValid)
            {
                _context.Add(transactionFinanciere);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "PatientId", transactionFinanciere.PatientId);
            return View(transactionFinanciere);
        }

        // GET: TransactionFinancieres/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transactionFinanciere = await _context.TransactionFinancieres.FindAsync(id);
            if (transactionFinanciere == null)
            {
                return NotFound();
            }
            ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "PatientId", transactionFinanciere.PatientId);
            return View(transactionFinanciere);
        }

        // POST: TransactionFinancieres/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TransactionFinanciereId,Montant,PatientId")] TransactionFinanciere transactionFinanciere)
        {
            if (id != transactionFinanciere.TransactionFinanciereId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(transactionFinanciere);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TransactionFinanciereExists(transactionFinanciere.TransactionFinanciereId))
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
            ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "PatientId", transactionFinanciere.PatientId);
            return View(transactionFinanciere);
        }

        // GET: TransactionFinancieres/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transactionFinanciere = await _context.TransactionFinancieres
                .Include(t => t.Patient)
                .FirstOrDefaultAsync(m => m.TransactionFinanciereId == id);
            if (transactionFinanciere == null)
            {
                return NotFound();
            }

            return View(transactionFinanciere);
        }

        // POST: TransactionFinancieres/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var transactionFinanciere = await _context.TransactionFinancieres.FindAsync(id);
            if (transactionFinanciere != null)
            {
                _context.TransactionFinancieres.Remove(transactionFinanciere);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TransactionFinanciereExists(int id)
        {
            return _context.TransactionFinancieres.Any(e => e.TransactionFinanciereId == id);
        }
    }
}
