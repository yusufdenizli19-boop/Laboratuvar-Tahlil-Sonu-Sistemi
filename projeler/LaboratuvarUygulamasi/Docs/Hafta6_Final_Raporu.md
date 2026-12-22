# Proje 19: Laboratuvar Tahlil Sonuç Sistemi — Final Raporu (Hafta 6)

- **Öğrenci:** MUSTAFA YUSUF DENİZLİ
- **Öğrenci No:** 363425026
- **Ders:** Nesne Yönelimli Programlama (C# WinForms + SQL Server)
- **Kapsam:** Hafta 1 – Hafta 6 (Tamamlanmış Sürüm)

---

## 1. Sistem Özeti ve Roller
Uygulama `FrmGiris` ekranı ile **Doktor / Laborant** ve **Hasta** girişini ayırır:
- **Doktor / Laborant (`doktor` / `1234`, `laborant` / `1234`):** Hasta yönetimi, 15+ tahlil tanımı ve referans aralığı yönetimi, çok şekilli sonuç girişi, filtreleme, ölçüm farkı (`-`) karşılaştırması, günlük rapor ve doktor onayı (`OnayLoglayici` ile loglama).
- **Hasta (11 haneli TC Kimlik No ile):** Yalnızca kendi tahlil sonuçlarını ve tarihler arası değişim raporunu görüntüleyebilir.

---

## 2. Sınıf Diyagramı (OOP Mimarisi)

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
        +operator ==(a, b) bool
        +operator !=(a, b) bool
    }
    class ReferansAraligi {
        +int ReferansID
        +int TahlilTurID
        +string Cinsiyet
        +Olcum AltSinir
        +Olcum UstSinir
    }
    class Tahlil {
        <<abstract>>
        +SonucDegerlendir()* string
        +RaporSatiriOlustur()* string
    }
    class KanTahlili
    class IdrarTahlili
    class HormonTahlili
    class OnayLoglayici {
        +LogYaz(tahlilId, doktorNotu) void
        +Dispose() void
    }
    Tahlil <|-- KanTahlili
    Tahlil <|-- IdrarTahlili
    Tahlil <|-- HormonTahlili
```

---

## 3. ER Diyagramı (SQL Server - 5 Tablo)

```mermaid
erDiagram
    Hastalar ||--o{ Tahliller : "sahip olur"
    Tahliller ||--o{ Sonuclar : "icerir"
    TahlilTurleri ||--o{ Sonuclar : "tanimlar"
    TahlilTurleri ||--o{ ReferansAraliklari : "referansina sahiptir"
```

---

## 4. 20 Maddelik Test Senaryosu

| # | Kategori | Test Senaryosu | Girdi / İşlem | Beklenen Sonuç |
|---|----------|----------------|---------------|----------------|
| 1 | Giriş | Doktor girişi | `doktor` / `1234` | `FrmAnaMenu` tüm modüller aktif açılır |
| 2 | Giriş | Hatalı şifre | `doktor` / `0000` | Uyarı mesajı gösterilir, giriş engellenir |
| 3 | Giriş | Hasta girişi | TC: `10000000001` | Hasta portalı açılır, sadece kendi sonuçları görünür |
| 4 | Hasta | Hızlı kayıt kurucusu | `new Hasta("Ali Veli", "12345678901")` | `Cinsiyet = "Genel"` olarak nesne oluşur |
| 5 | Hasta | Geçersiz TC doğrulaması | `new Hasta("Ali", "123")` | `ArgumentException` fırlatılır |
| 6 | Hasta | İleri doğum tarihi | `DogumTarihi = DateTime.Now.AddDays(1)` | `ArgumentException` fırlatılır |
| 7 | Referans | Alt sınır > Üst sınır | `Alt = 20`, `Ust = 10` | `ArgumentException` ("Alt sınır üst sınırdan büyük olamaz") |
| 8 | Doğrulama | Boş sonuç engeli | `txtDeger = ""` | `ArgumentException` ("Sonuç değeri boş bırakılamaz") |
| 9 | Doğrulama | Birim uyuşmazlığı | Hemoglobin için `mg/dL` girilmesi | `ArgumentException` (Beklenen `g/dL`) |
| 10 | Normal | Kan normal değer | Hemoglobin `14.5 g/dL` (Ref: 13.5–17.5) | `"Normal"` (Yeşil satır) |
| 11 | Sınır | Alt sınır değeri | Hemoglobin `13.5 g/dL` (Ref: 13.5–17.5) | `"Normal"` |
| 12 | Sınır | Üst sınır değeri | Açlık Glukoz `100 mg/dL` (Ref: 70–100) | `"Normal"` |
| 13 | Düşük | Kan düşük değer | Hemoglobin `11.0 g/dL` (Ref: 12.0–15.5) | `"Düşük"` (Sarı satır) |
| 14 | Kritik | Kan kritik yüksek | Açlık Glukoz `165 mg/dL` (Ref: 70–100, >1.5x) | `"Yüksek (Kritik)"` (Kırmızı satır) |
| 15 | İdrar | 0 tabanlı pozitiflik | İdrar Proteini `35 mg/dL` (Ref: 0–15) | `"Yüksek (Pozitif)"` |
| 16 | Hormon | Hormon yüksekliği | TSH `6.8 mIU/L` (Ref: 0.4–4.0) | `"Yüksek (Hormonal Artış)"` |
| 17 | Hormon | Hormon düşüklüğü | Vitamin D `12.5 ng/mL` (Ref: 20–80) | `"Düşük (Hormonal Eksiklik)"` |
| 18 | Operatör | İki tarih farkı (`-`) | `15.2 g/dL - 14.8 g/dL` | `+0,4 g/dL` fark hesaplanır |
| 19 | Operatör | Farklı birim çıkarma | `15 g/dL - 100 mg/dL` | `ArgumentException` ("Farklı birimler karşılaştırılamaz") |
| 20 | Kaynak | Doktor onayı & `IDisposable` | `TahlilOnayla(id, not)` | DB güncellenir ve `laboratuvar_onay_log.txt` dosyasına log yazılır |

---

## 5. Ekran Görüntüleri
Sunum öncesinde çalışan uygulamadan aşağıdaki ekranların görüntüleri eklenebilir:
1. `FrmGiris` (Doktor / Laborant & Hasta Giriş Ekranı)
2. `FrmAnaMenu` (Modern Sidebar + Kontrol Paneli)
3. `FrmHastaYonetimi` & `FrmReferansTanim`
4. `FrmSonucGiris` (`List<Tahlil>` Çok Şekilli Değerlendirme)
5. `FrmRaporVeKarsilastirma` (Renkli DataGridView, `-` Farkı, Günlük Rapor)
