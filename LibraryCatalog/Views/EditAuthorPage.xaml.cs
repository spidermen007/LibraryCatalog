using LibraryCatalog.Models;

namespace LibraryCatalog.Views;

public partial class EditAuthorPage : ContentPage
{
    private Author author;

    public EditAuthorPage(Author? author)
    {
        InitializeComponent();
        this.author = author ?? new Author();

        NameEntry.Text = this.author.Name;
        BioEditor.Text = this.author.Bio;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        author.Name = NameEntry.Text;
        author.Bio = BioEditor.Text;

        if (author.Id == 0)
        {
            author.Id = Guid.NewGuid().GetHashCode();
            await App.Repo.AddAuthorAsync(author);
        }
        else
        {
            await App.Repo.EditAuthorAsync(author);
        }

        MessagingCenter.Send(this, "AuthorUpdated");

        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Удаление", "Удалить автора?", "Да", "Нет");
        if (!confirm) return;

        bool deleted = await App.Repo.DeleteAuthorAsync(author.Id);

        if (!deleted)
        {
            await DisplayAlert(
                "Ошибка",
                "Нельзя удалить автора, у которого есть книги.",
                "Ок"
            );
            return;
        }

        MessagingCenter.Send(this, "AuthorUpdated");

        await Navigation.PopAsync();
    }
}