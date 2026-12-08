using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TurnuvaOtomasyon.Models;

namespace TurnuvaOtomasyon.Services;

public class AiMacTahminSonuc
{
    public string EvSahibiAdi { get; set; } = string.Empty;
    public string DeplasmanAdi { get; set; } = string.Empty;
    public int EvSahibiYuzde { get; set; }
    public int BeraberlikYuzde { get; set; }
    public int DeplasmanYuzde { get; set; }
    public string TaktikselYorum { get; set; } = string.Empty;
    public double EvFormPuan { get; set; }
    public double DepFormPuan { get; set; }
    public double EvGolOrt { get; set; }
    public double DepGolOrt { get; set; }
    public double EvOrtReyting { get; set; }
    public double DepOrtReyting { get; set; }
    public int EvEksikSayisi { get; set; }
    public int DepEksikSayisi { get; set; }
    public string MotorKaynagi { get; set; } = "Yerel İstatistiksel AI Motoru";
}

public class AiMacRaporSonuc
{
    public string SpikerOzeti { get; set; } = string.Empty;
    public string InstagramMetni { get; set; } = string.Empty;
    public string MotorKaynagi { get; set; } = "Yerel İstatistiksel AI Motoru";
}

public class AiScoutRaporSonuc
{
    public string FormEtiketi { get; set; } = "İstikrarlı ⚖️";
    public string FormBadgeClass { get; set; } = "bg-info text-dark";
    public string MevkiKatkiYorumu { get; set; } = string.Empty;
    public string DisiplinUyarisi { get; set; } = string.Empty;
    public bool DisiplinRiskiVar { get; set; }
    public List<string> GucluYonler { get; set; } = new();
    public List<string> GelisimRiskAlanlari { get; set; } = new();
    public string MotorKaynagi { get; set; } = "Yerel İstatistiksel AI Motoru";
}

public class AiKarsilastirmaSonuc
{
    public string OneCikanOyuncu { get; set; } = string.Empty;
    public string KararMetni { get; set; } = string.Empty;
    public string MotorKaynagi { get; set; } = "Yerel İstatistiksel AI Motoru";
}

public class IdealKadroOyuncuItem
{
    public int OyuncuId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public int FormaNo { get; set; }
    public string Mevki { get; set; } = string.Empty;
    public string TakimAdi { get; set; } = string.Empty;
    public double OrtalamaReyting { get; set; }
    public int Gol { get; set; }
    public int Asist { get; set; }
    public double PitchLeft { get; set; }
    public double PitchTop { get; set; }
}

public class IdealKadroSonuc
{
    public List<IdealKadroOyuncuItem> Oyuncular { get; set; } = new();
    public double KadroOrtalamaReyting { get; set; }
    public string TurnuvaAdi { get; set; } = "Tüm Aktif Turnuvalar";
}

public class AiTurnuvaAnalizSonuc
{
    public string EnFormdaTakimOzeti { get; set; } = string.Empty;
    public string OneCikanYildizOzeti { get; set; } = string.Empty;
    public int? OneCikanYildizId { get; set; }
    public string DisiplinOzeti { get; set; } = string.Empty;
    public int CezaliSayisi { get; set; }
}

public class AiAnalizService
{
    private readonly TurnuvaContext _context;
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _httpClientFactory;

    public AiAnalizService(TurnuvaContext context, IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _config = config;
        _httpClientFactory = httpClientFactory;
    }

