using Microsoft.UI.Xaml;
using System.Collections.ObjectModel;

namespace App1
{
    public sealed partial class MainWindow : Window
    {
        // Колекція, яка автоматично оновлює ListView при додаванні/видаленні
        public ObservableCollection<Edition> Books { get; set; }

        public MainWindow()
        {
            this.InitializeComponent();

            // Ініціалізуємо список
            Books = new ObservableCollection<Edition>();
            BooksListView.ItemsSource = Books;

            // Додамо першу книгу для перевірки
            Books.Add(new Edition { Title = "Основи програмування C#", Author = "Кафедра КН" });
        }

        // Обробка кнопки Додати
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Books.Add(new Edition { Title = "Нове видання", Author = "Автор МНТУ" });
        }

        // Обробка кнопки Видалити
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (BooksListView.SelectedItem is Edition selectedBook)
            {
                Books.Remove(selectedBook);
            }
        }
    }
}