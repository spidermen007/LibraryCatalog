using LibraryCatalog.Models;

namespace LibraryCatalog.Views;

public partial class EditBookPage : ContentPage
{
    private Book book;
    private List<Author> authors = new();

    public EditBookPage(Book? book)
    {
        InitializeComponent();

        this.book = book ?? new Book();

        TitleEntry.Text = this.book.Title;
        GenreEntry.Text = this.book.Genre;

        int year = this.book.Year == 0 ? 2000 : this.book.Year;

        YearSlider.Value = year;
        YearStepper.Value = year;
        YearLabel.Text = year.ToString();

        AvailabilitySwitch.IsToggled = this.book.IsAvailable;

        YearSlider.ValueChanged += (s, e) =>
        {
            YearStepper.Value = e.NewValue;
            YearLabel.Text = ((int)e.NewValue).ToString();
        };

        YearStepper.ValueChanged += (s, e) =>
        {
            YearSlider.Value = e.NewValue;
            YearLabel.Text = ((int)e.NewValue).ToString();
        };

        LoadAuthors();
    }

    private async void LoadAuthors()
    {
        await App.Repo.LoadAsync();
        authors = await App.Repo.GetAuthorsAsync();

        AuthorPicker.ItemsSource = authors;
        AuthorPicker.ItemDisplayBinding = new Binding("Name");

        var selected = authors.FirstOrDefault(a => a.Id == book.AuthorId);
        if (selected != null)
            AuthorPicker.SelectedItem = selected;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        book.Title = TitleEntry.Text;
        book.Genre = GenreEntry.Text;
        book.Year = (int)YearSlider.Value;
        book.IsAvailable = AvailabilitySwitch.IsToggled;

        if (AuthorPicker.SelectedItem is Author selectedAuthor)
            book.AuthorId = selectedAuthor.Id;

        if (book.Id == 0)
        {
            book.Id = Guid.NewGuid().GetHashCode();
            await App.Repo.AddBookAsync(book);
        }
        else
        {
            await App.Repo.EditBookAsync(book);
        }

        MessagingCenter.Send(this, "BookUpdated");

        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}