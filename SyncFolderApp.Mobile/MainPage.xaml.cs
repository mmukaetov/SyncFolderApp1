using System.Collections.ObjectModel;
using SyncFolderApp.Mobile.Services;

namespace SyncFolderApp.Mobile;

public partial class MainPage : ContentPage
{
    private readonly SyncClient _client;
    private readonly ObservableCollection<RemoteFile> _files = new();

    public MainPage(SyncClient client)
    {
        InitializeComponent();
        _client = client;
        FilesView.ItemsSource = _files;

        ServerEntry.Text = Preferences.Get("server", string.Empty);
        TokenEntry.Text = Preferences.Get("token", string.Empty);
    }

    private void PersistConfig()
    {
        Preferences.Set("server", ServerEntry.Text ?? string.Empty);
        Preferences.Set("token", TokenEntry.Text ?? string.Empty);
        _client.Configure(ServerEntry.Text, TokenEntry.Text);
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        PersistConfig();
        await RunBusy("Loading files...", async () =>
        {
            var files = await _client.ListAsync();
            _files.Clear();
            foreach (var f in files) _files.Add(f);
            StatusLabel.Text = $"{_files.Count} file(s).";
        });
    }

    private async void OnUploadClicked(object? sender, EventArgs e)
    {
        PersistConfig();
        var picked = await FilePicker.Default.PickAsync();
        if (picked == null) return;

        await RunBusy($"Uploading {picked.FileName}...", async () =>
        {
            using var stream = await picked.OpenReadAsync();
            await _client.UploadAsync(picked.FileName, stream);
            StatusLabel.Text = $"Uploaded {picked.FileName}.";
        });
        OnRefreshClicked(sender, e);
    }

    private async void OnDownloadClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not string name) return;
        PersistConfig();

        await RunBusy($"Downloading {name}...", async () =>
        {
            using var stream = await _client.DownloadAsync(name);
            string target = Path.Combine(FileSystem.AppDataDirectory, name);
            using (var fs = File.Create(target))
            {
                await stream.CopyToAsync(fs);
            }
            StatusLabel.Text = $"Saved to {target}";
        });
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not string name) return;
        bool ok = await DisplayAlert("Delete", $"Delete {name} on desktop?", "Delete", "Cancel");
        if (!ok) return;
        PersistConfig();

        await RunBusy($"Deleting {name}...", async () =>
        {
            await _client.DeleteAsync(name);
            StatusLabel.Text = $"Deleted {name}.";
        });
        OnRefreshClicked(sender, e);
    }

    private async Task RunBusy(string message, Func<Task> work)
    {
        StatusLabel.Text = message;
        Busy.IsRunning = true;
        Busy.IsVisible = true;
        try
        {
            await work();
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Error: {ex.Message}";
        }
        finally
        {
            Busy.IsRunning = false;
            Busy.IsVisible = false;
        }
    }
}