    // 1. AI MAÇ ÖNÜ TAHMİNİ & KAZANMA OLASILIĞI
    public async Task<AiMacTahminSonuc?> TahminOlusturAsync(int macId)
    {
        var mac = await _context.Maclar
            .Include(m => m.EvSahibiTakim)
            .Include(m => m.DeplasmanTakim)
            .FirstOrDefaultAsync(m => m.MacId == macId && m.Durum == 1);

        if (mac == null || mac.EvSahibiTakim == null || mac.DeplasmanTakim == null)
            return null;

        var evStats = await HesaplaTakimGucAsync(mac.EvSahibiTakimId);
        var depStats = await HesaplaTakimGucAsync(mac.DeplasmanTakimId);

        // Ağırlıklı güç puanı: Form (%35) + Gol Ortalaması (%20) + Oyuncu Reytingi (%35) - Eksik Cezası (%10) + Saha Avantajı
        double evGuc = (evStats.FormPuani * 2.2) + (evStats.GolOrt * 8.0) + (evStats.OrtReyting * 5.0) - (evStats.EksikSayisi * 5.5) + 4.0;
        double depGuc = (depStats.FormPuani * 2.2) + (depStats.GolOrt * 8.0) + (depStats.OrtReyting * 5.0) - (depStats.EksikSayisi * 5.5);

        evGuc = Math.Max(15.0, evGuc);
        depGuc = Math.Max(15.0, depGuc);

        double fark = Math.Abs(evGuc - depGuc);
        int beraberlikYuzde = (int)Math.Round(Math.Clamp(28.0 - (fark * 0.45), 14.0, 32.0));
        int kalan = 100 - beraberlikYuzde;
        int evYuzde = (int)Math.Round(kalan * (evGuc / (evGuc + depGuc)));
        evYuzde = Math.Clamp(evYuzde, 10, kalan - 10);
        int depYuzde = 100 - beraberlikYuzde - evYuzde;

        // Taktiksel Türkçe yorum oluştur
        var sb = new StringBuilder();
        string favori = evYuzde > depYuzde + 4 ? mac.EvSahibiTakim.TakimAdi
            : depYuzde > evYuzde + 4 ? mac.DeplasmanTakim.TakimAdi
            : string.Empty;

        if (!string.IsNullOrEmpty(favori))
        {
            int favYuzde = Math.Max(evYuzde, depYuzde);
            sb.Append($"{favori}, son maçlardaki form grafiği ve kadro reyting ortalamasıyla karşılaşmaya %{favYuzde} kazanma olasılığıyla bir adım önde çıkıyor. ");
        }
        else
        {
            sb.Append($"{mac.EvSahibiTakim.TakimAdi} ile {mac.DeplasmanTakim.TakimAdi} arasındaki mücadelede iki ekibin güç dengesi oldukça yakın görünüyor ve orta saha kontrolü sonucu belirleyecek. ");
        }

        sb.Append($"Ev sahibi ekip maç başına {evStats.GolOrt:0.0} gol ve {evStats.OrtReyting:0.00} kadro reytingi ortalamasıyla oynarken, deplasman temsilcisi {depStats.GolOrt:0.0} gol ve {depStats.OrtReyting:0.00} reyting ortalaması yakaladı. ");

        if (!string.IsNullOrEmpty(evStats.OnemliEksikAdi))
        {
            sb.Append($"{mac.EvSahibiTakim.TakimAdi} cephesinde önemli isim {evStats.OnemliEksikAdi} cezalı/sakat olduğu için teknik heyetin hücum/savunma planında alternatif üretmesi gerekecek. ");
        }
        if (!string.IsNullOrEmpty(depStats.OnemliEksikAdi))
        {
            sb.Append($"{mac.DeplasmanTakim.TakimAdi} tarafında ise {depStats.OnemliEksikAdi} eksikliği kadro derinliğini doğrudan etkileyebilir.");
        }
        if (string.IsNullOrEmpty(evStats.OnemliEksikAdi) && string.IsNullOrEmpty(depStats.OnemliEksikAdi))
        {
            sb.Append("İki takımın da kritik eksiğinin bulunmaması yüksek tempolu ve gollü bir karşılaşma vadediyor.");
        }

        string yorum = sb.ToString().Trim();
        string kaynak = "Yerel İstatistiksel AI Motoru";

        // Opsiyonel Hibrit Gemini API denemesi (API anahtarı doluysa)
        var geminiYorum = await TryGeminiPromptAsync(
            $"Amatör futbol maçı ön analizi yaz (en fazla 3 cümle, Türkçe, profesyonel spor analisti diliyle). " +
            $"Maç: {mac.EvSahibiTakim.TakimAdi} vs {mac.DeplasmanTakim.TakimAdi}. " +
            $"Tahmin: Ev %{evYuzde}, Beraberlik %{beraberlikYuzde}, Deplasman %{depYuzde}. " +
            $"Ev gol ort: {evStats.GolOrt:0.0}, reyting: {evStats.OrtReyting:0.0}, eksik: {evStats.OnemliEksikAdi ?? "yok"}. " +
            $"Dep gol ort: {depStats.GolOrt:0.0}, reyting: {depStats.OrtReyting:0.0}, eksik: {depStats.OnemliEksikAdi ?? "yok"}.");

        if (!string.IsNullOrWhiteSpace(geminiYorum))
        {
            yorum = geminiYorum;
            kaynak = "Hibrit Gemini AI Motoru";
        }

        return new AiMacTahminSonuc
        {
            EvSahibiAdi = mac.EvSahibiTakim.TakimAdi,
            DeplasmanAdi = mac.DeplasmanTakim.TakimAdi,
            EvSahibiYuzde = evYuzde,
            BeraberlikYuzde = beraberlikYuzde,
            DeplasmanYuzde = depYuzde,
            TaktikselYorum = yorum,
            EvFormPuan = evStats.FormPuani,
            DepFormPuan = depStats.FormPuani,
            EvGolOrt = Math.Round(evStats.GolOrt, 2),
            DepGolOrt = Math.Round(depStats.GolOrt, 2),
            EvOrtReyting = Math.Round(evStats.OrtReyting, 2),
            DepOrtReyting = Math.Round(depStats.OrtReyting, 2),
            EvEksikSayisi = evStats.EksikSayisi,
            DepEksikSayisi = depStats.EksikSayisi,
            MotorKaynagi = kaynak
        };
    }

