using Avalonia.Controls;
using Avalonia.Interactivity;
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace LibraryApp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        using var context = new LibraryContext();
        context.Database.EnsureCreated();
        LoadData_lebedev();
    }

    private void LoadData_lebedev()
    {
        using var context = new LibraryContext();
        BooksDataGrid.ItemsSource = context.Books.Include(b => b.Author).Include(b => b.Genre).ToList();
        AuthorFilter.ItemsSource = context.Authors.ToList();
        GenreFilter.ItemsSource = context.Genres.ToList();
    }

    private void OnFilterClick_lebedev(object? sender, RoutedEventArgs e)
    {
        using var context = new LibraryContext();
        var query = context.Books.Include(b => b.Author).Include(b => b.Genre).AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            query = query.Where(b => b.Title.Contains(SearchTextBox.Text));

        if (AuthorFilter.SelectedItem is Author author)
            query = query.Where(b => b.AuthorId == author.Id);

        if (GenreFilter.SelectedItem is Genre genre)
            query = query.Where(b => b.GenreId == genre.Id);

        BooksDataGrid.ItemsSource = query.ToList();
    }

    private void OnResetClick_lebedev(object? sender, RoutedEventArgs e)
    {
        SearchTextBox.Text = string.Empty;
        AuthorFilter.SelectedItem = null;
        GenreFilter.SelectedItem = null;
        LoadData_lebedev();
    }

    private async void OnAddBookClick_lebedev(object? sender, RoutedEventArgs e)
    {
        var window = new BookEditWindow();
        await window.ShowDialog(this);
        LoadData_lebedev();
    }

    private async void OnEditBookClick_lebedev(object? sender, RoutedEventArgs e)
    {
        if (BooksDataGrid.SelectedItem is Book selectedBook)
        {
            var window = new BookEditWindow(selectedBook);
            await window.ShowDialog(this);
            LoadData_lebedev();
        }
    }

    private void OnDeleteBookClick_lebedev(object? sender, RoutedEventArgs e)
    {
        if (BooksDataGrid.SelectedItem is Book selectedBook)
        {
            using var context = new LibraryContext();
            context.Books.Remove(selectedBook);
            context.SaveChanges();
            LoadData_lebedev();
        }
    }

    private async void OnManageAuthorsClick_lebedev(object? sender, RoutedEventArgs e)
    {
        var window = new AuthorWindow();
        await window.ShowDialog(this);
        LoadData_lebedev();
    }

    private async void OnManageGenresClick_lebedev(object? sender, RoutedEventArgs e)
    {
        var window = new GenreWindow();
        await window.ShowDialog(this);
        LoadData_lebedev();
    }
}