# Proje 19: Laboratuvar Tahlil Sonuç Sistemi

- **Öğrenci:** MUSTAFA YUSUF DENİZLİ
- **Öğrenci No:** 363425026
- **Kapsam:** Nesne Yönelimli Programlama — Hafta 1'den Hafta 5'e kadar (C# WinForms + SQL Server)

---

## Hafta 1 – Roller ve Sistem Akışı

### Roller
1. **Hasta:** Kişisel/TC bilgileriyle sisteme kaydedilir, kendisi adına istenen tahlillerin onaylanmış sonuçlarını ve geçmiş değişim raporunu alır.
2. **Laborant:** Hastayı sisteme kaydeder, referans aralıklarını/tahlil tanımlarını yönetir, tahlil isteği açar ve cihazdan çıkan ölçüm değerlerini sisteme girer (`FrmHastaYonetimi`, `FrmReferansTanim`, `FrmSonucGiris`).
3. **Doktor:** Değerlendirilen tahlil sonuçlarını ve anormal/kritik değerleri inceler, geçmiş tarihli sonuçlarla karşılaştırma yapar, doktor notu ekleyerek tahlili onaylar (`FrmRaporVeKarsilastirma`). Onay sırasında `OnayLoglayici` (`IDisposable` + `~OnayLoglayici`) ile log dosyası güncellenir.

### Temel İş Akışı
`Tahlil İste` → `Sonuç Gir (Birim ve Boş Değer Doğrulaması)` → `Çok Şekilli Değerlendir (Kan / İdrar / Hormon)` → `Raporla, Karşılaştır (Olcum - Olcum) ve Onayla (Logla)`

---

## Sınıf Diyagramı (OOP Mimarisi)

```mermaid
classDiagram
    class Hasta {
        +int HastaID
        +string TCKimlikNo
        +string AdSoyad
        +DateTime? DogumTarihi
        +string Cinsiyet
        +Hasta(adSoyad, tcKimlikNo)
        +Hasta(adSoyad, tcKimlikNo, dogumTarihi, cinsiyet)
    }

    class Olcum {
        +double Deger
        +string Birim
        +Olcum(deger, birim)
        +Olcum(degerMetni, birim)
        +operator +(a, b) Olcum
        +operator -(yeni, eski) Olcum
        +operator <(a, b) bool
        +operator >(a, b) bool
        +operator <=(a, b) bool
        +operator >=(a, b) bool
        +operator ==(a, b) bool
        +operator !=(a, b) bool
    }

    class ReferansAraligi {
        +int ReferansID
        +int TahlilTurID
        +string Cinsiyet
        +Olcum AltSinir
        +Olcum UstSinir
        +ReferansAraligi(tahlilTurID, cinsiyet, altSinir, ustSinir)
        +ReferansAraligi(referansID, tahlilTurID, cinsiyet, altSinir, ustSinir)
        +AralikIcindeMi(olcum) bool
    }

    class Sonuc {
        +int SonucID
        +int TahlilID
        +int TahlilTurID
        +Olcum OlcumDegeri
        +string Durum
        +DateTime KayitTarihi
        +Sonuc(tahlilTurId, olcumDegeri)
        +Sonuc(sonucId, tahlilId, tahlilTurId, olcumDegeri, durum, kayitTarihi)
    }

    class Tahlil {
        <<abstract>>
        +int TahlilTurID
        +string TahlilAdi
        +Olcum SonucOlcum
        +ReferansAraligi Referans
        +DateTime OlcumTarihi
        +SonucDegerlendir()* string
        +RaporSatiriOlustur()* string
    }

    class KanTahlili {
        +string KanBileseni
        +KanTahlili(id, ad, olcum, refAralik, kanBileseni)
        +KanTahlili(id, ad, olcum, refAralik)
        +SonucDegerlendir() string
        +RaporSatiriOlustur() string
    }

    class IdrarTahlili {
        +string ParametreTipi
        +IdrarTahlili(id, ad, olcum, refAralik, parametreTipi)
        +IdrarTahlili(id, ad, olcum, refAralik)
        +SonucDegerlendir() string
        +RaporSatiriOlustur() string
    }

    class HormonTahlili {
        +string HormonAdi
        +string HormonBirimi
        +string HormonGrubu
        +HormonTahlili(id, ad, olcum, refAralik, hormonAdi, hormonBirimi, hormonGrubu)
        +HormonTahlili(id, ad, olcum, refAralik, hormonGrubu)
        +SonucDegerlendir() string
        +RaporSatiriOlustur() string
    }

    class VeriTabani {
        +Dispose() void
    }

    class OnayLoglayici {
        +LogYaz(tahlilId, doktorNotu) void
        +Dispose() void
    }

    Tahlil <|-- KanTahlili
    Tahlil <|-- IdrarTahlili
    Tahlil <|-- HormonTahlili
    Tahlil o-- Olcum
    Tahlil o-- ReferansAraligi
    ReferansAraligi o-- Olcum
    Sonuc o-- Olcum
```

---

## ER Diyagramı (SQL Server - 5 Tablo)

```mermaid
erDiagram
    Hastalar ||--o{ Tahliller : "sahip olur"
    Tahliller ||--o{ Sonuclar : "icerir"
    TahlilTurleri ||--o{ Sonuclar : "tanimlar"
    TahlilTurleri ||--o{ ReferansAraliklari : "referansina sahiptir"

    Hastalar {
        int HastaID PK
        char(11) TCKimlikNo UK
        nvarchar AdSoyad
        date DogumTarihi
        nvarchar Cinsiyet
    }

    TahlilTurleri {
        int TahlilTurID PK
        nvarchar TahlilAdi UK
        nvarchar Kategori
        nvarchar Birim
        nvarchar AltParametre
    }

    ReferansAraliklari {
        int ReferansID PK
        int TahlilTurID FK
        nvarchar Cinsiyet
        float AltSinir
        float UstSinir
    }

    Tahliller {
        int TahlilID PK
        int HastaID FK
        datetime TahlilTarihi
        bit OnayDurumu
        nvarchar DoktorNotu
    }

    Sonuclar {
        int SonucID PK
        int TahlilID FK
        int TahlilTurID FK
        float Deger
        nvarchar Durum
    }
```