    // 2. TEK TIKLA AI MAÇ ÖZETİ & INSTAGRAM PAYLAŞIM METNİ
    public async Task<AiMacRaporSonuc?> MacRaporuOlusturAsync(int macId)
    {
        var mac = await _context.Maclar
            .Include(m => m.Turnuva)
            .Include(m => m.EvSahibiTakim)
            .Include(m => m.DeplasmanTakim)
            .Include(m => m.Performanslar.Where(p => p.Durum == 1))
                .ThenInclude(p => p.Oyuncu)
                    .ThenInclude(o => o!.Takim)
            .FirstOrDefaultAsync(m => m.MacId == macId && m.Durum == 1 && m.OynandiMi == 1);

        if (mac == null) return null;

        string evAdi = mac.EvSahibiTakim?.TakimAdi ?? "Ev Sahibi";
        string depAdi = mac.DeplasmanTakim?.TakimAdi ?? "Deplasman";
        int evSkor = mac.EvSahibiSkor ?? 0;
        int depSkor = mac.DeplasmanSkor ?? 0;
        int fark = Math.Abs(evSkor - depSkor);
        string turnuvaAdi = mac.Turnuva?.TurnuvaAdi ?? "Amatör Futbol Turnuvası";

        var perf = mac.Performanslar.Where(p => p.Durum == 1 && p.Oyuncu != null).OrderByDescending(p => p.Reyting).ToList();
        var motm = perf.FirstOrDefault();
        var golculer = perf.Where(p => p.Gol > 0).OrderByDescending(p => p.Gol).ToList();
        var asistciler = perf.Where(p => p.Asist > 0).OrderByDescending(p => p.Asist).ToList();
        var kirmizilar = perf.Where(p => p.KirmiziKart == 1).ToList();

        // a) Spor Spikeri Maç Özeti
        var ozet = new StringBuilder();
        if (evSkor > depSkor)
        {
            string siddet = fark >= 3 ? "farklı ve dominant bir oyunla" : fark == 2 ? "net bir skorla" : "nefes kesen bir mücadele sonunda";
            ozet.Append($"{turnuvaAdi} heyecanında {evAdi}, kendi sahasında ağırladığı {depAdi}'nı {siddet} {evSkor}-{depSkor} mağlup ederek kritik 3 puanı hanesine yazdırdı. ");
        }
        else if (depSkor > evSkor)
        {
            string siddet = fark >= 3 ? "deplasmanda adeta gövde gösterisi yaparak" : "etkili deplasman performansıyla";
            ozet.Append($"{turnuvaAdi} mücadelesinde {depAdi}, {siddet} {evAdi} karşısında sahadan {depSkor}-{evSkor} galip ayrıldı. ");
        }
        else
        {
            ozet.Append($"{turnuvaAdi} kapsamında oynanan {evAdi} - {depAdi} karşılaşmasında iki ekip de üstünlüğü koruyamadı ve zorlu 90 dakika {evSkor}-{depSkor} beraberlikle sona erdi. ");
        }

        if (golculer.Any())
        {
            var golMetni = string.Join(", ", golculer.Take(4).Select(g => $"{g.Oyuncu!.Ad} {g.Oyuncu.Soyad} ({g.Gol} gol)"));
            ozet.Append($"Karşılaşmada fileleri havalandıran isimler {golMetni} oldu. ");
        }

        if (asistciler.Any())
        {
            var topAsist = asistciler.First();
            ozet.Append($"Hücum organizasyonlarında {topAsist.Oyuncu!.Ad} {topAsist.Oyuncu.Soyad} yaptığı {topAsist.Asist} asistle takımının skor üretiminde kilit rol oynadı. ");
        }

        if (motm != null && motm.Oyuncu != null)
        {
            ozet.Append($"Mücadeleye damgasını vuran ve {motm.Reyting:0.0} reytingle 'Maçın Adamı ⭐' seçilen {motm.Oyuncu.Ad} {motm.Oyuncu.Soyad} ({motm.Oyuncu.Takim?.TakimAdi}), hem bitiriciliği hem de oyun liderliğiyle alkış topladı. ");
        }

        if (kirmizilar.Any())
        {
            var kartMetinleri = kirmizilar.Select(k =>
                k.SariKart == 2
                    ? $"{k.Oyuncu!.Ad} {k.Oyuncu.Soyad} (2. sarıdan kırmızı kart)"
                    : $"{k.Oyuncu!.Ad} {k.Oyuncu.Soyad} (direkt kırmızı kart)");
            ozet.Append($"Gergin anların da yaşandığı mücadelede {string.Join(", ", kartMetinleri)} oyun dışı kalarak takımını eksik bıraktı.");
        }

        // b) Instagram Paylaşım Metni
        string tagTurnuva = "#" + new string(turnuvaAdi.Where(char.IsLetterOrDigit).ToArray());
        var ig = new StringBuilder();
        ig.AppendLine($"⚽ MAÇ SONUCU | {turnuvaAdi} 🏆");
        ig.AppendLine($"🔥 {evAdi} {evSkor} - {depSkor} {depAdi}");
        ig.AppendLine();
        if (motm != null && motm.Oyuncu != null)
        {
            ig.AppendLine($"⭐ Maçın Adamı: {motm.Oyuncu.Ad} {motm.Oyuncu.Soyad} ({motm.Reyting:0.0} Reyting | {motm.Gol}G {motm.Asist}A)");
        }
        if (golculer.Any())
        {
            ig.AppendLine($"🥅 Goller: {string.Join(" • ", golculer.Take(4).Select(g => $"{g.Oyuncu!.Ad} {g.Oyuncu.Soyad} ({g.Gol})"))}");
        }
        if (kirmizilar.Any())
        {
            ig.AppendLine($"🟥 Kırmızı Kart: {string.Join(", ", kirmizilar.Select(k => $"{k.Oyuncu!.Ad} {k.Oyuncu.Soyad}"))}");
        }
        ig.AppendLine();
        ig.AppendLine($"📅 {mac.MacTarihi:dd.MM.yyyy} | Sahada ter döken iki ekibi de tebrik ederiz! 👏");
        ig.Append($"{tagTurnuva} #AmatörFutbol #MaçSonucu #TurnuvaOtomasyonu #FutbolAşkı");

        string spikerMetni = ozet.ToString().Trim();
        string kaynak = "Yerel İstatistiksel AI Motoru";

        var geminiOzet = await TryGeminiPromptAsync(
            $"Aşağıdaki amatör futbol maçı için heyecanlı bir spor spikeri ağzıyla 3-4 cümlelik Türkçe maç özeti yaz:\n" +
            $"{spikerMetni}");
        if (!string.IsNullOrWhiteSpace(geminiOzet))
        {
            spikerMetni = geminiOzet;
            kaynak = "Hibrit Gemini AI Motoru";
        }

        return new AiMacRaporSonuc
        {
            SpikerOzeti = spikerMetni,
            InstagramMetni = ig.ToString().Trim(),
            MotorKaynagi = kaynak
        };
    }

