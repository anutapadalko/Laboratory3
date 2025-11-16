using Lab3.Models;

namespace Lab3.Views;

public partial class EditScientistPage : ContentPage
{
    private Scientist _model;
    private readonly Action<Scientist> _onSave;

    public EditScientistPage(Scientist? existing, Action<Scientist> onSave)
    {
        InitializeComponent();
        _onSave = onSave;

        _model = existing is null ? new Scientist
        {
            StartDate = DateOnly.FromDateTime(DateTime.Today)
        } : new Scientist
        {
            Id = existing.Id,
            FullName = existing.FullName,
            Faculty = existing.Faculty,
            Department = existing.Department,
            Position = existing.Position,
            BaseSalary = existing.BaseSalary,
            Bonus = existing.Bonus,
            StartDate = existing.StartDate,
            EndDate = existing.EndDate
        };

        Bind();
    }

    private void Bind()
    {
        FullNameEntry.Text = _model.FullName;
        FacultyEntry.Text = _model.Faculty;
        DepartmentEntry.Text = _model.Department;
        PositionEntry.Text = _model.Position;
        BaseSalaryEntry.Text = _model.BaseSalary.ToString();
        BonusEntry.Text = _model.Bonus?.ToString() ?? "";
        StartDatePicker.Date = _model.StartDate.ToDateTime(TimeOnly.MinValue);
        EndDatePicker.Date = (_model.EndDate ?? _model.StartDate).ToDateTime(TimeOnly.MinValue);
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FullNameEntry.Text) ||
            string.IsNullOrWhiteSpace(FacultyEntry.Text) ||
            string.IsNullOrWhiteSpace(DepartmentEntry.Text) ||
            string.IsNullOrWhiteSpace(PositionEntry.Text) ||
            !decimal.TryParse(BaseSalaryEntry.Text, out var baseSalary))
        {
            await DisplayAlert("Validation", "Enter all fields correctly.", "OK");
            return;
        }

        _model.FullName = FullNameEntry.Text!;
        _model.Faculty = FacultyEntry.Text!;
        _model.Department = DepartmentEntry.Text!;
        _model.Position = PositionEntry.Text!;
        _model.BaseSalary = baseSalary;

        _model.Bonus = string.IsNullOrWhiteSpace(BonusEntry.Text)
            ? null
            : decimal.TryParse(BonusEntry.Text, out var bonus) ? bonus : null;

        _model.StartDate = DateOnly.FromDateTime(StartDatePicker.Date);
        _model.EndDate = EndDatePicker.Date == DateTime.MinValue
            ? null
            : DateOnly.FromDateTime(EndDatePicker.Date);

        _onSave(_model);
        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
