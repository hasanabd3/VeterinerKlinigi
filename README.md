# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

## Öğrenci Bilgileri

### 1. Öğrenci
- Ad Soyad: Hasan Abdulhay
- Öğrenci Numarası:G201210585
- Ders Grubu:2.A

### 2. Öğrenci
- Ad Soyad:Tasnim Abdulhay
- Öğrenci Numarası:B211210585
- Ders Grubu:1.B

## GitHub Bağlantısı
- https://github.com/hasanabd3/VeterinerKlinigi

## Projenin Amacı

Bu proje, Web Programlama dersi kapsamında veteriner kliniklerinin randevu ve hasta takip işlemlerini dijital ortamda yönetmek amacıyla geliştirilmektedir.

## Projenin Özellikleri

- Kullanıcı kayıt ve giriş sistemi
- Admin, Veteriner ve Üye rolleri
- Veteriner ve hizmet yönetimi
- Evcil hayvan ve aşı takibi
- Randevu oluşturma ve onaylama
- Randevu çakışma kontrolü
- REST API ve LINQ sorguları
- MCP sunucusu ile yapay zekâ entegrasyonu

## Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 10 LTS)
- C#
- Entity Framework Core
- ASP.NET Core Identity
- Bootstrap 5
- HTML, CSS, JavaScript ve jQuery
- REST API
- Model Context Protocol (MCP)
- Microsoft SQL Server
- LINQ

## Sistem Modülleri

### Admin Paneli
- Veteriner ve hizmet yönetimi
- Klinik çalışma saatlerinin düzenlenmesi
- Veteriner müsaitliklerinin yönetilmesi
- Randevuların yönetilmesi
- LINQ tabanlı raporlama

### Veteriner Paneli
- Randevuların görüntülenmesi
- Hasta bilgilerinin incelenmesi
- Muayene notlarının kaydedilmesi
- Aşı kayıtlarının yönetilmesi

### Üye Paneli
- Evcil hayvan ekleme ve düzenleme
- Evcil hayvanların aşı geçmişini görüntüleme
- Randevu oluşturma
- Randevu durumunu takip etme

### Randevu Yönetim Sistemi
- Veteriner ve hizmet seçimi
- Çalışma saatlerinin kontrol edilmesi
- Randevu çakışmalarının engellenmesi
- Randevu onay ve ret işlemleri

### MCP Entegrasyonu
- Yapay zekâ destekli araç erişimi
- MCP Inspector üzerinden araçların test edilmesi
- MCP üzerinden randevu oluşturulması
- Randevu çakışmalarının kontrol edilmesi


## Veritabanı Yapısı

Projede Microsoft SQL Server ve Entity Framework Core
Code First yaklaşımı kullanılmıştır.

### Temel Veritabanı Tabloları

| Tablo | Açıklama |
|---|---|
| AspNetUsers | Kullanıcı bilgileri |
| AspNetRoles | Kullanıcı rolleri |
| Veterinerler | Veteriner bilgileri |
| Hizmetler | Klinik hizmetleri |
| VeterinerHizmetler | Veteriner ve hizmet ilişkileri |
| EvcilHayvanlar | Evcil hayvan bilgileri |
| AsiKayitlari | Aşı kayıtları |
| Randevular | Randevu ve muayene bilgileri |
| KlinikCalismaSaatleri | Klinik çalışma saatleri |
| Musaitlikler | Veteriner müsaitlik bilgileri |
| AspNetUserRoles | Kullanıcı ve rol ilişkileri |

### ER Diyagramı

