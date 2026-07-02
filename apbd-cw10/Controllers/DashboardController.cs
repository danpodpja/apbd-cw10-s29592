using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using apbd_cw10.Data;
using apbd_cw10.Models;
using apbd_cw10.ViewModels;

namespace apbd_cw10.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index()
    {
        var notes = await _db.UserNotes
            .Where(n => n.AppUserId == CurrentUserId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return View(notes);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote(NoteViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var notes = await _db.UserNotes
                .Where(n => n.AppUserId == CurrentUserId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
            return View("Index", notes);
        }

        _db.UserNotes.Add(new UserNote
        {
            AppUserId = CurrentUserId,
            Title = model.Title,
            Content = model.Content,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
