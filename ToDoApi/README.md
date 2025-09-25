# ToDoApi

Bu proje, **kullanıcı bazlı bir ToDo uygulaması** için ASP.NET Core Web API olarak geliştirilmiştir.

---

## Özellikler

- Kullanıcı bazlı görev yönetimi (her kullanıcı kendi görevlerini görebilir)
- JWT Authentication ile güvenli login
- CRUD işlemleri: Create, Read, Update, Delete
- Görev etiketleri ve durum takibi (Tags & IsCompleted)
- Görevleri tarih ve başlığa göre takip edebilme

---

## Teknolojiler

- ASP.NET Core Web API
- Entity Framework Core
- SQLite Database
- JWT Authentication
- Postman / Swagger ile test edilebilir

---

## Kurulum

Aşağıdaki adımları terminalde sırasıyla çalıştırın:

```bash
# Repository'yi klonlayın ve klasöre girin
git clone <repo-link>
cd ToDoApi

# Bağımlılıkları yükleyin
dotnet restore

# Veritabanı migration'larını uygula
dotnet ef database update

# Uygulamayı çalıştırın
dotnet run