```mermaid
erDiagram
    AspNetUsers {
        string Id PK
        string UserName
        string Email
    }

    AspNetRoles {
        string Id PK
        string Name
    }

    AspNetUserRoles {
        string UserId PK,FK
        string RoleId PK,FK
    }

    EvcilHayvanlar {
        int Id PK
        string Ad
        string Tur
        string Irk
        datetime DogumTarihi
        double Kilo
        string SahipId FK
    }

    AsiKayitlari {
        int Id PK
        string AsiAdi
        datetime AsiTarihi
        datetime SonrakiDozTarihi
        int EvcilHayvanId FK
    }

    Veterinerler {
        int Id PK
        string AdSoyad
        string UzmanlikAlani
        string Telefon
        string Email
        string KullaniciId FK
    }

    Hizmetler {
        int Id PK
        string Ad
        string Aciklama
        int Sure
        decimal Ucret
    }

    VeterinerHizmetler {
        int Id PK
        int VeterinerId FK
        int HizmetId FK
    }

    Musaitlikler {
        int Id PK
        int VeterinerId FK
        int Gun
        time BaslangicSaati
        time BitisSaati
    }

    KlinikCalismaSaatleri {
        int Id PK
        int Gun
        time AcilisSaati
        time KapanisSaati
        bool AcikMi
    }

    Randevular {
        int Id PK
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
        datetime TarihSaat
        int Sure
        decimal Ucret
        int Durum
        string MuayeneNotu
    }

    AspNetUsers ||--o{ EvcilHayvanlar : sahip
    AspNetUsers |o--o{ Veterinerler : kullanici
    AspNetUsers ||--o{ AspNetUserRoles : kullanici
    AspNetRoles ||--o{ AspNetUserRoles : rol
    EvcilHayvanlar ||--o{ AsiKayitlari : asi
    EvcilHayvanlar ||--o{ Randevular : randevu
    Veterinerler ||--o{ Randevular : randevu
    Hizmetler ||--o{ Randevular : hizmet
    Veterinerler ||--o{ VeterinerHizmetler : sunar
    Hizmetler ||--o{ VeterinerHizmetler : eslesir
    Veterinerler ||--o{ Musaitlikler : musaitlik
```

### Veritabanı İlişkileri ve Bütünlük Kuralları

- Bir kullanıcı birden fazla evcil hayvana sahip olabilir.
- Bir evcil hayvana birden fazla aşı kaydı eklenebilir.
- Veterinerler ve hizmetler arasında çoktan çoğa ilişki bulunmaktadır.
- Aynı veteriner ve hizmet eşleşmesinin tekrar kaydedilmesi benzersiz indeks ile engellenmektedir.
- Her randevu bir evcil hayvan, bir veteriner ve bir hizmet ile ilişkilidir.
- Bir veterinerin birden fazla müsaitlik kaydı olabilir.
- İlişkili randevuların bulunduğu kayıtların silinmesi DeleteBehavior.Restrict ile engellenmektedir.
- Kullanıcı ve rol yönetimi ASP.NET Core Identity ile sağlanmaktadır.
- Klinik çalışma saatleri bağımsız bir tabloda tutulmaktadır.

## Uygulama Ekran Görüntüleri

### 1. Ana Sayfa

![Ana Sayfa](wwwroot/images/readme/ana-sayfa.png)

### 2. Üye Kayıt Sayfası

![Üye Kayıt Sayfası](wwwroot/images/readme/kayit-ol.png)

### 3. Giriş Yapma Sayfası

![Giriş Yapma](wwwroot/images/readme/giris-yap.png)

### 4. Üye Paneli

![Üye Paneli](wwwroot/images/readme/uye-paneli.png)

### 5. Evcil Hayvan Ekleme

![Evcil Hayvan Ekleme](wwwroot/images/readme/hayvan-ekle.png)

### 6. Evcil Hayvan Yönetimi

![Evcil Hayvan Yönetimi](wwwroot/images/readme/hayvanlarim.png)

### 7. Veteriner Hesap Eşleştirme

![Veteriner Hesap Eşleştirme](wwwroot/images/readme/veteriner-hesap-eslestirme.png)

### 8. Veteriner Müsaitlik Yönetimi

![Veteriner Müsaitlik Yönetimi](wwwroot/images/readme/veteriner-musaitlik.png)

### 9. Klinik Hizmetleri Yönetimi

![Klinik Hizmetleri](wwwroot/images/readme/klinik-hizmetleri.png)

### 10. Veteriner Hizmet Eşleştirme

![Veteriner Hizmet Eşleştirme](wwwroot/images/readme/veteriner-hizmetleri.png)

### 11. Randevu Oluşturma

![Randevu Oluşturma](wwwroot/images/readme/randevu-olustur.png)

### 12. Randevu Listesi

![Randevu Listesi](wwwroot/images/readme/randevu-listesi.png)

### 13. Veteriner Randevu Onay ve Ret İşlemleri

![Randevu Onay ve Ret](wwwroot/images/readme/randevu-onay.png)

### 14. Randevu Tamamlama

![Randevu Tamamlama](wwwroot/images/readme/randevu-tamamlandi.png)

### 15. Veteriner Aşı Kaydı Oluşturma

![Aşı Kaydı Oluşturma](wwwroot/images/readme/asi-kaydi-ekle.png)

### 16. Yaklaşan Aşılar

![Yaklaşan Aşılar](wwwroot/images/readme/yaklasan-asilar.png)

### 17. Muayene Notları

