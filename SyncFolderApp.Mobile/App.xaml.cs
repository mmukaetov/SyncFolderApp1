namespace SyncFolderApp.Mobile;

public partial class App : Application
{
    public App(MainPage mainPage)
    {
        InitializeComponent();
        MainPage = new NavigationPage(mainPage) { Title = "SyncFolderApp" };
    }
}
