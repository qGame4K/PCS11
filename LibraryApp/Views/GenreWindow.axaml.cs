using Avalonia.Controls;
using Avalonia.Interactivity;
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace LibraryApp.Views;

public partial class GenreWindow : Window
{
    public GenreWindow()
    {
        InitializeComponent();
        LoadData_lebedev();
    }

    private void LoadData_lebedev()
    {
        using var context = new LibraryContext();
        GenresGrid.ItemsSource = context.Genres.ToList();
    }

    private void OnAddClick_lebedev(object? sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        string name = NameBox.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(name))
        {
            ErrorText.Text = "Ошибка: Название жанра не может быть пустым.";
            return;
        }

        using var context = new LibraryContext();
        
        // ИСПРАВЛЕНИЕ 1: Выгружаем список в память (ToList) для правильного сравнения русских букв
        var existingGenres = context.Genres.ToList();
        bool genreExists = existingGenres.Any(g => g.Name.Equals(name, System.StringComparison.OrdinalIgnoreCase));
        
        if (genreExists)
        {
            ErrorText.Text = "Ошибка: Такой жанр уже существует.";
            return;
        }

        var genre = new Genre { Name = name, Description = DescBox.Text ?? "" };
        context.Genres.Add(genre);
        
        
        try 
        {
            context.SaveChanges();
            NameBox.Text = ""; 
            DescBox.Text = "";
            LoadData_lebedev();
        }
        catch (DbUpdateException)
        {
            ErrorText.Text = "Системная ошибка: Невозможно сохранить дубликат в базу данных.";
        }
    }

    private void OnDeleteClick_lebedev(object? sender, RoutedEventArgs e)
    {
        if (GenresGrid.SelectedItem is Genre genre)
        {
            using var context = new LibraryContext();
            context.Genres.Remove(context.Genres.Find(genre.Id)!);
            context.SaveChanges();
            LoadData_lebedev();
        }
    }
}