![Muayene Notları](wwwroot/images/readme/muayene-notlari.png)

## REST API ve LINQ

Projede REST API üzerinden randevu işlemleri ve aşı takibi
gerçekleştirilmektedir. Verilerin filtrelenmesi, sıralanması
ve sonuçların hazırlanmasında LINQ kullanılmaktadır.

### REST API Uçları

| Metot | Endpoint | Açıklama |
|---|---|---|
| GET | `/api/randevu` | Yetkili olunan randevuları listeler. |
| GET | `/api/randevu/veterinerler?hizmetId=1` | Seçilen hizmeti sunan veterinerleri listeler. |
| GET | `/api/randevu/uygun-saatler?veterinerId=1&hizmetId=1&tarih=2026-12-21` | Uygun randevu saatlerini getirir. |
| GET | `/api/randevu/token` | Antiforgery token oluşturur. |
| POST | `/api/randevu` | Yeni randevu oluşturur. |
| GET | `/api/asi/takvim/{evcilHayvanId}` | Evcil hayvanın aşı takvimini getirir. |
| GET | `/api/asi/yaklasan` | Önümüzdeki 30 gün içerisindeki aşıları getirir. |

### HTTP Durum Kodları

| Kod | Açıklama |
|---|---|
| 200 OK | Başarılı veri sorgulama |
| 201 Created | Başarılı randevu oluşturma |
| 400 Bad Request | Geçersiz istek veya iş kuralı ihlali |
| 401 Unauthorized | Kimlik doğrulama hatası |
| 403 Forbidden | Yetersiz erişim yetkisi |
| 404 Not Found | Hizmet bulunamadı |

### Yetkilendirme

REST API uçları ASP.NET Core Identity ve rol bazlı
yetkilendirme ile korunmaktadır. Üyeler kendi hayvanlarına
ait verilere, veterinerler kendi randevularına, admin ise
tüm randevulara erişebilmektedir. Randevu oluşturma
işleminde antiforgery token kontrolü uygulanmaktadır.

### Örnek REST API İsteği ve Cevabı

**İstek:**

```http
GET /api/asi/takvim/5
```

**Cevap: HTTP 200 OK**

```json
[
  {
    "id": 5,
    "hayvanAdi": "kiki",
    "asiAdi": "Test Aşısı",
    "asiTarihi": "2026-12-17T00:00:00",
    "sonrakiDozTarihi": "2026-12-21T00:00:00"
  }
]
```

![REST API Aşı Takvimi](wwwroot/images/readme/api-asi-takvimi.png)

## MCP (Model Context Protocol) Entegrasyonu

Projede ModelContextProtocol.AspNetCore paketi kullanılarak
bir MCP sunucusu geliştirilmiştir.

MCP araçları, yapay zekâ istemcilerinin klinik sistemindeki
verilere erişmesini ve randevu oluşturmasını sağlamaktadır.

### MCP Araçları

| Araç | Parametreler | Açıklama | İşlem |
|---|---|---|---|
| `asi_takvimi` | evcilHayvanId | Evcil hayvanın aşı takvimini getirir. | Okuma |
| `uygun_saatler` | veterinerId, hizmetId, tarih | Uygun randevu saatlerini listeler. | Okuma |
| `randevu_olustur` | evcilHayvanId, veterinerId, hizmetId, tarihSaat | Yeni randevu oluşturur. | Yazma |

### Servis Katmanı ve Yetkilendirme

- MCP araçları MVC ve REST API ile ortak olarak AsiService
  ve RandevuService servislerini kullanmaktadır.
- Araçlara yalnızca kimliği doğrulanmış Üye rolündeki
  kullanıcılar erişebilir.
- Kullanıcı kimliği üzerinden veri erişim kontrolü uygulanır.
- Randevu oluşturma işleminde ortak servis katmanındaki
  iş kuralları kullanılır.
- Geçersiz parametreler ve tarih formatları kontrol edilir.
- Başarılı araç sonuçları JSON formatında döndürülür.

### MCP Inspector Testleri

#### 1. Aşı Takvimi (asi_takvimi)

![MCP Aşı Takvimi](wwwroot/images/readme/mcp-asi-takvimi.png)

#### 2. Uygun Saatler (uygun_saatler)

![MCP Uygun Saatler](wwwroot/images/readme/mcp-uygun-saatler.png)

#### 3. Randevu Oluşturma (randevu_olustur)

![MCP Randevu Oluşturma](wwwroot/images/readme/mcp-randevu-olustur.png)


