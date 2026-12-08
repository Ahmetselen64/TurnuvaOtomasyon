# TurnuvaOtomasyon
# ⚽ Amatör Futbol Turnuva Yönetim Otomasyonu

**ASP.NET Core MVC (.NET 9)**, **Entity Framework Core (Code First)** ve **SQLite** kullanılarak geliştirilmiş; amatör futbol ve halı saha turnuvalarının fikstür, puan durumu, oyuncu istatistikleri, kart cezaları ve yapay zekâ destekli maç analizlerini tek merkezden yöneten web uygulamasıdır.

> **Not:** Bu proje, **Bursa Uludağ Üniversitesi – İnegöl İşletme Fakültesi Yönetim Bilişim Sistemleri Bölümü** *Web Tabanlı Programlama* dersi final projesi kapsamında geliştirilmiştir.

---

## 🚀 Öne Çıkan Özellikler

* **Canlı Puan Durumu & Son 5 Maç Formu:** Oynanan maç sonuçlarına göre puan, averaj ve son 5 maç form (`G` / `B` / `M`) rozetleri otomatik hesaplanır.
* **Maç Merkezi & Otomatik Kart/Ceza Kuralı:**
  * Maç bazlı gol, asist, reyting (1.0 – 10.0) ve kart girişi yapılabilir.
  * Bir maçta **2 sarı kart** girildiğinde sistem bunu otomatik olarak **kırmızı kart** kabul eder ve oyuncuyu **Cezalı** statüsüne çeker.
  * Turnuva genelinde **3 sarı kart** sınırına ulaşan veya doğrudan kırmızı kart gören oyuncular otomatik olarak cezalı durumuna düşer.
  * Maçın en yüksek reytingli oyuncusu otomatik olarak **Maçın Adamı ⭐** seçilir.
* **10 Detaylı Mevki & 2D Taktik Sahası:** Oyuncular saha pozisyonlarına (`KL`, `SĞB`, `SLB`, `STP`, `MDO`, `MO`, `MOO`, `SĞK`, `SLK`, `SNT`) göre takım detay sayfasında **2D yeşil futbol sahası** üzerinde dizili olarak görüntülenir.
* **Oyuncu Performans Grafikleri & VS Karşılaştırma:**
  * **Chart.js** entegrasyonu ile oyuncuların maç bazlı reyting değişim eğrileri takip edilir.
  * **Oyuncu Karşılaştır** ekranında iki oyuncu yan yana istatistiksel ve grafiksel olarak kıyaslanır.
* **Yapay Zekâ Destekli Spor Analiz Motoru (`AiAnalizService`):**
  * **AI Maç Önü Tahmini:** Oynanmamış maçlarda iki takımın form, gol ortalaması, reyting ve cezalı oyuncu verilerine göre kazanma olasılıkları ve taktiksel analiz üretir.
  * **AI Maç Özeti & Instagram Metni:** Oynanmış maçlarda tek tıkla (AJAX) maç özeti ve kopyalanabilir sosyal medya paylaşım metni oluşturur.
  * **AI Scout Raporu & Analist Kararı:** Oyuncuların form trendini, güçlü yönlerini ve kart risklerini otomatik raporlar.
  * **AI İdeal Kadro:** Turnuvadaki en yüksek reytingli oyuncuları mevkilerine göre seçerek **2D saha üzerinde haftanın ideal 11'ini** kurar.
* **Rol Bazlı Yetkilendirme (`CookieAuth`):** `Admin` ve `User` rolleri bulunur. Ziyaretçiler ve standart kullanıcılar fikstür, puan durumu ve istatistikleri incelerken; veri ekleme, düzenleme, skor girme ve kullanıcı yönetimi yalnızca `Admin` rolüne açıktır.
* **Modern MVC Bileşenleri:** Dinamik `ViewComponent` liderlik tabloları, jQuery `AJAX` ile sayfa yenilenmeden durum değiştirme, çoklu filtreleme, sayfalama (Paging), `Soft Delete` ve `IFormFile` ile takım logosu / oyuncu fotoğrafı yükleme.

---

## 🛠️ Kullanılan Teknolojiler

* **Backend:** C#, ASP.NET Core MVC (.NET 9.0)
* **ORM & Veritabanı:** Entity Framework Core (Code First), SQLite (`turnuva.db`)
* **Frontend:** HTML5, CSS3, Bootstrap 5, JavaScript (jQuery & AJAX), Chart.js
* **Kimlik Doğrulama:** ASP.NET Core Cookie Authentication & Policy-Based Authorization

---

## 💻 Kurulum ve Çalıştırma

Projeyi yerel bilgisayarınızda çalıştırmak için **.NET 9.0 SDK** kurulu olmalıdır.

1. Depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin:
   ```bash
   git clone [https://github.com/Ahmetselen64/TurnuvaOtomasyon.git](https://github.com/Ahmetselen64/TurnuvaOtomasyon.git)
   ```
2. Proje dizinine girin:
   ```bash
   cd "TurnuvaOtomasyon/Amatör Futbol Turnuva Yönetim Otomasyonu/TurnuvaOtomasyon"
   ```
3. Uygulamayı başlatın (hazır `turnuva.db` veritabanı proje içerisinde yer almaktadır):
   ```bash
   dotnet run
   ```
4. Tarayıcınızdan terminalde belirtilen adrese gidin (örneğin `http://localhost:5090`).

---

## 🔐 Varsayılan Test Hesapları

| Rol | Kullanıcı Adı | Parola | Yetkiler |
| :--- | :--- | :--- | :--- |
| **Yönetici (Admin)** | `admin` | `1234` | Turnuva, takım, oyuncu, maç/performans ve kullanıcı yönetimi |
| **Standart Üye (User)** | `uye` | `1234` | Puan durumu, fikstür, oyuncu detayları ve karşılaştırma ekranları |

---

## 👤 Geliştirici

* **Ahmet Selen** – [GitHub (@Ahmetselen64)](https://github.com/Ahmetselen64)
