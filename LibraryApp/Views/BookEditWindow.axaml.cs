using Avalonia.Controls;
using Avalonia.Interactivity;
using LibraryApp.Data;
using LibraryApp.Models;
using System.Linq;

namespace LibraryApp.Views;

public partial class BookEditWindow : Window
{
    private readonly Book? _bookToEdit;

    public BookEditWindow()
    {
        InitializeComponent();
        LoadCombos_lebedev();
    }

    public BookEditWindow(Book? bookToEdit)
    {
        InitializeComponent();
        _bookToEdit = bookToEdit;
        LoadCombos_lebedev();

        if (_bookToEdit != null)
        {
            TitleBox.Text = _bookToEdit.Title;
            YearBox.Text = _bookToEdit.PublishYear.ToString();
            ISBNBox.Text = _bookToEdit.ISBN;
            QuantityBox.Text = _bookToEdit.QuantityInStock.ToString();
        }
    }

    private void LoadCombos_lebedev()
    {
        using var context = new LibraryContext();
        AuthorCombo.ItemsSource = context.Authors.ToList();
        GenreCombo.ItemsSource = context.Genres.ToList();

        if (_bookToEdit != null)
        {
            AuthorCombo.SelectedItem = ((System.Collections.IEnumerable)AuthorCombo.ItemsSource).Cast<Author>().FirstOrDefault(a => a.Id == _bookToEdit.AuthorId);
            GenreCombo.SelectedItem = ((System.Collections.IEnumerable)GenreCombo.ItemsSource).Cast<Genre>().FirstOrDefault(g => g.Id == _bookToEdit.GenreId);
        }
    }

    private void OnSaveClick_lebedev(object? sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        string title = TitleBox.Text?.Trim() ?? "";
        string isbn = ISBNBox.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(isbn) || AuthorCombo.SelectedItem == null || GenreCombo.SelectedItem == null)
        {
            ErrorText.Text = "Ошибка: Заполните название, ISBN, выберите автора и жанр.";
            return;
        }

        bool hasCyrillic = title.Any(c => (c >= 'А' && c <= 'я') || c == 'Ё' || c == 'ё');
        bool hasLatin = title.Any(c => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'));
        
        if (hasCyrillic && hasLatin)
        {
            ErrorText.Text = "Ошибка: Название не может содержать смесь русских и английских букв одновременно.";
            return;
        }

        if (!int.TryParse(YearBox.Text, out int year) || year < 1000 || year > System.DateTime.Now.Year)
        {
            ErrorText.Text = $"Ошибка: Введите корректный год издания (от 1000 до {System.DateTime.Now.Year}).";
            return;
        }

        if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity < 0)
        {
            ErrorText.Text = "Ошибка: Количество книг не может быть отрицательным числом.";
            return;
        }

        using var context = new LibraryContext();

        bool isbnExists = context.Books.Any(b => b.ISBN == isbn && (_bookToEdit == null || b.Id != _bookToEdit.Id));
        if (isbnExists)
        {
            ErrorText.Text = "Ошибка: Книга с таким ISBN уже существует в библиотеке.";
            return;
        }

        var book = _bookToEdit == null ? new Book() : context.Books.Find(_bookToEdit.Id);
        if (book == null) return;

        book.Title = title;
        book.PublishYear = year;
        book.ISBN = isbn;
        book.QuantityInStock = quantity;
        book.AuthorId = (AuthorCombo.SelectedItem as Author)?.Id ?? 0;
        book.GenreId = (GenreCombo.SelectedItem as Genre)?.Id ?? 0;

        if (_bookToEdit == null) context.Books.Add(book);
        
        context.SaveChanges(); 
        Close(); 
    }
}