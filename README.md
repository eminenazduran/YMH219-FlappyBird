# YMH219-FlappyBird — Flappy Bird Benzeri Masaüstü Oyunu

## 1. Proje Adı ve Kısa Açıklama
**Proje Adı:** Flappy Bird Benzeri Masaüstü Oyunu (`YMH219-FlappyBird`)  
**Ders:** Nesne Tabanlı Programlama (YMH 219) — 3. Uygulama Ödevi  

**Projenin Amacı:**  
Bu proje, **Windows Forms** üzerinde zamanlayıcı (`Timer`) ve klavye/fare olaylarının (`KeyDown`, `KeyUp`, `PreviewKeyDown`, `MouseDown`) kullanıldığı nesne tabanlı bir masaüstü oyunudur. Projenin temel amacı; görsel bileşenlerin (`PictureBox`, `Panel`, `Label`) çalışma zamanında hareket ettirilmesi, sınır kesişimleriyle (`Bounds.IntersectsWith`) çarpışma kontrolünün gerçekleştirilmesi ve oyun durumunun (skor, hız, seviye, zorluk, oyuncu ve engel nesneleri) **Nesne Tabanlı Programlama (OOP)** ilkelerine uygun sınıflar aracılığıyla yönetilmesidir.

---

## 2. Kullanılan Teknoloji / NuGet Paketleri
- **Programlama Dili:** C# 12
- **Çerçeve (Framework):** .NET 8.0 (`net8.0-windows`)
- **Kullanıcı Arayüzü:** Windows Forms (WinForms) & GDI+ (`System.Drawing`, `System.Drawing.Drawing2D`)
- **Ses Altyapısı:** `System.Media.SoundPlayer` (Bellek içi `MemoryStream` üzerinden gerçek zamanlı PCM WAV ses sentezi)
- **Veri Saklama:** `System.IO` (Dosya tabanlı kalıcı yüksek skor kaydı — `highscore.txt`)
- **Geliştirme Ortamı:** Visual Studio 2022 / .NET CLI
- **Harici NuGet Paketleri:** Harici üçüncü parti NuGet paketi kullanılmamıştır; tüm grafik ve ses bileşenleri standart .NET kütüphaneleri ile harici dosya bağımlılığı olmadan çalışma zamanında üretilmektedir.

---

## 3. Kurulum ve Çalıştırma Adımları

### Yöntem 1: Visual Studio ile Çalıştırma
1. Bu depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin:
   ```bash
   git clone https://github.com/eminenazduran/YMH219-FlappyBird.git
   ```
2. Proje klasöründeki **`FlappyBirdGame.sln`** çözüm dosyasını **Visual Studio 2022** ile açın.
3. Üst menüden **Start (Başlat)** butonuna tıklayın veya klavyeden **`F5`** tuşuna basın.

### Yöntem 2: .NET CLI (Terminal) ile Çalıştırma
Proje dizininde bir terminal (PowerShell veya CMD) açarak aşağıdaki komutları çalıştırın:
```powershell
dotnet build
dotnet run
```

---

## 4. Uygulamanın Temel Özellikleri

### Asgari Gereksinimler ve Ders Kavramları
- **Klavye/Fare Kontrolü ve Yer Çekimi Fiziği:**
  - Oyuncu (kuş); `SPACE`, `Yukarı Ok (↑)`, `W` tuşları veya `Sol Fare Tıkı` ile yukarı doğru ivmelenir ve her `Timer` adımında yer çekimi (`Gravity`) etkisiyle aşağı doğru düşer.
  - `KeyDown`, `KeyUp` ve `PreviewKeyDown` olayları birlikte kullanılarak tuş basılı tutulduğunda kontrolsüz yükselme engellenmiş ve yön tuşlarının form tarafından kesintisiz yakalanması sağlanmıştır.
- **Çoklu Engel Hareketi ve Yeniden Konumlandırma:**
  - Ekranda aynı anda **3 adet engel çifti** (Üst ve Alt Boru olmak üzere toplam 6 `PictureBox`) sağdan sola doğru hareket eder.
  - Ekranın sol sınırından çıkan engeller (`IsOffScreen()`), en sağdaki engelin arkasına rastgele yeni bir geçiş boşluğu yüksekliği ile otomatik olarak yeniden konumlandırılır (`Reposition()`).
- **Çarpışma Kontrolü ve Game Over Ekranı:**
  - Kuşun çarpışma kutusu (`Hitbox`) herhangi bir engele veya zemine çarptığında (`IntersectsWith`) oyun döngüsü durdurulur ve çarpışma nedenini, anlık skoru, en yüksek rekoru ve ulaşılan seviyeyi içeren **Game Over** paneli gösterilir.
- **Skor Sayacı ve Yeni Oyun / Yeniden Başlatma:**
  - Kuş her engel çiftini başarıyla geçtiğinde (`TryMarkAsPassed`) skor `1` artar.
  - **Yeni Oyun / Yeniden Başlat** butonları veya `SPACE` / `ENTER` / `R` kısayolları ile tüm oyun durumu sıfırlanarak yeni oyun başlatılır. `P` tuşu ile oyun duraklatılıp devam ettirilebilir.

