using LibraryCatalog.Models;

namespace LibraryCatalog.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        MessagingCenter.Subscribe<EditBookPage>(this, "BookUpdated", async (sender) =>
        {
            await App.Repo.LoadAsync();
            BooksCollection.ItemsSource = await App.Repo.GetBooksAsync();
        });

        MessagingCenter.Subscribe<EditAuthorPage>(this, "AuthorUpdated", async (sender) =>
        {
            await App.Repo.LoadAsync();
            BooksCollection.ItemsSource = await App.Repo.GetBooksAsync();
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await App.Repo.LoadAsync();
        BooksCollection.ItemsSource = await App.Repo.GetBooksAsync();
    }

    private async void OnBookTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is Book book)
        {
            await Navigation.PushAsync(new BookDetailsPage(book));
        }
    }

    private async void OnAddBookClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditBookPage(null));
    }

    private async void OnAuthorsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AuthorListPage());
    }
}