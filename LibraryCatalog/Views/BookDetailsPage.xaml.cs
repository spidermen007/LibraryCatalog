using LibraryCatalog.Models;

namespace LibraryCatalog.Views;

public partial class BookDetailsPage : ContentPage
{
    private Book book;

    public BookDetailsPage(Book book)
    {
        InitializeComponent();
        this.book = book;

        MessagingCenter.Subscribe<EditBookPage>(this, "BookUpdated", async (sender) =>
        {
            await App.Repo.LoadAsync();
            var updated = await App.Repo.GetBookByIdAsync(book.Id);
            if (updated != null)
            {
                book = updated;
                UpdateUI();
            }
        });

        UpdateUI();
    }

    private async void LoadAuthor()
    {
        await App.Repo.LoadAsync();
        var authors = await App.Repo.GetAuthorsAsync();
        var author = authors.FirstOrDefault(a => a.Id == book.AuthorId);

        AuthorLabel.Text = author != null ? $"Автор: {author.Name}" : "Автор: не указан";
    }

    private void UpdateUI()
    {
        TitleLabel.Text = book.Title;
        GenreLabel.Text = $"Жанр: {book.Genre}";
        YearLabel.Text = $"Год: {book.Year}";
        AvailabilityLabel.Text = book.IsAvailable ? "В наличии" : "Нет в наличии";
        AvailabilityLabel.TextColor = book.IsAvailable ? Colors.Green : Colors.Red;

        LoadAuthor();
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditBookPage(book));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Удаление", "Удалить книгу?", "Да", "Нет");
        if (!confirm) return;

        await App.Repo.DeleteBookAsync(book.Id);
        MessagingCenter.Send(this, "BookUpdated");

        await Navigation.PopAsync();
    }
}