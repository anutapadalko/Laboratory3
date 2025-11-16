using System.Collections.ObjectModel;
using Lab3.Models;

namespace Lab3.Services;

public class ScientistRepository
{
    public string? CurrentFilePath { get; private set; }
    public ScientistsFile Data { get; private set; } = new();
    public ObservableCollection<Scientist> Items { get; } = new();

    public void SetData(ScientistsFile file, string? sourcePath = null)
    {
        Data = file;
        CurrentFilePath = sourcePath;
        Items.Clear();
        foreach (var s in file.Scientists) Items.Add(s);
    }

    public void Add(Scientist s)
    {
        if (s.Id == 0)
            s.Id = (Items.Count == 0 ? 1 : Items.Max(x => x.Id) + 1);

        Items.Add(s);
        SyncBack();
    }

    public void Update(Scientist s)
    {
        var idx = Items.IndexOf(Items.First(x => x.Id == s.Id));
        Items[idx] = s;
        SyncBack();
    }

    public void Remove(Scientist s)
    {
        Items.Remove(s);
        SyncBack();
    }

    public void SyncBack()
    {
        Data.Scientists = Items.ToList();
    }

    public IEnumerable<Scientist> Search(string? nameSubstr, string? faculty, string? position)
    {
        var q = Items.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(nameSubstr))
            q = q.Where(s => s.FullName.Contains(nameSubstr, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(faculty))
            q = q.Where(s => string.Equals(s.Faculty, faculty, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(position))
            q = q.Where(s => s.Position.Contains(position, StringComparison.OrdinalIgnoreCase));

        return q.OrderBy(s => s.FullName);
    }
}
