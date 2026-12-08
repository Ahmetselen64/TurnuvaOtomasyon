using Microsoft.EntityFrameworkCore;

namespace TurnuvaOtomasyon.Models;

public class TurnuvaContext : DbContext
{
    public TurnuvaContext(DbContextOptions<TurnuvaContext> options) : base(options)
    {
    }

    public DbSet<Turnuva> Turnuvalar { get; set; }
    public DbSet<Takim> Takimlar { get; set; }
    public DbSet<Oyuncu> Oyuncular { get; set; }
    public DbSet<Mac> Maclar { get; set; }
    public DbSet<MacPerformans> MacPerformanslar { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Mac tablosundaki çift takım ilişkisinde DeleteBehavior.Restrict
        modelBuilder.Entity<Mac>()
            .HasOne(m => m.EvSahibiTakim)
            .WithMany()
            .HasForeignKey(m => m.EvSahibiTakimId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Mac>()
            .HasOne(m => m.DeplasmanTakim)
            .WithMany()
            .HasForeignKey(m => m.DeplasmanTakimId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Mac>()
            .HasOne(m => m.Turnuva)
            .WithMany(t => t.Maclar)
            .HasForeignKey(m => m.TurnuvaId)
            .OnDelete(DeleteBehavior.Restrict);

        // MacPerformans ilişkilerinde DeleteBehavior.Restrict
        modelBuilder.Entity<MacPerformans>()
            .HasOne(mp => mp.Mac)
            .WithMany(m => m.Performanslar)
            .HasForeignKey(mp => mp.MacId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MacPerformans>()
            .HasOne(mp => mp.Oyuncu)
            .WithMany(o => o.MacPerformanslar)
            .HasForeignKey(mp => mp.OyuncuId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed Data: 1 Turnuva
        modelBuilder.Entity<Turnuva>().HasData(
            new Turnuva
            {
                TurnuvaId = 1,
                TurnuvaAdi = "İstanbul Amatör Süper Kupa",
                Sezon = "2026-2027",
                BaslangicTarihi = new DateTime(2026, 9, 15),
                Durum = 1
            }
        );

        // Seed Data: 4 Takım
        modelBuilder.Entity<Takim>().HasData(
            new Takim { TakimId = 1, TakimAdi = "Kadıköy Gücü SK", FormaRengi = "Sarı - Lacivert", LogoYolu = null, TurnuvaId = 1, Durum = 1 },
            new Takim { TakimId = 2, TakimAdi = "Beşiktaş Kartalları", FormaRengi = "Siyah - Beyaz", LogoYolu = null, TurnuvaId = 1, Durum = 1 },
            new Takim { TakimId = 3, TakimAdi = "Üsküdar Yıldızları", FormaRengi = "Kırmızı - Beyaz", LogoYolu = null, TurnuvaId = 1, Durum = 1 },
            new Takim { TakimId = 4, TakimAdi = "Bakırköy Fırtınası", FormaRengi = "Yeşil - Siyah", LogoYolu = null, TurnuvaId = 1, Durum = 1 }
        );

        // Seed Data: Her takıma 3'er oyuncu (12 Oyuncu, 10 detaylı mevkiden dengeli dağılım)
        modelBuilder.Entity<Oyuncu>().HasData(
            // Takım 1: Kadıköy Gücü SK
            new Oyuncu { OyuncuId = 1, Ad = "Ahmet", Soyad = "Yılmaz", FormaNo = 9, Mevki = "Santrafor (SNT)", Yas = 24, GolSayisi = 3, AsistSayisi = 2, TakimId = 1, Durum = 1 },
            new Oyuncu { OyuncuId = 2, Ad = "Mert", Soyad = "Kaya", FormaNo = 10, Mevki = "Ofansif Orta Saha (MOO)", Yas = 26, GolSayisi = 2, AsistSayisi = 3, TakimId = 1, Durum = 1 },
            new Oyuncu { OyuncuId = 3, Ad = "Emre", Soyad = "Demir", FormaNo = 1, Mevki = "Kaleci (KL)", Yas = 28, GolSayisi = 0, AsistSayisi = 0, TakimId = 1, Durum = 1 },

            // Takım 2: Beşiktaş Kartalları
            new Oyuncu { OyuncuId = 4, Ad = "Burak", Soyad = "Şahin", FormaNo = 11, Mevki = "Sağ Kanat (SĞK)", Yas = 23, GolSayisi = 5, AsistSayisi = 1, TakimId = 2, Durum = 1 },
            new Oyuncu { OyuncuId = 5, Ad = "Can", Soyad = "Öztürk", FormaNo = 8, Mevki = "Merkez Orta Saha (MO)", Yas = 25, GolSayisi = 1, AsistSayisi = 4, TakimId = 2, Durum = 1 },
            new Oyuncu { OyuncuId = 6, Ad = "Hakan", Soyad = "Çelik", FormaNo = 4, Mevki = "Stoper (STP)", Yas = 29, GolSayisi = 0, AsistSayisi = 0, TakimId = 2, Durum = 0 },

            // Takım 3: Üsküdar Yıldızları
            new Oyuncu { OyuncuId = 7, Ad = "Kerem", Soyad = "Arslan", FormaNo = 7, Mevki = "Sol Kanat (SLK)", Yas = 22, GolSayisi = 1, AsistSayisi = 0, TakimId = 3, Durum = 1 },
            new Oyuncu { OyuncuId = 8, Ad = "Yusuf", Soyad = "Aydın", FormaNo = 6, Mevki = "Ön Libero (MDO)", Yas = 27, GolSayisi = 0, AsistSayisi = 1, TakimId = 3, Durum = 1 },
            new Oyuncu { OyuncuId = 9, Ad = "Serkan", Soyad = "Koç", FormaNo = 2, Mevki = "Sağ Bek (SĞB)", Yas = 30, GolSayisi = 0, AsistSayisi = 0, TakimId = 3, Durum = 1 },

            // Takım 4: Bakırköy Fırtınası
            new Oyuncu { OyuncuId = 10, Ad = "Oğuz", Soyad = "Kurt", FormaNo = 9, Mevki = "Santrafor (SNT)", Yas = 25, GolSayisi = 2, AsistSayisi = 0, TakimId = 4, Durum = 1 },
            new Oyuncu { OyuncuId = 11, Ad = "Furkan", Soyad = "Özdemir", FormaNo = 3, Mevki = "Sol Bek (SLB)", Yas = 21, GolSayisi = 0, AsistSayisi = 2, TakimId = 4, Durum = 1 },
            new Oyuncu { OyuncuId = 12, Ad = "Volkan", Soyad = "Aksoy", FormaNo = 1, Mevki = "Kaleci (KL)", Yas = 27, GolSayisi = 0, AsistSayisi = 0, TakimId = 4, Durum = 1 }
        );

        // Seed Data: Örnek Maçlar (4 Oynanmış, 2 Oynanacak)
        modelBuilder.Entity<Mac>().HasData(
            new Mac { MacId = 1, TurnuvaId = 1, EvSahibiTakimId = 1, DeplasmanTakimId = 2, EvSahibiSkor = 3, DeplasmanSkor = 2, MacTarihi = new DateTime(2026, 9, 20, 18, 0, 0), OynandiMi = 1, Durum = 1 },
            new Mac { MacId = 2, TurnuvaId = 1, EvSahibiTakimId = 3, DeplasmanTakimId = 4, EvSahibiSkor = 1, DeplasmanSkor = 1, MacTarihi = new DateTime(2026, 9, 21, 19, 0, 0), OynandiMi = 1, Durum = 1 },
            new Mac { MacId = 3, TurnuvaId = 1, EvSahibiTakimId = 1, DeplasmanTakimId = 3, EvSahibiSkor = 2, DeplasmanSkor = 0, MacTarihi = new DateTime(2026, 9, 27, 17, 30, 0), OynandiMi = 1, Durum = 1 },
            new Mac { MacId = 4, TurnuvaId = 1, EvSahibiTakimId = 2, DeplasmanTakimId = 4, EvSahibiSkor = 4, DeplasmanSkor = 1, MacTarihi = new DateTime(2026, 9, 28, 20, 0, 0), OynandiMi = 1, Durum = 1 },
            new Mac { MacId = 5, TurnuvaId = 1, EvSahibiTakimId = 4, DeplasmanTakimId = 1, EvSahibiSkor = null, DeplasmanSkor = null, MacTarihi = new DateTime(2026, 10, 4, 18, 0, 0), OynandiMi = 0, Durum = 1 },
            new Mac { MacId = 6, TurnuvaId = 1, EvSahibiTakimId = 2, DeplasmanTakimId = 3, EvSahibiSkor = null, DeplasmanSkor = null, MacTarihi = new DateTime(2026, 10, 5, 19, 30, 0), OynandiMi = 0, Durum = 1 }
        );

        // Seed Data: Oynanmış 4 maç için gerçekçi MacPerformans kayıtları
        modelBuilder.Entity<MacPerformans>().HasData(
            // Maç 1: Kadıköy Gücü SK 3 - 2 Beşiktaş Kartalları
            new MacPerformans { MacPerformansId = 1, MacId = 1, OyuncuId = 1, Gol = 2, Asist = 1, Reyting = 9.1, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 2, MacId = 1, OyuncuId = 2, Gol = 1, Asist = 2, Reyting = 8.4, SariKart = 1, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 3, MacId = 1, OyuncuId = 3, Gol = 0, Asist = 0, Reyting = 7.2, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 4, MacId = 1, OyuncuId = 4, Gol = 2, Asist = 0, Reyting = 8.5, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 5, MacId = 1, OyuncuId = 5, Gol = 0, Asist = 2, Reyting = 7.8, SariKart = 1, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 6, MacId = 1, OyuncuId = 6, Gol = 0, Asist = 0, Reyting = 6.1, SariKart = 2, KirmiziKart = 1, Durum = 1 },

            // Maç 2: Üsküdar Yıldızları 1 - 1 Bakırköy Fırtınası
            new MacPerformans { MacPerformansId = 7, MacId = 2, OyuncuId = 7, Gol = 1, Asist = 0, Reyting = 8.0, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 8, MacId = 2, OyuncuId = 8, Gol = 0, Asist = 1, Reyting = 7.5, SariKart = 1, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 9, MacId = 2, OyuncuId = 9, Gol = 0, Asist = 0, Reyting = 7.3, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 10, MacId = 2, OyuncuId = 10, Gol = 1, Asist = 0, Reyting = 7.9, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 11, MacId = 2, OyuncuId = 11, Gol = 0, Asist = 1, Reyting = 7.4, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 12, MacId = 2, OyuncuId = 12, Gol = 0, Asist = 0, Reyting = 7.6, SariKart = 0, KirmiziKart = 0, Durum = 1 },

            // Maç 3: Kadıköy Gücü SK 2 - 0 Üsküdar Yıldızları
            new MacPerformans { MacPerformansId = 13, MacId = 3, OyuncuId = 1, Gol = 1, Asist = 1, Reyting = 8.7, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 14, MacId = 3, OyuncuId = 2, Gol = 1, Asist = 1, Reyting = 8.2, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 15, MacId = 3, OyuncuId = 3, Gol = 0, Asist = 0, Reyting = 8.0, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 16, MacId = 3, OyuncuId = 7, Gol = 0, Asist = 0, Reyting = 6.6, SariKart = 1, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 17, MacId = 3, OyuncuId = 8, Gol = 0, Asist = 0, Reyting = 6.8, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 18, MacId = 3, OyuncuId = 9, Gol = 0, Asist = 0, Reyting = 6.5, SariKart = 1, KirmiziKart = 0, Durum = 1 },

            // Maç 4: Beşiktaş Kartalları 4 - 1 Bakırköy Fırtınası
            new MacPerformans { MacPerformansId = 19, MacId = 4, OyuncuId = 4, Gol = 3, Asist = 1, Reyting = 9.5, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 20, MacId = 4, OyuncuId = 5, Gol = 1, Asist = 2, Reyting = 8.8, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 21, MacId = 4, OyuncuId = 10, Gol = 1, Asist = 0, Reyting = 7.1, SariKart = 1, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 22, MacId = 4, OyuncuId = 11, Gol = 0, Asist = 1, Reyting = 6.9, SariKart = 0, KirmiziKart = 0, Durum = 1 },
            new MacPerformans { MacPerformansId = 23, MacId = 4, OyuncuId = 12, Gol = 0, Asist = 0, Reyting = 6.2, SariKart = 0, KirmiziKart = 0, Durum = 1 }
        );

        // Seed Data: 2 Kullanıcı (admin / 1234 Admin, uye / 1234 User)
        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, UserName = "admin", Password = "1234", Role = "Admin", Durum = 1 },
            new User { UserId = 2, UserName = "uye", Password = "1234", Role = "User", Durum = 1 }
        );
    }
}
