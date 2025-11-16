namespace Lab3.Models;

public class Scientist
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Faculty { get; set; } = "";
    public string Department { get; set; } = "";
    public string Position { get; set; } = "";
    public decimal BaseSalary { get; set; }
    public decimal? Bonus { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public bool IsActive => EndDate == null || EndDate >= DateOnly.FromDateTime(DateTime.Today);
}
