namespace StudioManagement.Services;

// İstek biçim olarak doğru ama mevcut kayıtlarla çelişiyor (ör. oturumu olan salonu silmek). HTTP 409 döner.
public class ConflictException(string message) : Exception(message);
