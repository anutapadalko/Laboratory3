namespace Lab3.Models;

public class ScientistsFile
{
    public string Faculty { get; set; } = "";
    public int Year { get; set; }
    public List<Scientist> Scientists { get; set; } = new();
}
