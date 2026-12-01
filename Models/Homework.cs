using System.ComponentModel.DataAnnotations;

namespace HomeworkTracker.Models;

public class Homework
{
    public int Id { get; set; }

    [Required]
    public string Subject { get; set; } = "";

    [Required]
    public string Title { get; set; } = "";

    public string? Description { get; set; }

    public DateTime Deadline { get; set; } = DateTime.Today.AddDays(7);

    public bool IsDone { get; set; }
}
