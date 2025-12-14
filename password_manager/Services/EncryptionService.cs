using System;
using System.Security.Cryptography;
using System.Text;

namespace password_manager.Services
{
    public class EncryptionService
    {
        private readonly byte[] _key;  // ключ шифрования, производный от мастер-пароля
        private readonly byte[] _iv;   // вектор инициализации (используется нулевой)

        // конструктор: создает ключ из мастер-пароля с помощью SHA256
        public EncryptionService(string masterPassword)
        {
            using var sha = SHA256.Create();
            _key = sha.ComputeHash(Encoding.UTF8.GetBytes(masterPassword)); // 32-байтный ключ
            _iv = new byte[16];  // Фиксированный IV (в продакшене должен быть уникальным!)
        }

        // шифрование текста с использованием AES
        public string Encrypt(string plain)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;
            using var encryptor = aes.CreateEncryptor();
            byte[] bytes = Encoding.UTF8.GetBytes(plain);
            byte[] encrypted = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);
            return Convert.ToBase64String(encrypted);  // Возвращаем в base64 для хранения
        }

        // дешифрование текста
        public string Decrypt(string cipher)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;
            using var decryptor = aes.CreateDecryptor();
            byte[] bytes = Convert.FromBase64String(cipher);  // Конвертируем из base64
            byte[] decrypted = decryptor.TransformFinalBlock(bytes, 0, bytes.Length);
            return Encoding.UTF8.GetString(decrypted);
        }
    }
}