### İsteğe Bağlı Geliştirmeler (Tamamı Uygulandı)
1. **En Yüksek Skoru Dosyada Saklama (`HighScoreStorage`):**
   - Her zorluk seviyesi (`Kolay`, `Normal`, `Zor`) için elde edilen en yüksek skorlar `highscore.txt` dosyasına otomatik olarak kaydedilir ve uygulama tekrar açıldığında dosyadan okunur.
2. **Seviye İlerledikçe Hızın Artması (`GameState`):**
   - Belirli sayıda engel geçildikçe oyuncunun seviyesi (`Level`) yükselir, ekranda seviye atlama bildirimi gösterilir ve engellerin hareket hızı (`PipeSpeed`) kademeli olarak artar.
3. **Ses Efektleri ve Farklı Zorluk Seviyeleri (`SoundManager` & `DifficultyConfig`):**
   - **Zorluk Seviyeleri:** Alt kontrol çubuğundaki seçim kutusundan (`ComboBox`) **Kolay**, **Normal** ve **Zor** modları seçilebilir. Her mod boru geçiş aralığını, yer çekimini ve başlangıç/maksimum engel hızını değiştirir.
   - **Ses Efektleri:** Harici `.wav` dosyasına ihtiyaç duymadan bellek içinde sentezlenen retro ses efektleri (kanat çırpma, skor kazanma, seviye atlama ve çarpışma) asenkron olarak çalınır; alt bardaki **Ses Efekti** kutucuğu ile istenildiğinde sessize alınabilir.

### Nesne Tabanlı Sınıf Mimarisi (OOP)
| Sınıf / Dosya | Sorumluluk Açıklaması |
| :--- | :--- |
| [`Form1.cs`](Form1.cs) | Ana pencere, `Timer` oyun döngüsü, klavye/fare olayları ve arayüz güncellemeleri. |
| [`Models/BirdPlayer.cs`](Models/BirdPlayer.cs) | Oyuncu (kuş) nesnesi; dikey hız (`VelocityY`), yer çekimi (`Gravity`), zıplama kuvveti (`JumpStrength`), kanat animasyon karesi ve zemin çarpışma kontrolü. |
| [`Models/PipeObstacle.cs`](Models/PipeObstacle.cs) | Engel çifti nesnesi; üst ve alt boru kontrolleri (`TopPipe`, `BottomPipe`), sola hareket (`MoveLeft`), ekran dışı kontrolü, rastgele yeniden konumlandırma (`Reposition`) ve çarpışma/skor geçiş kontrolü. |
| [`Models/GameState.cs`](Models/GameState.cs) | Oyunun anlık skoru (`Score`), rekoru (`HighScore`), seviyesi (`Level`), engel hızı (`PipeSpeed`) ve durum bayraklarının (`IsRunning`, `IsGameOver`, `IsPaused`) kapsüllenmiş yönetimi. |
| [`Models/DifficultyLevel.cs`](Models/DifficultyLevel.cs) | `Kolay`, `Normal`, `Zor` zorluk seviyeleri (`DifficultyLevel` enum) ve fizik/hız parametreleri (`DifficultyConfig`). |
| [`Services/HighScoreStorage.cs`](Services/HighScoreStorage.cs) | En yüksek skorların `highscore.txt` dosyasına güvenli (`try-catch`) okuma/yazma işlemleri. |
| [`Services/SoundManager.cs`](Services/SoundManager.cs) | Bellek içi PCM WAV ses efekti üretimi ve `SoundPlayer` ile yönetimi. |
| [`Services/SpriteRenderer.cs`](Services/SpriteRenderer.cs) | Kuş, 3B borular, çimenli zemin ve bulut görsellerinin çalışma zamanında GDI+ ile çizimi. |

---

## 5. Ekran Görüntüleri

### Başlangıç (Karşılama) Ekranı
![Başlangıç Ekranı](screenshots/baslangic-ekrani.png)

### Oyun İçi Oynanış ve Seviye/Hız Artışı Ekranı
![Oynanış Ekranı](screenshots/oynanis-ekrani.png)

### Oyun Bitti (Game Over) ve Skor/Rekor Ekranı
![Game Over Ekranı](screenshots/gameover-ekrani.png)

---

## 6. Bilinen Sınırlamalar / Geliştirme Notları
- Uygulama **Windows Forms** altyapısını kullandığından yalnızca Windows işletim sisteminde (`net8.0-windows`) çalışmaktadır.
- Görsel bileşenler (`Bitmap`) ve ses efektleri (`MemoryStream` WAV) çalışma zamanında kod ile üretildiği için harici resim veya ses dosyalarının eksikliği/taşınması kaynaklı dosya bulunamadı hataları yaşanmaz.
- Titreme (flickering) oluşmaması için form üzerinde `DoubleBuffered = true` özelliği etkinleştirilmiş ve kuş animasyon kareleri bellekte önbelleğe (cache) alınmıştır.
- Zorluk seviyesi seçimi oyun başlamadan önce, oyun bittiğinde veya oyun `P` tuşu ile duraklatıldığında değiştirilebilir; aktif uçuş esnasında klavye odağının bozulmaması için seçim kutusu otomatik kilitlenir.

---

## 7. Öğrenci Bilgileri
- **Adı Soyadı:** Emine Naz Duran
- **Öğrenci Numarası:** 235541093
- **Ders:** YMH 219 — Nesne Tabanlı Programlama
