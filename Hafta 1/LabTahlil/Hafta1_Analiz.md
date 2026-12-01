# Laboratuvar Tahlil Sonuç Sistemi – Hafta 1 Analiz Dokümanı
Öğrenci: Mustafa Yusuf DENİZLİ · 363425026

## 1. Roller

| Rol | Sorumluluk |
|---|---|
| Doktor | Hasta için tahlil ister, onaylanmış sonuçları görüntüler |
| Laborant | Tahlil sonucunu girer, sonucu onaylar, referans aralıklarını yönetir |
| Hasta | Kayıtlı kişidir; kendi tahlil geçmişi rapor olarak sunulur |

## 2. Akış
Tahlil iste → Sonuç gir → Değerlendir → Onayla → Rapor

1. Doktor/Laborant hasta kaydını açar veya mevcut hastayı seçer.
2. Tahlil türü seçilerek tahlil isteği oluşturulur (Durum: *Beklemede*).
3. Laborant sonucu girer. Sistem, hastanın cinsiyetine uygun referans aralığıyla karşılaştırıp **Düşük / Normal / Yüksek** değerlendirmesini üretir (Durum: *Sonuçlandı*).
4. Laborant sonucu onaylar (Durum: *Onaylandı*); onay logu yazılır.
5. Hasta bazlı rapor, anormal sonuç listesi ve geçmiş karşılaştırması alınır.

## 3. Sınıf Diyagramı

```mermaid
classDiagram
    class Tahlil {
        +int TahlilId
        +int HastaId
        +int TurId
        +string Ad
        +string Birim
        +DateTime IstekTarihi
        +string Durum
        +SonucDegerlendir(deger, referans) string
        +Ozet() string
    }
    class KanTahlili
    class IdrarTahlili
    class HormonTahlili
    class Hasta {
        +int HastaId
        +string AdSoyad
        +string TcKimlikNo
        +DateTime DogumTarihi
        +char Cinsiyet
    }
    class Sonuc {
        +int SonucId
        +decimal Deger
        +string Degerlendirme
        +bool Onayli
    }
    class ReferansAraligi {
        +decimal AltSinir
        +decimal UstSinir
        +char Cinsiyet
    }
    class Olcum {
        +decimal Deger
        +string Birim
        +operator +
        +operator -
        +operator ==
        +operator !=
        +operator lt
        +operator gt
    }
    class VeriTabani
    Tahlil <|-- KanTahlili
    Tahlil <|-- IdrarTahlili
    Tahlil <|-- HormonTahlili
    Hasta "1" --> "*" Tahlil : istenir
    Tahlil "1" --> "0..1" Sonuc : sonuçlanır
    Tahlil "*" --> "1" ReferansAraligi : karşılaştırılır
    Sonuc ..> Olcum : kullanır
    VeriTabani ..> Hasta
    VeriTabani ..> Tahlil
```

## 4. ER Diyagramı

```mermaid
erDiagram
    Hastalar ||--o{ Tahliller : "istenir"
    TahlilTurleri ||--o{ Tahliller : "turu"
    TahlilTurleri ||--o{ ReferansAraliklari : "tanimlar"
    Tahliller ||--o| Sonuclar : "sonuclanir"
    Hastalar {
        int HastaId PK
        nvarchar AdSoyad
        char TcKimlikNo UK
        date DogumTarihi
        char Cinsiyet
    }
    TahlilTurleri {
        int TurId PK
        nvarchar Ad
        nvarchar Kategori
        nvarchar Birim
    }
    Tahliller {
        int TahlilId PK
        int HastaId FK
        int TurId FK
        date IstekTarihi
        nvarchar IsteyenDoktor
        nvarchar Durum
    }
    Sonuclar {
        int SonucId PK
        int TahlilId FK
        decimal Deger
        datetime GirisTarihi
        nvarchar Degerlendirme
        bit Onayli
    }
    ReferansAraliklari {
        int ReferansId PK
        int TurId FK
        char Cinsiyet
        decimal AltSinir
        decimal UstSinir
    }
```

Yabancı anahtarlar (4 adet): Tahliller→Hastalar, Tahliller→TahlilTurleri, ReferansAraliklari→TahlilTurleri, Sonuclar→Tahliller.

## 5. Tasarım Notları
- Referans aralığı cinsiyete göre değişebilir (Hemoglobin, Kreatinin); `T` değeri "hepsi için" anlamındadır.
- Her tahlil isteğinin tek sonucu vardır (`Sonuclar.TahlilId` UNIQUE). Aynı hastanın aynı türdeki iki farklı tarihli tahlili Hafta 4'teki `-` operatörüyle karşılaştırılacaktır.
- Örnek veriler kurgusaldır.
