using LibraryCatalog.Services;

namespace LibraryCatalog;

public partial class App : Application
{
    public static LibraryRepository Repo { get; private set; }

    public App()
    {
        InitializeComponent();

        Repo = new LibraryRepository();

        MainPage = new NavigationPage(new Views.MainPage());
    }
}