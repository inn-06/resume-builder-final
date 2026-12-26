using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResumeBuilder.Web.Data;
using ResumeBuilder.Web.Models;
using ResumeBuilder.Web.Services;
using System.Security.Claims;

namespace ResumeBuilder.Web.Controllers;

[Authorize]
public class ResumesController : Controller
{
    private readonly AppDbContext _db;

    public ResumesController(AppDbContext db)
    {
        _db = db;
    }

    private int GetCurrentUserId()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.Parse(id!);
    }

    // GET: Resumes/Index
    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();

        var resumes = await _db.Resumes
            .Where(r => r.UserId == userId)
            .Include(r => r.User)
            .Include(r => r.Experiences)
            .Include(r => r.Skills)
            .ToListAsync();

        return View(resumes);
    }

    // GET: Resumes/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var userId = GetCurrentUserId();

        var resume = await _db.Resumes
            .Include(r => r.User)
            .Include(r => r.Experiences)
            .Include(r => r.Skills)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (resume == null) return NotFound();

        return View(resume);
    }

    // GET: Resumes/Create
    public IActionResult Create()
    {
        return View(new Resume());
    }

    // POST: Resumes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Resume resume)
    {
        // Убираем из валидации поля, которые пользователь не вводит вручную
        ModelState.Remove("UserId");
        ModelState.Remove("User");

        resume.UserId = GetCurrentUserId();

        if (ModelState.IsValid)
        {
            _db.Resumes.Add(resume);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(resume);
    }

    // GET: Resumes/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var userId = GetCurrentUserId();
        var resume = await _db.Resumes
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (resume == null) return NotFound();

        return View(resume);
    }

    // POST: Resumes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Resume resume)
    {
        if (id != resume.Id) return NotFound();

        ModelState.Remove("UserId");
        ModelState.Remove("User");

        var userId = GetCurrentUserId();
        var existing = await _db.Resumes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (existing == null) return NotFound();

        resume.UserId = existing.UserId;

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
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(resume);
    }

    // GET: Resumes/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var userId = GetCurrentUserId();
        var resume = await _db.Resumes
            .Include(r => r.User)
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

        if (resume == null) return NotFound();

        return View(resume);
    }

    // POST: Resumes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = GetCurrentUserId();
        var resume = await _db.Resumes
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (resume != null)
        {
            _db.Resumes.Remove(resume);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Resumes/DownloadPdf/5
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var userId = GetCurrentUserId();

        var resume = await _db.Resumes
            .Include(r => r.Experiences)
            .Include(r => r.Skills)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (resume == null) return NotFound();

        var generator = new ResumePdfGenerator();
        var pdfBytes = generator.Generate(resume);

        var fileName = $"Resume_{resume.FullName.Replace(" ", "_")}.pdf";
        return File(pdfBytes, "application/pdf", fileName);
    }

    private bool ResumeExists(int id)
    {
        return _db.Resumes.Any(e => e.Id == id);
    }
}