    // 3a. AI SCOUT RAPORU (Oyuncu/Details)
    public async Task<AiScoutRaporSonuc?> ScoutRaporuOlusturAsync(int oyuncuId)
    {
        var oyuncu = await _context.Oyuncular
            .Include(o => o.Takim)
            .Include(o => o.MacPerformanslar.Where(p => p.Durum == 1))
                .ThenInclude(p => p.Mac)
            .FirstOrDefaultAsync(o => o.OyuncuId == oyuncuId && o.Durum >= 0);

        if (oyuncu == null) return null;

        var perf = oyuncu.MacPerformanslar
            .Where(p => p.Durum == 1 && p.Mac != null && p.Mac.Durum == 1)
            .OrderBy(p => p.Mac!.MacTarihi)
            .ToList();

        var sonuc = new AiScoutRaporSonuc();
        double ortReyting = perf.Any() ? perf.Average(p => p.Reyting) : 0.0;
        int toplamGol = perf.Any() ? perf.Sum(p => p.Gol) : oyuncu.GolSayisi;
        int toplamAsist = perf.Any() ? perf.Sum(p => p.Asist) : oyuncu.AsistSayisi;
        int toplamSari = perf.Sum(p => p.SariKart);
        int toplamKirmizi = perf.Sum(p => p.KirmiziKart);

        // Form trendi
        if (perf.Count >= 2)
        {
            double sonMac = perf.Last().Reyting;
            double oncekiOrt = perf.Take(perf.Count - 1).Average(p => p.Reyting);
            double delta = sonMac - oncekiOrt;

            if (delta >= 0.4)
            {
                sonuc.FormEtiketi = "Yükselişte 📈";
                sonuc.FormBadgeClass = "bg-success";
            }
            else if (delta <= -0.4)
            {
                sonuc.FormEtiketi = "Düşüşte 📉";
                sonuc.FormBadgeClass = "bg-danger";
            }
            else
            {
                sonuc.FormEtiketi = "İstikrarlı ⚖️";
                sonuc.FormBadgeClass = "bg-info text-dark";
            }
        }
        else if (perf.Count == 1)
        {
            sonuc.FormEtiketi = perf[0].Reyting >= 7.5 ? "Yükselişte 📈" : "İstikrarlı ⚖️";
            sonuc.FormBadgeClass = perf[0].Reyting >= 7.5 ? "bg-success" : "bg-info text-dark";
        }

        // Mevkiye göre katkı yorumu
        string mevki = oyuncu.Mevki ?? "";
        if (mevki.Contains("KL"))
        {
            sonuc.MevkiKatkiYorumu = $"{oyuncu.Ad} {oyuncu.Soyad}, kalede {perf.Count} maçta yakaladığı {ortReyting:0.00} reyting ortalamasıyla savunma hattına güven veriyor.";
        }
        else if (mevki.Contains("STP") || mevki.Contains("SĞB") || mevki.Contains("SLB"))
        {
            sonuc.MevkiKatkiYorumu = $"Savunma görevlerinin yanı sıra {toplamGol} gol ve {toplamAsist} asistlik hücum desteği üreten {oyuncu.Ad} {oyuncu.Soyad}, {mevki} rolünde takım dengesini koruyor.";
        }
        else if (mevki.Contains("MDO") || mevki.Contains("MO") || mevki.Contains("MOO"))
        {
            sonuc.MevkiKatkiYorumu = $"Orta sahada oyun kurucu profili sergileyen {oyuncu.Ad} {oyuncu.Soyad}, {toplamAsist} asist ve {toplamGol} golle takımın merkez bağlantı noktası konumunda.";
        }
        else
        {
            sonuc.MevkiKatkiYorumu = $"Hücum hattında ({mevki}) {perf.Count} maçta {toplamGol} gol ve {toplamAsist} asist (toplam {toplamGol + toplamAsist} skor katkısı) üreterek rakip savunmalar için ciddi tehdit oluşturuyor.";
        }

        // Kart disiplini uyarısı
        if (oyuncu.Durum == 0)
        {
            sonuc.DisiplinRiskiVar = true;
            sonuc.DisiplinUyarisi = "Oyuncu şu anda Cezalı / Sakat statüsünde. Kart geçmişi ve kondisyon durumu yakından takip edilmeli.";
        }
        else if (toplamSari == 2)
        {
            sonuc.DisiplinRiskiVar = true;
            sonuc.DisiplinUyarisi = "Dikkat! Oyuncu 2 sarı kartla ceza sınırında (bir sonraki sarı kartta otomatik cezalı duruma düşecek).";
        }
        else if (toplamKirmizi > 0)
        {
            sonuc.DisiplinRiskiVar = true;
            sonuc.DisiplinUyarisi = $"Oyuncu turnuvada {toplamKirmizi} kırmızı kart gördü; ikili mücadelelerde daha kontrollü olmalı.";
        }
        else
        {
            sonuc.DisiplinRiskiVar = false;
            sonuc.DisiplinUyarisi = $"Temiz disiplin sicili ({toplamSari} sarı, {toplamKirmizi} kırmızı kart) ile takım arkadaşlarına örnek oluyor.";
        }

        // Güçlü Yönler
        if (ortReyting >= 8.0) sonuc.GucluYonler.Add($"Turnuva elit seviyesinde yüksek reyting ortalaması ({ortReyting:0.00})");
        else if (ortReyting >= 7.0) sonuc.GucluYonler.Add($"Güvenilir ve istikrarlı maç performansı ({ortReyting:0.00} ort.)");
        if (toplamGol >= 2) sonuc.GucluYonler.Add($"Yüksek bitiricilik ve skor üretkenliği ({toplamGol} gol)");
        if (toplamAsist >= 2) sonuc.GucluYonler.Add($"Etkili pas vizyonu ve takım arkadaşlarını besleme ({toplamAsist} asist)");
        if (toplamSari == 0 && toplamKirmizi == 0) sonuc.GucluYonler.Add("Kart görmeden sergilenen yüksek saha içi disiplin");
        if (oyuncu.Yas <= 23) sonuc.GucluYonler.Add($"Genç yaş ({oyuncu.Yas}) ve yüksek gelişim potansiyeli");
        if (!sonuc.GucluYonler.Any()) sonuc.GucluYonler.Add($"{mevki} rolünde taktiksel sadakat ve mücadele gücü");

        // Gelişim / Risk Alanları
        if (oyuncu.Durum == 0) sonuc.GelisimRiskAlanlari.Add("Cezalı / Sakat durumundan hızlı dönüş ve maç ritmi kazanma ihtiyacı");
        if (toplamSari >= 2 || toplamKirmizi > 0) sonuc.GelisimRiskAlanlari.Add("Sert faullerde kart riskini azaltma ve hakem diyalog yönetimi");
        if (ortReyting > 0 && ortReyting < 7.0) sonuc.GelisimRiskAlanlari.Add("Maç içi devamlılığı ve reyting ortalamasını 7.0+ bandına çekme");
        if (perf.Count == 0) sonuc.GelisimRiskAlanlari.Add("Henüz kayıtlı maç performansı bulunmuyor; daha fazla süre almalı");
        if (sonuc.FormEtiketi.Contains("Düşüşte")) sonuc.GelisimRiskAlanlari.Add("Son maçtaki form düşüşünü tersine çevirmek için bireysel antrenman desteği");
        if (!sonuc.GelisimRiskAlanlari.Any()) sonuc.GelisimRiskAlanlari.Add("Yüksek form seviyesini kritik eleme maçlarında da sürdürme");

        return sonuc;
    }

