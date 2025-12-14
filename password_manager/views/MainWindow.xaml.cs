using password_manager.models;
using password_manager.Services;
using password_manager.ViewModels;
using System.Windows;

namespace password_manager.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm;  // ViewModel главного окна

        // конструктор получает сервисы через DI
        public MainWindow(DatabaseService db, EncryptionService enc)
        {
            InitializeComponent();
            _vm = new MainViewModel(db, enc);
            ListEntries.ItemsSource = _vm.Entries;  // привязываем список записей к ListView
        }

        // обработчик кнопки "Добавить"
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddEditWindow(_vm, null);  // null = новая запись
            win.ShowDialog();
            RefreshList();
        }

        // обработчик кнопки "Удалить"
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ListEntries.SelectedItem is PasswordEntry entry)
            {
                _vm.DeleteEntry(entry);
                RefreshList();
            }
        }

        // обновление списка записей
        private void RefreshList()
        {
            _vm.LoadEntries();
        }
    }
}