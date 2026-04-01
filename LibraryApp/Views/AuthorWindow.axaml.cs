using Avalonia.Controls;
using Avalonia.Interactivity;
using LibraryApp.Data;
using LibraryApp.Models;
using System.Linq;

namespace LibraryApp.Views;

public partial class AuthorWindow : Window
{
    public AuthorWindow()
    {
        InitializeComponent();
        LoadData_lebedev();
    }

    private void LoadData_lebedev()
    {
        using var context = new LibraryContext();
        AuthorsGrid.ItemsSource = context.Authors.ToList();
    }

    private void OnAddClick_lebedev(object? sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        string fName = FirstNameBox.Text?.Trim() ?? "";
        string lName = LastNameBox.Text?.Trim() ?? "";
        string country = CountryBox.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(fName) || string.IsNullOrEmpty(lName))
        {
            ErrorText.Text = "Ошибка: Имя и фамилия обязательны для заполнения.";
            return;
        }

        if (fName.Any(char.IsDigit) || lName.Any(char.IsDigit) || country.Any(char.IsDigit))
        {
            ErrorText.Text = "Ошибка: Имя, фамилия и страна не могут содержать цифры.";
            return;
        }

        using var context = new LibraryContext();

        // ИСПРАВЛЕНИЕ 1: Выгружаем список в память C# (ToList), чтобы сравнение русских букв работало корректно
        var existingAuthors = context.Authors.ToList();
        bool authorExists = existingAuthors.Any(a =>
            a.FirstName.Equals(fName, System.StringComparison.OrdinalIgnoreCase) &&
            a.LastName.Equals(lName, System.StringComparison.OrdinalIgnoreCase));

        if (authorExists)
        {
            ErrorText.Text = "Ошибка: Автор с таким именем и фамилией уже существует.";
            return;
        }

        var author = new Author
        {
            FirstName = fName,
            LastName = lName,
            Country = country,
            BirthDate = System.DateTime.Now
        };

        context.Authors.Add(author);

        // ИСПРАВЛЕНИЕ 2: Ловим исключения базы данных, чтобы приложение никогда не вылетало
        try
        {
            context.SaveChanges();
            FirstNameBox.Text = ""; LastNameBox.Text = ""; CountryBox.Text = "";
            LoadData_lebedev();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            ErrorText.Text = "Системная ошибка: Невозможно сохранить дубликат в базу данных.";
        }
    }

    private void OnDeleteClick_lebedev(object? sender, RoutedEventArgs e)
    {
        if (AuthorsGrid.SelectedItem is Author author)
        {
            using var context = new LibraryContext();
            context.Authors.Remove(context.Authors.Find(author.Id)!);
            context.SaveChanges();
            LoadData_lebedev();
        }
    }
}