    // 3b. AI ANALİST KARARI (Oyuncu/Karsilastir)
    public async Task<AiKarsilastirmaSonuc?> KarsilastirmaAnaliziOlusturAsync(int oyuncu1Id, int oyuncu2Id)
    {
        var o1 = await _context.Oyuncular.Include(o => o.Takim).Include(o => o.MacPerformanslar.Where(p => p.Durum == 1)).ThenInclude(p => p.Mac)
            .FirstOrDefaultAsync(o => o.OyuncuId == oyuncu1Id && o.Durum >= 0);
        var o2 = await _context.Oyuncular.Include(o => o.Takim).Include(o => o.MacPerformanslar.Where(p => p.Durum == 1)).ThenInclude(p => p.Mac)
            .FirstOrDefaultAsync(o => o.OyuncuId == oyuncu2Id && o.Durum >= 0);

        if (o1 == null || o2 == null) return null;

        var p1 = o1.MacPerformanslar.Where(p => p.Durum == 1 && p.Mac != null && p.Mac.Durum == 1).ToList();
        var p2 = o2.MacPerformanslar.Where(p => p.Durum == 1 && p.Mac != null && p.Mac.Durum == 1).ToList();

        double r1 = p1.Any() ? p1.Average(x => x.Reyting) : 0;
        double r2 = p2.Any() ? p2.Average(x => x.Reyting) : 0;
        int g1 = p1.Any() ? p1.Sum(x => x.Gol) : o1.GolSayisi;
        int g2 = p2.Any() ? p2.Sum(x => x.Gol) : o2.GolSayisi;
        int a1 = p1.Any() ? p1.Sum(x => x.Asist) : o1.AsistSayisi;
        int a2 = p2.Any() ? p2.Sum(x => x.Asist) : o2.AsistSayisi;
        int k1 = p1.Sum(x => x.SariKart) + (p1.Sum(x => x.KirmiziKart) * 3);
        int k2 = p2.Sum(x => x.SariKart) + (p2.Sum(x => x.KirmiziKart) * 3);

        double skor1 = (r1 * 10.0) + (g1 * 4.5) + (a1 * 3.5) + (p1.Count * 1.5) - (k1 * 2.0);
        double skor2 = (r2 * 10.0) + (g2 * 4.5) + (a2 * 3.5) + (p2.Count * 1.5) - (k2 * 2.0);

        string ad1 = $"{o1.Ad} {o1.Soyad}";
        string ad2 = $"{o2.Ad} {o2.Soyad}";
        string kazanan = Math.Abs(skor1 - skor2) < 1.5 ? "Dengeli Eşleşme" : (skor1 > skor2 ? ad1 : ad2);

        var sb = new StringBuilder();
        if (kazanan == "Dengeli Eşleşme")
        {
            sb.Append($"{ad1} ile {ad2} istatistiksel olarak birbirine çok yakın bir profil çiziyor. ");
        }
        else
        {
            sb.Append($"Genel performans endeksine göre {kazanan}, rakibine kıyasla daha baskın bir turnuva grafiği sergileyerek öne çıkıyor. ");
        }

        if (Math.Abs(r1 - r2) >= 0.1)
        {
            string rLider = r1 > r2 ? ad1 : ad2;
            sb.Append($"Maç içi istikrar ve reyting ortalamasında {rLider} ({Math.Max(r1, r2):0.00} vs {Math.Min(r1, r2):0.00}) belirgin bir üstünlük kurmuş durumda. ");
        }

        int katki1 = g1 + a1;
        int katki2 = g2 + a2;
        if (katki1 != katki2)
        {
            string kLider = katki1 > katki2 ? ad1 : ad2;
            sb.Append($"Skor katkısı (gol + asist) verimliliğinde {kLider} toplam {Math.Max(katki1, katki2)} katkıyla hücum etkisini kanıtlıyor. ");
        }

        if (k1 != k2)
        {
            string dLider = k1 < k2 ? ad1 : ad2;
            sb.Append($"Disiplin tarafında ise daha az kart gören {dLider}, kritik maçlarda ceza riskini düşük tutmasıyla teknik ekibe avantaj sağlıyor.");
        }
        else
        {
            sb.Append("Her iki oyuncu da saha içi kart disiplini açısından benzer ve dengeli bir görüntü sergiliyor.");
        }

        return new AiKarsilastirmaSonuc
        {
            OneCikanOyuncu = kazanan,
            KararMetni = sb.ToString().Trim(),
            MotorKaynagi = "Yerel İstatistiksel AI Motoru"
        };
    }

