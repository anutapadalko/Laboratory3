using Lab3.Models;
using Lab3.Persistence;
using Lab3.Services;
using Lab3.Views;

namespace Lab3;

public partial class MainPage : ContentPage
{
    private readonly ScientistRepository _repo = new();
    private List<Scientist> _all => _repo.Items.ToList();

    public MainPage()
    {
        InitializeComponent();
        TableView.ItemsSource = _repo.Items;
    }

    private async void OnOpenJsonClicked(object sender, EventArgs e)
    {
        var file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Select JSON file",
            FileTypes = new FilePickerFileType(
                new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".json" } },
                    { DevicePlatform.Android, new[] { "application/json" } },
                    { DevicePlatform.iOS, new[] { "public.json" } },
                    { DevicePlatform.MacCatalyst, new[] { "public.json" } }
                })
        });


        if (file == null) return;

        try
        {
            var data = await JsonStorage.LoadAsync(file.FullPath);
            if (data == null) return;

            _repo.SetData(data, file.FullPath);
            TableView.ItemsSource = _repo.Items;
            StatusLabel.Text = $"Loaded: {file.FullPath}";
        }
        catch
        {
            await DisplayAlert("Error", "Invalid JSON file.", "OK");
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_repo.CurrentFilePath))
        {
            await DisplayAlert("Warning", "Open a JSON file first.", "OK");
            return;
        }

        try
        {
            _repo.SyncBack();
            await JsonStorage.SaveAsync(_repo.CurrentFilePath!, _repo.Data);
            StatusLabel.Text = $"Saved: {_repo.CurrentFilePath}";
        }
        catch
        {
            await DisplayAlert("Error", "Save failed.", "OK");
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditScientistPage(null, s => _repo.Add(s)));
    }

    private Scientist? GetSelected()
    {
        return TableView.SelectedItem as Scientist;
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var sel = GetSelected();
        if (sel == null)
        {
            await DisplayAlert("Info", "Select a row first.", "OK");
            return;
        }

        await Navigation.PushAsync(new EditScientistPage(sel, s => _repo.Update(s)));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var sel = GetSelected();
        if (sel == null)
        {
            await DisplayAlert("Info", "Select a row first.", "OK");
            return;
        }

        var conf = await DisplayAlert("Confirm", $"Delete {sel.FullName}?", "Yes", "No");
        if (conf) _repo.Remove(sel);
    }

    private void OnApplyFiltersClicked(object sender, EventArgs e)
    {
        var results = _repo.Search(
            NameFilterEntry.Text,
            FacultyFilterEntry.Text,
            PositionFilterEntry.Text
        );

        TableView.ItemsSource = results.ToList();
        StatusLabel.Text = $"Found: {results.Count()}";
    }

    private void OnResetFiltersClicked(object sender, EventArgs e)
    {
        NameFilterEntry.Text = "";
        FacultyFilterEntry.Text = "";
        PositionFilterEntry.Text = "";

        TableView.ItemsSource = _repo.Items;
        StatusLabel.Text = $"Reset. Items: {_repo.Items.Count}";
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AboutPage());
    }
}
