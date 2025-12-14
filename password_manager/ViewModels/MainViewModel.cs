using password_manager.models;
using password_manager.Services;
using System.Collections.ObjectModel;

namespace password_manager.ViewModels
{
    public class MainViewModel
    {
        private readonly DatabaseService _db;   // сервис работы с БД
        private readonly EncryptionService _enc; // сервис шифрования

        public ObservableCollection<PasswordEntry> Entries { get; set; }  // коллекция для отображения

        // конструктор: принимает сервисы и загружает записи
        public MainViewModel(DatabaseService db, EncryptionService enc)
        {
            _db = db;
            _enc = enc;
            LoadEntries();  // загрузка записей при создании
        }

        // загрузка всех записей из БД
        public void LoadEntries()
        {
            Entries = _db.GetAll();
        }

        // удаление записи
        public void DeleteEntry(PasswordEntry entry)
        {
            _db.Delete(entry);
            LoadEntries();  // перезагрузка списка после удаления
        }

        // дешифрование пароля конкретной записи
        public string DecryptPassword(PasswordEntry entry)
        {
            return _enc.Decrypt(entry.EncryptedPassword);
        }

        // методы доступа к сервисам для других ViewModel
        public EncryptionService GetEncryption() => _enc;
        public DatabaseService GetDatabase() => _db;
    }
}