    // 4. TURNUVANIN AI İDEAL KADROSU (2D YEŞİL SAHA)
    public async Task<IdealKadroSonuc> IdealKadroOlusturAsync()
    {
        var oyuncular = await _context.Oyuncular
            .Include(o => o.Takim)
                .ThenInclude(t => t!.Turnuva)
            .Include(o => o.MacPerformanslar.Where(p => p.Durum == 1))
                .ThenInclude(p => p.Mac)
            .Where(o => o.Durum >= 0 && o.Takim != null && o.Takim.Durum == 1)
            .ToListAsync();

        var adaylar = oyuncular.Select(o =>
        {
            var aktif = o.MacPerformanslar.Where(p => p.Durum == 1 && p.Mac != null && p.Mac.Durum == 1).ToList();
            double ort = aktif.Any() ? Math.Round(aktif.Average(p => p.Reyting), 2) : 6.0;
            return new
            {
                Oyuncu = o,
                OrtReyting = ort,
                MacSayisi = aktif.Count,
                Gol = aktif.Any() ? aktif.Sum(p => p.Gol) : o.GolSayisi,
                Asist = aktif.Any() ? aktif.Sum(p => p.Asist) : o.AsistSayisi
            };
        })
        .OrderByDescending(x => x.MacSayisi > 0)
        .ThenByDescending(x => x.OrtReyting)
        .ThenByDescending(x => x.Gol + x.Asist)
        .ToList();

        // 10 detaylı mevki slotu ve 2D yeşil saha koordinatları
        var slotlar = new (string Mevki, double Left, double Top)[]
        {
            ("Kaleci (KL)", 50, 90),
            ("Sol Bek (SLB)", 16, 73),
            ("Stoper (STP)", 50, 76),
            ("Sağ Bek (SĞB)", 84, 73),
            ("Ön Libero (MDO)", 50, 60),
            ("Merkez Orta Saha (MO)", 34, 46),
            ("Ofansif Orta Saha (MOO)", 66, 42),
            ("Sol Kanat (SLK)", 18, 25),
            ("Sağ Kanat (SĞK)", 82, 25),
            ("Santrafor (SNT)", 50, 14)
        };

        var secilenler = new List<IdealKadroOyuncuItem>();
        var kullanilanIds = new HashSet<int>();

        foreach (var slot in slotlar)
        {
            var enIyi = adaylar.FirstOrDefault(a => a.Oyuncu.Mevki == slot.Mevki && !kullanilanIds.Contains(a.Oyuncu.OyuncuId));
            if (enIyi != null)
            {
                kullanilanIds.Add(enIyi.Oyuncu.OyuncuId);
                secilenler.Add(new IdealKadroOyuncuItem
                {
                    OyuncuId = enIyi.Oyuncu.OyuncuId,
                    AdSoyad = $"{enIyi.Oyuncu.Ad} {enIyi.Oyuncu.Soyad}",
                    Soyad = enIyi.Oyuncu.Soyad,
                    FormaNo = enIyi.Oyuncu.FormaNo,
                    Mevki = enIyi.Oyuncu.Mevki,
                    TakimAdi = enIyi.Oyuncu.Takim?.TakimAdi ?? "",
                    OrtalamaReyting = enIyi.OrtReyting,
                    Gol = enIyi.Gol,
                    Asist = enIyi.Asist,
                    PitchLeft = slot.Left,
                    PitchTop = slot.Top
                });
            }
        }

        string turnuvaAdi = oyuncular.FirstOrDefault()?.Takim?.Turnuva?.TurnuvaAdi ?? "Turnuva Geneli";

        return new IdealKadroSonuc
        {
            Oyuncular = secilenler,
            KadroOrtalamaReyting = secilenler.Any() ? Math.Round(secilenler.Average(x => x.OrtalamaReyting), 2) : 0.0,
            TurnuvaAdi = turnuvaAdi
        };
    }

