# 🔔 NotificationSystem (N-Tier Architecture)

**Developer** tarafından geliştirilen; N-Katmanlı Mimari (N-Tier Architecture), Generic Repository, Unit of Work ve EF Core SQLite kullanılarak inşa edilmiş konsol tabanlı bildirim yönetim sistemi.

## 🚀 Öne Çıkan Özellikler

* **N-Katmanlı Mimari:** `Entities`, `DataAccess`, `Business` ve `UI.Console` katmanları ile tam sorumluluk ayrışımı.
* **Tasarım Desenleri:** Generic Repository Pattern, Unit of Work ve Service Manager (Lazy Loading).
* **ORM & Database:** Entity Framework Core ve Sqlite Yönetimi.
* **Gelişmiş CLI:** ASCII Banner, toplu okundu işaretleme, filtreli arama, test verisi yükleme (Seeder) ve sistem dashboard'u.

## 🛠️ Teknolojiler

* **Language:** C# / .NET
* **ORM:** Entity Framework Core (SQLite)
* **OS:** Ubuntu Linux / Windows

## 📦 Kurulum ve Çalıştırma

```bash
# Uygulamayı çalıştırmak için
dotnet run --project NotificationSystem.UI.Console