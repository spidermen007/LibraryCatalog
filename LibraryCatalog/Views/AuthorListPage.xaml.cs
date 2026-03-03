using LibraryCatalog.Models;

namespace LibraryCatalog.Views;

public partial class AuthorListPage : ContentPage
{
    public AuthorListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await App.Repo.LoadAsync();
        AuthorCollection.ItemsSource = await App.Repo.GetAuthorsAsync();
    }

    private async void OnAddAuthorClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditAuthorPage(null));
    }

    private async void OnAuthorTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is Author author)
        {
            await Navigation.PushAsync(new EditAuthorPage(author));
        }
    }
}