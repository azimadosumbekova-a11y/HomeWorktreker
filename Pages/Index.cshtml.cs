using HomeworkTracker.Data;
using HomeworkTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HomeworkTracker.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    // Список предметов — меняй под себя
    public static readonly string[] Subjects =
    {
        "Basics of Software Construction",
        "Foreign Language 1",
        "Introduction to Software Engineering",
        "Manas Study",
        "Mathematical Basis of SE",
        "Physical culture and sports 1",
        "Professional Kyrgyz Language",
        "Software Design Fundamentals",
        "Web Application Development (C#)"
    };

    public List<Homework> Items { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? FilterSubject { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FilterStatus { get; set; }

    [BindProperty]
    public Homework NewItem { get; set; } = new();

    public async Task OnGetAsync() => await LoadAsync();

    public async Task<IActionResult> OnPostAddAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadAsync();
            return Page();
        }

        _db.Homeworks.Add(NewItem);
        await _db.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleAsync(int id)
    {
        var item = await _db.Homeworks.FindAsync(id);
        if (item != null)
        {
            item.IsDone = !item.IsDone;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var item = await _db.Homeworks.FindAsync(id);
        if (item != null)
        {
            _db.Homeworks.Remove(item);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        var q = _db.Homeworks.AsQueryable();
        var today = DateTime.Today;

        if (!string.IsNullOrEmpty(FilterSubject))
            q = q.Where(h => h.Subject == FilterSubject);

        q = FilterStatus switch
        {
            "active"  => q.Where(h => !h.IsDone),
            "done"    => q.Where(h => h.IsDone),
            "overdue" => q.Where(h => !h.IsDone && h.Deadline < today),
            _ => q
        };

        Items = await q.OrderBy(h => h.IsDone).ThenBy(h => h.Deadline).ToListAsync();
    }
}