    // 5. ANA SAYFA AI TURNUVA ANALİZİ ÖZET PANELİ
    public async Task<AiTurnuvaAnalizSonuc> TurnuvaAnaliziOlusturAsync()
    {
        var sonuc = new AiTurnuvaAnalizSonuc();

        var takimlar = await _context.Takimlar.Where(t => t.Durum == 1).ToListAsync();
        var oynananMaclar = await _context.Maclar
            .Where(m => m.Durum == 1 && m.OynandiMi == 1)
            .OrderByDescending(m => m.MacTarihi)
            .ToListAsync();

        // 1) En Formda Takım & Gol Ortalaması
        string? enFormdaTakim = null;
        double enYuksekPuan = -1;
        double enFormdaGolOrt = 0;
        int enFormdaMacSayisi = 0;

        foreach (var t in takimlar)
        {
            var tMaclar = oynananMaclar
                .Where(m => m.EvSahibiTakimId == t.TakimId || m.DeplasmanTakimId == t.TakimId)
                .Take(5)
                .ToList();
            if (!tMaclar.Any()) continue;

            int puan = 0;
            int gol = 0;
            foreach (var m in tMaclar)
            {
                int biz = m.EvSahibiTakimId == t.TakimId ? (m.EvSahibiSkor ?? 0) : (m.DeplasmanSkor ?? 0);
                int rakip = m.EvSahibiTakimId == t.TakimId ? (m.DeplasmanSkor ?? 0) : (m.EvSahibiSkor ?? 0);
                gol += biz;
                if (biz > rakip) puan += 3;
                else if (biz == rakip) puan += 1;
            }
            double golOrt = gol / (double)tMaclar.Count;
            if (puan > enYuksekPuan || (puan == enYuksekPuan && golOrt > enFormdaGolOrt))
            {
                enYuksekPuan = puan;
                enFormdaTakim = t.TakimAdi;
                enFormdaGolOrt = golOrt;
                enFormdaMacSayisi = tMaclar.Count;
            }
        }

        sonuc.EnFormdaTakimOzeti = enFormdaTakim != null
            ? $"{enFormdaTakim}, son {enFormdaMacSayisi} maçta topladığı {enYuksekPuan} puan ve maç başı {enFormdaGolOrt:0.0} gol ortalamasıyla turnuvanın en formda ekibi."
            : "Henüz oynanan maç bulunmadığı için form lideri oluşmadı.";

        // 2) Turnuvanın Öne Çıkan Yıldızı
        var oyuncular = await _context.Oyuncular
            .Include(o => o.Takim)
            .Include(o => o.MacPerformanslar.Where(p => p.Durum == 1))
                .ThenInclude(p => p.Mac)
            .Where(o => o.Durum >= 0 && o.Takim != null && o.Takim.Durum == 1)
            .ToListAsync();

        var yildiz = oyuncular
            .Select(o =>
            {
                var aktif = o.MacPerformanslar.Where(p => p.Durum == 1 && p.Mac != null && p.Mac.Durum == 1).ToList();
                double ort = aktif.Any() ? aktif.Average(p => p.Reyting) : 0;
                int gol = aktif.Any() ? aktif.Sum(p => p.Gol) : o.GolSayisi;
                int asist = aktif.Any() ? aktif.Sum(p => p.Asist) : o.AsistSayisi;
                return new { Oyuncu = o, Ort = ort, Gol = gol, Asist = asist, Skor = (ort * 10) + (gol * 2) + asist };
            })
            .OrderByDescending(x => x.Ort > 0)
            .ThenByDescending(x => x.Skor)
            .FirstOrDefault();

        if (yildiz != null)
        {
            sonuc.OneCikanYildizId = yildiz.Oyuncu.OyuncuId;
            sonuc.OneCikanYildizOzeti = $"{yildiz.Oyuncu.Ad} {yildiz.Oyuncu.Soyad} ({yildiz.Oyuncu.Takim?.TakimAdi}), {yildiz.Ort:0.00} reyting ortalaması, {yildiz.Gol} gol ve {yildiz.Asist} asistle turnuvanın öne çıkan yıldızı.";
        }
        else
        {
            sonuc.OneCikanYildizOzeti = "Henüz yıldız oyuncu verisi oluşmadı.";
        }

        // 3) Disiplin / Kart Durumu Özeti
        var cezalilar = oyuncular.Where(o => o.Durum == 0).ToList();
        var sinirdakiler = oyuncular
            .Where(o => o.Durum == 1 && o.MacPerformanslar.Where(p => p.Durum == 1 && p.Mac != null && p.Mac.Durum == 1).Sum(p => p.SariKart) == 2)
            .ToList();

        sonuc.CezaliSayisi = cezalilar.Count;
        if (cezalilar.Any())
        {
            var isimler = string.Join(", ", cezalilar.Take(3).Select(c => $"{c.Ad} {c.Soyad}"));
            var ek = cezalilar.Count > 3 ? $" ve +{cezalilar.Count - 3} oyuncu" : "";
            sonuc.DisiplinOzeti = $"Toplam {cezalilar.Count} oyuncu cezalı/sakat statüsünde ({isimler}{ek})." +
                (sinirdakiler.Any() ? $" Ayrıca {sinirdakiler.Count} oyuncu 2 sarı kartla ceza sınırında." : "");
        }
        else if (sinirdakiler.Any())
        {
            var isimler = string.Join(", ", sinirdakiler.Take(3).Select(s => $"{s.Ad} {s.Soyad}"));
            sonuc.DisiplinOzeti = $"Cezalı oyuncu bulunmuyor; ancak {isimler} 2 sarı kartla ceza sınırında.";
        }
        else
        {
            sonuc.DisiplinOzeti = "Turnuvada cezalı veya kart sınırında oyuncu bulunmuyor; disiplin seviyesi yüksek.";
        }

        return sonuc;
    }

