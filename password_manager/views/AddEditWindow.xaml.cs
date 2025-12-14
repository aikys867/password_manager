using password_manager.models;
using password_manager.ViewModels;
using System;
using System.Windows;

namespace password_manager.Views
{
    public partial class AddEditWindow : Window
    {
        private readonly AddEditViewModel _vm;
        private readonly MainViewModel _main;

        public AddEditWindow(MainViewModel mainVm, PasswordEntry entry)
        {
            InitializeComponent();
            _main = mainVm;

            // создаем ViewModel для этого окна
            _vm = new AddEditViewModel(mainVm.GetDatabase(), mainVm.GetEncryption(), entry);

            // настраиваем интерфейс в зависимости от режима (добавление/редактирование)
            if (entry != null)
            {
                Title = "Редактировать запись";
                TitleBox.Text = entry.Title;
                UserBox.Text = entry.Username;
                CategoryBox.Text = entry.Category;
            }
            else
            {
                Title = "Добавить запись";
            }
        }

        // обработчик кнопки "Сохранить"
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string password = PassBox.Password;
            _vm.Entry.Title = TitleBox.Text;
            _vm.Entry.Username = UserBox.Text;
            _vm.Entry.Category = CategoryBox.Text;
            _vm.Save(password);  // сохраняем запись
            _main.LoadEntries(); // обновляем список в главном окне
            Close();  
        }

        // копирование пароля в буфер обмена
        private void Copy_Click(object sender, RoutedEventArgs e)
        {
            string password = PassBox.Password;
            if (!string.IsNullOrEmpty(password))
                Clipboard.SetText(password);
        }
    }
}