# YMH219 — Key Event Logger (Klavye Olay Analiz Konsolu)

**Ders:** YMH219 — Nesne Tabanlı Programlama / Görsel Programlama  
**Öğrenci:** Feleknaz Şenel  
**Geliştirme Ortamı:** C# / .NET Windows Forms (Visual Studio 2026)

---

## Proje Hakkında
C# Windows Forms (`KeyPreview = true`) ile geliştirilmiş, **Midnight Cyber** koyu arayüz temasına sahip gerçek zamanlı uygulama içi klavye olay analizörü ve kayıt aracıdır.

## Özellikler
- **Nesne Tabanlı Mimari (`OOP`):**
  - `TusKaydi`: Zaman damgası (milisaniye hassasiyetinde), olay türü (`KeyDown`, `KeyPress`, `KeyUp`), tuş adı (`Keys`), sayısal tuş kodu (`KeyValue`), karakter (`KeyChar`) ve yardımcı tuş (`Ctrl`, `Shift`, `Alt`) verilerini tutan model sınıfı.
  - `LogYoneticisi`: Kayıtları bellekte yöneten, toplam olay ve en sık basılan tuş analizini yapan ve sonuçları `.csv` / `.txt` formatında dışa aktaran servis sınıfı.
  - `Form1`: Midnight Cyber temalı kontrol paneli, canlı yazım test editörü ve gerçek zamanlı olay akış tablosu.
- **Canlı İstatistik ve Kombinasyon Takibi:** Son basılan tuş/kombinasyon, toplam olay sayısı ve en sık basılan tuş anlık hesaplanır.
- **Kayıt Kontrolü ve Dışa Aktarma:** Kaydı duraklatma/devam ettirme, log temizleme ve rapor kaydetme (`.csv` / `.txt`) desteği.

## Kurulum ve Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/Feleknazsnl/YMH219-KeyEventLogger.git](https://github.com/Feleknazsnl/YMH219-KeyEventLogger.git)