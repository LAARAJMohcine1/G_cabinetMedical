using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using G_cabinetMedical.Data;
using G_cabinetMedical.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;

namespace G_cabinetMedical.Controllers
{
    [Authorize]
    public class DossierMedicalsController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public DossierMedicalsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: DossierMedicals
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.DossierMedicals.Include(d => d.Patient);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: DossierMedicals/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dossierMedical = await _context.DossierMedicals
                .Include(d => d.Patient)
                .FirstOrDefaultAsync(m => m.DossierMedicalId == id);
            if (dossierMedical == null)
            {
                return NotFound();
            }

            return View(dossierMedical);
        }

        // GET: DossierMedicals/Create
        public IActionResult Create()
        {
            ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "PatientId");
            return View();
        }

        // POST: DossierMedicals/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DossierMedical dossierMedical, IFormFile uploadedFile)
        {
            if (ModelState.IsValid)
            {
                // Handle file upload logic
                if (uploadedFile != null && uploadedFile.Length > 0)
                {
                    // Generate a unique file name
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(uploadedFile.FileName);

                    // Set the file path
                    dossierMedical.FilePath = fileName;

                    // Combine the file path with the wwwroot folder or your desired location
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);

                    // Save the file to the specified location
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await uploadedFile.CopyToAsync(stream);
                    }
                }

                // Add the DossierMedical to the database
                _context.Add(dossierMedical);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            return View(dossierMedical);
        }

        // POST: DossierMedicals/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dossierMedical = await _context.DossierMedicals.FindAsync(id);
            if (dossierMedical == null)
            {
                return NotFound();
            }

            ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "PatientId", dossierMedical.PatientId);
            return View(dossierMedical);
        }

        // POST: DossierMedical/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DossierMedicalId,PatientId,UploadedFile,FilePath")] DossierMedical dossierMedical, IFormFile uploadedFile)
        {
            if (id != dossierMedical.DossierMedicalId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Handle file upload logic
                    if (uploadedFile != null && uploadedFile.Length > 0)
                    {
                        // Generate a unique file name
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(uploadedFile.FileName);

                        // Set the file path
                        dossierMedical.FilePath = fileName;

                        // Combine the file path with the wwwroot folder or your desired location
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);

                        // Save the file to the specified location
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await uploadedFile.CopyToAsync(stream);
                        }
                    }

                    _context.Update(dossierMedical);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DossierMedicalExists(dossierMedical.DossierMedicalId))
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
            ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "PatientId", dossierMedical.PatientId);
            return View(dossierMedical);
        }


        // GET: DossierMedicals/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dossierMedical = await _context.DossierMedicals
                .Include(d => d.Patient)
                .FirstOrDefaultAsync(m => m.DossierMedicalId == id);
            if (dossierMedical == null)
            {
                return NotFound();
            }

            return View(dossierMedical);
        }

        // POST: DossierMedicals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dossierMedical = await _context.DossierMedicals.FindAsync(id);
            if (dossierMedical != null)
            {
                _context.DossierMedicals.Remove(dossierMedical);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DossierMedicalExists(int id)
        {
            return _context.DossierMedicals.Any(e => e.DossierMedicalId == id);
        }
    }
}