    private async Task<(double FormPuani, double GolOrt, double OrtReyting, int EksikSayisi, string? OnemliEksikAdi)> HesaplaTakimGucAsync(int takimId)
    {
        var maclar = await _context.Maclar
            .Where(m => m.Durum == 1 && m.OynandiMi == 1 && (m.EvSahibiTakimId == takimId || m.DeplasmanTakimId == takimId))
            .OrderByDescending(m => m.MacTarihi)
            .Take(5)
            .ToListAsync();

        double formPuani = 0;
        int atilanGol = 0;
        foreach (var m in maclar)
        {
            int biz = m.EvSahibiTakimId == takimId ? (m.EvSahibiSkor ?? 0) : (m.DeplasmanSkor ?? 0);
            int rakip = m.EvSahibiTakimId == takimId ? (m.DeplasmanSkor ?? 0) : (m.EvSahibiSkor ?? 0);
            atilanGol += biz;
            if (biz > rakip) formPuani += 3;
            else if (biz == rakip) formPuani += 1;
        }
        double golOrt = maclar.Any() ? atilanGol / (double)maclar.Count : 1.0;

        var oyuncular = await _context.Oyuncular
            .Include(o => o.MacPerformanslar.Where(p => p.Durum == 1))
            .Where(o => o.TakimId == takimId && o.Durum >= 0)
            .ToListAsync();

        var aktifOyuncular = oyuncular.Where(o => o.Durum == 1).ToList();
        var eksikOyuncular = oyuncular.Where(o => o.Durum == 0).ToList();

        var aktifReytingler = aktifOyuncular
            .SelectMany(o => o.MacPerformanslar.Where(p => p.Durum == 1))
            .Select(p => p.Reyting)
            .ToList();
        double ortReyting = aktifReytingler.Any() ? aktifReytingler.Average() : 6.8;

        var onemliEksik = eksikOyuncular
            .OrderByDescending(o => o.GolSayisi)
            .ThenByDescending(o => o.MacPerformanslar.Any() ? o.MacPerformanslar.Average(p => p.Reyting) : 0)
            .FirstOrDefault();

        string? eksikAdi = onemliEksik != null ? $"{onemliEksik.Ad} {onemliEksik.Soyad}" : null;

        return (formPuani, golOrt, ortReyting, eksikOyuncular.Count, eksikAdi);
    }

    // Opsiyonel Hibrit Gemini API çağrısı (Key boşsa anında null döner, dışa istek atmaz)
    private async Task<string?> TryGeminiPromptAsync(string prompt)
    {
        var apiKey = _config["AiSettings:GeminiApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            return null;

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(8);
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";
            var payload = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }
        catch
        {
            // Hata durumunda sessizce yerel istatistiksel AI motoruna düş
            return null;
        }
    }
}
