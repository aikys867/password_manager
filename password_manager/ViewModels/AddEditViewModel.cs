using password_manager.models;
using password_manager.Services;

namespace password_manager.ViewModels
{
    public class AddEditViewModel
    {
        private readonly DatabaseService _db;   // сервис работы с БД
        private readonly EncryptionService _enc; // сервис шифрования
        public PasswordEntry Entry { get; private set; }  // текущая запись

        // конструктор: если entry == null, создается новая запись
        public AddEditViewModel(DatabaseService db, EncryptionService enc, PasswordEntry entry = null)
        {
            _db = db;
            _enc = enc;
            Entry = entry ?? new PasswordEntry();  // новая запись или существующая
        }

        // сохранение записи (добавление или обновление)
        public void Save(string password)
        {
            Entry.EncryptedPassword = _enc.Encrypt(password);  // шифруем пароль перед сохранением
            if (Entry.Id == 0)
                _db.Add(Entry);    // новая запись
            else
                _db.Update(Entry); // обновление существующей
        }
    }
}