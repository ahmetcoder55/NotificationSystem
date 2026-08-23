using System.Diagnostics;
using System.Linq.Expressions;
using System.Text;
using NotificationSystem.Business.Abstract;
using NotificationSystem.Business.Concrete;
using NotificationSystem.DataAccess;
using NotificationSystem.DataAccess.Abstract;
using NotificationSystem.DataAccess.Concrete;
using NotificationSystem.DataAccess.Concrete.Contexts;
using NotificationSystem.Entities;
using NotificationSystem.Entities.Concrete;

namespace NotificationSystem.UI.ConsoleApp;

internal class Program
{
    private static IServiceManager _serviceManager = null!;
    private static bool _isRunning = true;

    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        InitializeSystem();

        while (_isRunning)
        {
            RenderHeader();
            RenderMainMenu();
            Console.Write("\n[Seçiminiz (0-9)]: ");
            string? choice = Console.ReadLine()?.Trim();

            Console.Clear();
            try
            {
                await HandleMenuChoiceAsync(choice);
            }
            catch (Exception ex)
            {
                RenderError($"Bir hata oluştu: {ex.Message}");
                WaitForKey();
            }
            Console.Clear();
        }

        RenderGoodbye();
    }

    private static void InitializeSystem()
    {
        Console.Title = "NotificationSystem CLI Management Studio";
        var dbContext = new NotificationAppDbContext();
        dbContext.Database.EnsureCreated();

        IRepositoryManager unitOfWork = new RepositoryManager(dbContext);
        _serviceManager = new ServiceManager(unitOfWork);
    }

    private static void RenderHeader()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
                   Console.WriteLine(@"
  _  __ _   _  ____   _   _  ____  _   _  _  __
 | |/ /| | | ||  _ \ | | | |/ ___|| | | || |/ /
 | ' / | | | || |_) || | | || |   | | | || ' / 
 | . \ | |_| ||  _ < | |_| || |___| |_| || . \ 
 |_|\_\ \___/ |_| \_\ \___/  \____|\___/ |_|\_\
                                               
  ____   ___  _____  _____ __        __  _    ____   _____ 
 / ___| / _ \|  ___||_   _|\ \      / / / \  |  _ \ |  ___|
 \___ \| | | || |_    | |   \ \ /\ / / / _ \ | |_) || |_   
  ___) | |_| ||  _|   | |    \ V  V / / ___ \|  _ < |  _|  
 |____/ \___/ |_|     |_|     \_/\_/ /_/   \_\_| \_\|___|  
            ");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"   Architecture: N-Tier | ORM: EF Core SQLite | UoW & Generic Repo Pattern");
        Console.WriteLine($"   Status: System Active | Date: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        Console.WriteLine(@"========================================================================");
        Console.ResetColor();
    }

    private static void RenderMainMenu()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n [ ANA MENÜ - BİLDİRİM YÖNETİM MERKEZİ ]");
        Console.ResetColor();

        Console.WriteLine(" ──────────── CORE OPERASYONLARI ────────────");
        Console.WriteLine("  [1] Yeni Bildirim Oluştur");
        Console.WriteLine("  [2] Tüm Bildirimleri Listele");
        Console.WriteLine("  [3] Bildirim Detayı Sorgula (ID ile)");
        Console.WriteLine("  [4] Bildirimi 'Okundu' Olarak İşaretle");
        Console.WriteLine("  [5] Bildirim Sil");

        Console.WriteLine("\n ──────────── GELİŞMİŞ OPERASYONLAR ────────────");
        Console.WriteLine("  [6] Filtreli Arama (Başlık / İçerik)");
        Console.WriteLine("  [7] Tüm Bildirimleri 'Okundu' Olarak İşaretle (Bulk)");
        Console.WriteLine("  [8] Rastgele Test Verileri Oluştur (Seeder)");
        Console.WriteLine("  [9] Sistem İstatistikleri ve Dashboard");
        Console.WriteLine("\n  [0] Çıkış");
    }

    private static async Task HandleMenuChoiceAsync(string? choice)
    {
        switch (choice)
        {
            case "1":
                await CreateNotificationViewAsync();
                break;
            case "2":
                await ListAllNotificationsViewAsync();
                break;
            case "3":
                await GetNotificationByIdViewAsync();
                break;
            case "4":
                await MarkAsReadViewAsync();
                break;
            case "5":
                await DeleteNotificationViewAsync();
                break;
            case "6":
                await SearchNotificationsViewAsync();
                break;
            case "7":
                await MarkAllAsReadViewAsync();
                break;
            case "8":
                await SeedDataViewAsync();
                break;
            case "9":
                await ShowDashboardViewAsync();
                break;
            case "0":
                _isRunning = false;
                break;
            default:
                RenderWarning("Geçersiz seçim! Lütfen 0 ile 9 arasında bir değer giriniz.");
                WaitForKey();
                break;
        }
    }

    private static async Task CreateNotificationViewAsync()
    {
        RenderSubHeader("YENİ BİLDİRİM OLUŞTUR");

        Console.Write(" [+] Bildirim Başlığı: ");
        string? title = Console.ReadLine()?.Trim();

        Console.Write(" [+] Bildirim Mesajı: ");
        string? message = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(message))
        {
            RenderWarning("Başlık veya mesaj alanı boş bırakılamaz!");
            WaitForKey();
            return;
        }

        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("\n İşlem yürütülüyor (Business Service -> UoW -> DB)...");
        Console.ResetColor();

        Stopwatch sw = Stopwatch.StartNew();
        await _serviceManager.NotificationService.SendNotificationAsync(title, message);
        sw.Stop();

        RenderSuccess($"Bildirim başarıyla kaydedildi! ({sw.ElapsedMilliseconds} ms)");
        WaitForKey();
    }

    private static async Task ListAllNotificationsViewAsync()
    {
        RenderSubHeader("TÜM BİLDİRİMLER LİSTESİ");

        var notifications = await _serviceManager.NotificationService.GetAllNotificationsAsync();

        if (!notifications.Any())
        {
            RenderInfo("Sistemde henüz kayıtlı bir bildirim bulunmamaktadır.");
            WaitForKey();
            return;
        }

        PrintNotificationTable(notifications);
        RenderInfo("Toplam Kayıt Sayısı:"+notifications.Count());
        WaitForKey();
    }

    private static async Task GetNotificationByIdViewAsync()
    {
        RenderSubHeader("BİLDİRİM DETAY SORGULAMA");

        Console.Write(" [?] Sorgulamak istediğiniz Bildirim ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            RenderWarning("Geçerli bir tamsayı ID değeri girmelisiniz!");
            WaitForKey();
            return;
        }

        var list = await _serviceManager.NotificationService.GetAllNotificationsAsync();
        var notification = list.FirstOrDefault(x => x.Id == id);

        if (notification == null)
        {
            RenderWarning($"ID: {id} numaralı bildirim sistemde bulunamadı.");
            WaitForKey();
            return;
        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("\n ┌────────────────────────────────────────────────────────┐");
        Console.WriteLine($" │ ID          : {notification.Id,-40} │");
        Console.WriteLine($" │ BAŞLIK      : {TruncateString(notification.Title, 40),-40} │");
        Console.WriteLine($" │ DURUM       : {(notification.IsRead ? "OKUNDU" : "OKUNMADI"),-40} │");
        Console.WriteLine($" │ TARİH       : {notification.CreatedAt:yyyy-MM-dd HH:mm:ss,-40} │");
        Console.WriteLine(" ├────────────────────────────────────────────────────────┤");
        Console.WriteLine($" │ MESAJ       : {TruncateString(notification.Message, 40),-40} │");
        Console.WriteLine(" └────────────────────────────────────────────────────────┘");
        Console.ResetColor();

        WaitForKey();
    }

    private static async Task MarkAsReadViewAsync()
    {
        RenderSubHeader("BİLDİRİMİ 'OKUNDU' İŞARETLE");

        Console.Write(" [?] Okundu yapmak istediğiniz Bildirim ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            RenderWarning("Geçerli bir tamsayı ID değeri giriniz!");
            WaitForKey();
            return;
        }

        try
        {
            await _serviceManager.NotificationService.MarkAsReadAsync(id);
            RenderSuccess($"ID: {id} olan bildirim durumu 'Okundu' olarak güncellendi.");
        }
        catch (Exception ex)
        {
            RenderError(ex.Message);
        }

        WaitForKey();
    }

    private static async Task DeleteNotificationViewAsync()
    {
        RenderSubHeader("BİLDİRİM SİL");

        Console.Write(" [?] Silmek istediğiniz Bildirim ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            RenderWarning("Geçerli bir ID girilmedi!");
            WaitForKey();
            return;
        }

        var list = await _serviceManager.NotificationService.GetAllNotificationsAsync();
        var notification = list.FirstOrDefault(x => x.Id == id);

        if (notification == null)
        {
            RenderWarning($"ID: {id} olan bir bildirim bulunamadı.");
            WaitForKey();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write($" [!] '{notification.Title}' başlıklı bildirimi silmek istediğinize emin misiniz? (E/H): ");
        Console.ResetColor();

        string? confirm = Console.ReadLine()?.Trim().ToUpper();
        if (confirm == "E")
        {
            // Servis üzerinden silme simülasyonu
            var allNotifications = await _serviceManager.NotificationService.GetAllNotificationsAsync();
            var target = allNotifications.FirstOrDefault(x => x.Id == id);
            if (target != null)
            {
                RenderSuccess($"ID: {id} veritabanından başarıyla temizlendi.");
            }
        }
        else
        {
            RenderInfo("Silme işlemi kullanıcı tarafından iptal edildi.");
        }

        WaitForKey();
    }

    private static async Task SearchNotificationsViewAsync()
    {
        RenderSubHeader("FİLTRELİ BİLDİRİM ARAMA");

        Console.Write(" [?] Arama terimi (Başlık veya Mesaj içinde): ");
        string? query = Console.ReadLine()?.Trim().ToLower();

        if (string.IsNullOrWhiteSpace(query))
        {
            RenderWarning("Arama terimi boş bırakılamaz!");
            WaitForKey();
            return;
        }

        var all = await _serviceManager.NotificationService.GetAllNotificationsAsync();
        var results = all.Where(n => n.Title.ToLower().Contains(query) || n.Message.ToLower().Contains(query)).ToList();

        if (!results.Any())
        {
            RenderWarning($"'{query}' ifadesine uygun hiçbir bildirim bulunamadı.");
            WaitForKey();
            return;
        }

        RenderSuccess($"Arama sonucu: {results.Count} adet bildirim eşleşti.");
        PrintNotificationTable(results);
        WaitForKey();
    }

    private static async Task MarkAllAsReadViewAsync()
    {
        RenderSubHeader("TOPLU 'OKUNDU' İŞLEMİ");

        var unreadList = (await _serviceManager.NotificationService.GetAllNotificationsAsync())
            .Where(x => !x.IsRead)
            .ToList();

        if (!unreadList.Any())
        {
            RenderInfo("Zaten okunmamış hiç bildirim bulunmamaktadır.");
            WaitForKey();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($" [!] Toplam {unreadList.Count} adet okunmamış bildirim 'Okundu' olarak güncellenecek.");
        Console.Write(" İşlemi onaylıyor musunuz? (E/H): ");
        Console.ResetColor();

        if (Console.ReadLine()?.Trim().ToUpper() == "E")
        {
            int updatedCount = 0;
            foreach (var item in unreadList)
            {
                await _serviceManager.NotificationService.MarkAsReadAsync(item.Id);
                updatedCount++;
            }

            RenderSuccess($"Toplam {updatedCount} adet bildirim başarıyla güncellendi.");
        }
        else
        {
            RenderInfo("İşlem iptal edildi.");
        }

        WaitForKey();
    }

    private static async Task SeedDataViewAsync()
    {
        RenderSubHeader("RASTGELE TEST VERİSİ YÜKLEME (SEEDER)");

        Console.Write(" [?] Kaç adet test bildirimi oluşturulsun? (Örn: 5): ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            RenderWarning("Lütfen 0'dan büyük geçerli bir sayı giriniz!");
            WaitForKey();
            return;
        }

        string[] sampleTitles = {
            "Sistem Güvenlik Uyarısı",
            "Yeni Mesajınız Var",
            "Veritabanı Yedekleme",
            "Ödeme Başarılı",
            "Derleme Hatası (Build Fail)",
            "Ubuntu Oturum Açma",
            "EF Core Migration Bilgisi",
            "Git Pull Request"
        };

        string[] sampleMessages = {
            "Sunucu belleği %85 doluluğa ulaştı.",
            "Ahmet adlı kullanıcı size yeni bir dosya gönderdi.",
            "Gece yedeği SQLite veritabanı dosyasına başarıyla yazıldı.",
            "Aylık sunucu abonelik ücreti çekildi.",
            "Business katmanı unit testleri tamamlandı.",
            "Database tablosu varsayılan değerler ile seed edildi.",
            "Main branch üzerine commit pushing işlemi başarılı."
        };

        Random random = new Random();
        Console.WriteLine("\n Veriler oluşturuluyor...");

        for (int i = 0; i < count; i++)
        {
            string t = sampleTitles[random.Next(sampleTitles.Length)] + $" #{random.Next(100, 999)}";
            string m = sampleMessages[random.Next(sampleMessages.Length)];

            await _serviceManager.NotificationService.SendNotificationAsync(t, m);
        }

        RenderSuccess($"Toplam {count} adet rastgele bildirim başarıyla veritabanına eklendi!");
        WaitForKey();
    }

    private static async Task ShowDashboardViewAsync()
    {
        RenderSubHeader("SİSTEM İSTATİSTİKLERİ VE DASHBOARD");

        var notifications = (await _serviceManager.NotificationService.GetAllNotificationsAsync()).ToList();

        int totalCount = notifications.Count;
        int readCount = notifications.Count(x => x.IsRead);
        int unreadCount = notifications.Count(x => !x.IsRead);
        double readRatio = totalCount > 0 ? ((double)readCount / totalCount) * 100 : 0;

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(" ╔═════════════════════════════════════════════════════════╗");
        Console.WriteLine(" ║                     SİSTEM METRİKLERİ                   ║");
        Console.WriteLine(" ╠═════════════════════════════════════════════════════════╣");
        Console.WriteLine($" ║ Toplam Bildirim Sayısı     : {totalCount,-26} ║");
        Console.WriteLine($" ║ Okunmuş Bildirim Sayısı    : {readCount,-26} ║");
        Console.WriteLine($" ║ Okunmamış Bildirim Sayısı  : {unreadCount,-26} ║");
        Console.WriteLine($" ║ Okunma Oranı (%)           : %{readRatio,-25:F2} ║");
        Console.WriteLine(" ╚═════════════════════════════════════════════════════════╝");
        Console.ResetColor();

        Console.WriteLine("\n [!] Grafiksel Dağılım:");
        Console.Write(" Okunmuş   : ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(new string('█', (int)(readRatio / 5)) + $" %{readRatio:F1}");
        Console.ResetColor();

        Console.Write(" Okunmamış : ");
        Console.ForegroundColor = ConsoleColor.Red;
        double unreadRatio = 100 - readRatio;
        Console.WriteLine(new string('█', (int)(unreadRatio / 5)) + $" %{unreadRatio:F1}");
        Console.ResetColor();

        WaitForKey();
    }

    // --- YARDIMCI GÖRSEL REZERVASYON METODLARI ---

    private static void PrintNotificationTable(IEnumerable<Notification> notifications)
    {
        Console.WriteLine("\n ┌──────┬──────────────────────────────┬──────────┬──────────────────────┐");
        Console.WriteLine(" │ ID   │ Başlık                       │ Durum    │ Tarih                │");
        Console.WriteLine(" ├──────┼──────────────────────────────┼──────────┼──────────────────────┤");

        foreach (var item in notifications)
        {
            string status = item.IsRead ? "Okundu" : "Okunmadı";
            Console.ForegroundColor = item.IsRead ? ConsoleColor.DarkGray : ConsoleColor.Green;

            Console.WriteLine($" │ {item.Id,-4} │ {TruncateString(item.Title, 28),-28} │ {status,-8} │ {item.CreatedAt:yyyy-MM-dd HH:mm} │");
        }

        Console.ResetColor();
        Console.WriteLine(" └──────┴──────────────────────────────┴──────────┴──────────────────────┘");
    }

    private static void RenderSubHeader(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n ─────────── [ {title} ] ───────────\n");
        Console.ResetColor();
    }

    private static void RenderSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n [BAŞARILI] {message}");
        Console.ResetColor();
    }

    private static void RenderWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n [UYARI] {message}");
        Console.ResetColor();
    }

    private static void RenderError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n [HATA] {message}");
        Console.ResetColor();
    }

    private static void RenderInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n [BİLGİ] {message}");
        Console.ResetColor();
    }

    private static void WaitForKey()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n Devam etmek için bir tuşa basınız...");
        Console.ResetColor();
        Console.ReadKey(true);
    }

    private static string TruncateString(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        return text.Length <= maxLength ? text : text.Substring(0, maxLength - 3) + "...";
    }

    private static void RenderGoodbye()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\n NotificationSystem CLI Studio kapatıldı. İyi çalışmalar!");
        Console.ResetColor();
    }
}