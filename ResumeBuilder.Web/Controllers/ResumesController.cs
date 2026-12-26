using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ResumeBuilder.Web.Data;
using ResumeBuilder.Web.Models;
using ResumeBuilder.Web.Services; // <-- Обязательно добавь эту строку!

namespace ResumeBuilder.Web.Controllers;

public class ResumesController : Controller
{
    private readonly AppDbContext _db;

    public ResumesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: Resumes/Index
    public async Task<IActionResult> Index()
    {
        var resumes = await _db.Resumes
            .Include(r => r.User)
            .Include(r => r.Experiences)
            .Include(r => r.Skills)
            .ToListAsync();
        return View(resumes);
    }

    // GET: Resumes/Create
    public IActionResult Create()
    {
        ViewBag.Users = new SelectList(_db.Users.ToList(), "Id", "Email");
        return View();
    }

    // POST: Resumes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Resume resume)
    {
        if (ModelState.IsValid)
        {
            _db.Add(resume);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Users = new SelectList(_db.Users.ToList(), "Id", "Email", resume.UserId);
        return View(resume);
    }

    // GET: Resumes/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        
        var resume = await _db.Resumes.FindAsync(id);
        if (resume == null) return NotFound();
        
        ViewBag.Users = new SelectList(_db.Users.ToList(), "Id", "Email", resume.UserId);
        return View(resume);
    }

    // POST: Resumes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Resume resume)
    {
        if (id != resume.Id) return NotFound();
        
        if (ModelState.IsValid)
        {
            try
            {
                _db.Update(resume);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResumeExists(resume.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Users = new SelectList(_db.Users.ToList(), "Id", "Email", resume.UserId);
        return View(resume);
    }

    // GET: Resumes/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        
        var resume = await _db.Resumes
            .Include(r => r.User)
            .FirstOrDefaultAsync(m => m.Id == id);
            
        if (resume == null) return NotFound();
        return View(resume);
    }

    // POST: Resumes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var resume = await _db.Resumes.FindAsync(id);
        if (resume != null)
        {
            _db.Resumes.Remove(resume);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: Resumes/DownloadPdf/5  <-- НОВЫЙ МЕТОД ДЛЯ PDF
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var resume = await _db.Resumes
            .Include(r => r.Skills) 
            .FirstOrDefaultAsync(r => r.Id == id);

        if (resume == null) return NotFound();

        var generator = new ResumePdfGenerator();
        var pdfBytes = generator.Generate(resume);

        // Формируем имя файла без пробелов
        var fileName = $"Resume_{resume.FullName.Replace(" ", "_")}.pdf";
        
        return File(pdfBytes, "application/pdf", fileName);
    }

    private bool ResumeExists(int id)
    {
        return _db.Resumes.Any(e => e.Id == id);
    }
}