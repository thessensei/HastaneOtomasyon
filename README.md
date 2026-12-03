<p align="center">
  <img src="docs/mimari.png" alt="Hastane Otomasyonu Mimari Diyagramı" width="720"/>
</p>

<h1 align="center">🏥 Hastane Otomasyonu</h1>

<p align="center">
  <b>C# & Windows Forms ile geliştirilmiş, <i>taşınabilir (portable)</i> ve <i>SQL</i> tabanlı randevu yönetim sistemi.</b>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-Framework%204.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET Framework 4.7.2"/>
  <img src="https://img.shields.io/badge/Language-C%23-178600?style=for-the-badge&logo=csharp&logoColor=white" alt="C#"/>
  <img src="https://img.shields.io/badge/Database-SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white" alt="SQLite"/>
  <img src="https://img.shields.io/badge/UI-Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white" alt="Windows Forms"/>
  <img src="https://img.shields.io/badge/License-MIT-green?style=for-the-badge" alt="MIT License"/>
</p>

---

## ✨ Öne Çıkan Özellikler

| Özellik | Açıklama |
| :--- | :--- |
| 🗄️ **Gerçek SQL Veritabanı** | Tüm randevular **SQLite** üzerinde saklanır; veriler artık bellek içinde kaybolmaz. |
| 💼 **Tamamen Taşınabilir (Portable)** | Sunucu, kurulum veya yapılandırma gerektirmez. Tek bir `Hastane.db` dosyası uygulamanın yanında durur. |
| 💾 **Kalıcı Veri (Persistence)** | Uygulama kapatılıp tekrar açıldığında önceki tüm randevular korunur. |
| ➕➖✏️ **Tam CRUD** | Randevu **Ekle / Sil / Güncelle / Listele** işlemleri SQL üzerinden güvenli şekilde yapılır. |
| 🔍 **Akıllı Arama** | İsim, soyisim, hastalık veya TC üzerinden sorgulama. |
| 🛡️ **Doğrulama (Validation)** | TC Kimlik No (11 haneli) ve Telefon (10/11 haneli) otomatik kontrol edilir. |
| 🔑 **Benzersizlik Kısıtı** | Aynı TC kimlik numarası ile birden fazla randevu oluşturulamaz (`UNIQUE`). |
| 🧩 **Katmanlı Mimari** | Kullanıcı arayüzü ↔ İş mantığı ↔ Veri erişim katmanı ↔ SQLite. |

---

## 🏗️ Mimari

```mermaid
flowchart TD
    A["Kullanıcı Arayüzü<br/>(WinForms: AnaForm & Randevuİslemleri)"] --> B["İş Mantığı Katmanı<br/>(Hastane.cs)"]
    B --> C["Veri Erişim Katmanı<br/>(VeritabaniYoneticisi.cs)"]
    C -->|"ADO.NET + SQL sorguları"| D[("SQLite Veritabanı<br/>Hastane.db (tek dosya)")]
    D -->|"kalıcı veri (portable)"| C
```

> **Neden SQLite?** SQLite; kurulum, sunucu ya da ağ bağlantısı gerektirmeyen, uygulamanın yanında
> tek bir dosya (`Hastane.db`) olarak yaşayan gömülü (embedded) bir SQL motorudur. Bu sayede
> uygulama **taşınabilir** hale gelir: `.exe` ve `Hastane.db` dosyasını bir USB belleğe atıp
> istediğiniz Windows bilgisayarda çalıştırabilirsiniz.

---

## 📁 Proje Yapısı

```
HastaneOtomasyon/
├── AnaForm.cs                 # Ana menü (açılış penceresi)
├── Randevuİslemleri.cs        # Randevu ekle / sil / güncelle / listele arayüzü
├── Hastane.cs                 # İş mantığı (business) katmanı
├── Randevu.cs                 # Randevu varlık (model) sınıfı
├── VeritabaniYoneticisi.cs    # SQLite veri erişim katmanı (yeni 🚀)
├── Program.cs                 # Uygulama giriş noktası
├── App.config
├── HastaneOtomasyon.csproj
├── packages.config            # NuGet bağımlılıkları (System.Data.SQLite)
└── docs/
    └── mimari.png             # Mimari diyagram
```

---

## 🛠️ Kurulum ve Çalıştırma

1. **Ön koşul:** Bilgisayarınızda **Visual Studio 2019/2022** ve **.NET Framework 4.7.2** yüklü olmalı.
2. Projeyi Visual Studio ile açın (`HastaneOtomasyon.sln`).
3. **NuGet paketlerini geri yükleyin** (Build > *Restore NuGet Packages* ya da projeyi derleyin —
   `System.Data.SQLite` otomatik indirilir).
4. **Başlat (F5)** ile çalıştırın.

> İlk çalıştırmada `Hastane.db` dosyası uygulamanın yanında otomatik oluşturulur. 🎉

---

## 🗃️ Veritabanı Şeması

`VeritabaniYoneticisi` sınıfı tarafından otomatik oluşturulan tablo:

```sql
CREATE TABLE Randevular (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Isim         TEXT    NOT NULL,
    Soyisim      TEXT    NOT NULL,
    Hastalik     TEXT    NOT NULL,
    TcNo         INTEGER NOT NULL UNIQUE,   -- Aynı TC ile 1 randevu
    TelNo        INTEGER NOT NULL,
    KayitTarihi  TEXT    NOT NULL
);
```

---

## 💡 Kullanım Akışı

1. Ana ekranda **"Randevu Alma İşlemleri"** butonuna tıklayın.
2. Hastanın bilgilerini girin ve **Ekle** ile kaydedin (kayıt doğrudan veritabanına yazılır).
3. Listeden bir kayıt seçip **Sil** veya **Güncelle** yapabilirsiniz.
4. Pencere açıldığında tüm randevular veritabanından otomatik listelenir.

---

## 🚀 Yapılan Geliştirme (Dev Güncellemesi)

Bu sürümde yapılan temel iyileştirmeler:

- ❌ Eski sürümde veriler **sadece bellekte** tutuluyordu → uygulama kapandığında kayboluyordu.
- ✅ Yeni sürümde veriler **SQLite** veritabanında **kalıcı** olarak saklanıyor.
- ✅ **Taşınabilir** yapı: sunucu yok, tek dosya (`Hastane.db`).
- ✅ `Randevu` modeli düzeltildi: TC ve Telefon artık doğru şekilde (`long`) saklanıyor.
- ✅ Silme/güncelleme işlemlerindeki hatalı kolon eşleşmeleri giderildi (güvenilir `Tag` tabanlı eşleme).
- ✅ Arama, doğrulama ve benzersizlik kısıtları eklendi.

---

## 📜 Lisans

Bu proje **MIT Lisansı** ile sunulmaktadır.
