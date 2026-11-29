# YMH219 - Speech-to-Text ve Text-to-Speech Uygulaması

## 1. Proje Adı ve Kısa Açıklama
**YMH219-SpeechApp**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında metin ile ses arasında çift yönlü dönüşüm sağlayan Windows Forms masaüstü uygulamasıdır. `System.Speech` kütüphanesi aracılığıyla yazılı metinleri seslendirebilir (**TTS**) ve mikrofondan alınan konuşmaları anlık olarak metne dönüştürebilir (**STT**).

## 2. Kullanılan Teknoloji / NuGet Paketleri
- **Dil:** C# 12
- **Platform:** .NET 8.0 (`net8.0-windows`)
- **NuGet Paketi:** `System.Speech` (`8.0.0`)

## 3. Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/<kullanici-adiniz>/YMH219-SpeechApp.git
   ```
2. `YMH219-SpeechApp.sln` dosyasını **Visual Studio 2022** ile açın. Visual Studio NuGet paketlerini (`System.Speech`) otomatik olarak geri yükleyecektir.
3. **F5** ile uygulamayı başlatın.
4. *(İsteğe bağlı)* Windows'ta konuşma tanıma motoru yüklü değilse **Ayarlar → Zaman ve Dil → Konuşma** menüsünden desteklenen bir konuşma paketi (ör. *English - United States*) ekleyin.

## 4. Uygulamanın Temel Özellikleri
- **Text-to-Speech:** Metin okutma (`Başlat`), `Duraklat / Devam Et`, `Durdur`, `Temizle`, yüklü ses seçimi, okuma hızı (`-10` ile `+10`) ve ses düzeyi (`0-100%`) kontrolü.
- **Speech-to-Text:** Mikrofondan canlı konuşma tanıma, anlık hipotez gösterimi ve zaman damgalı + güven skorlu tanıma geçmişi listesi.
- Mikrofon veya konuşma motoru erişim hatalarında uygulama çökmeden anlaşılır hata bildirimleri.
- Üst durum çubuğunda aktif işlemin (Okuyor / Dinliyor / Hazır) açıkça gösterilmesi.
- Dönüştürülen metni `.txt` dosyasına kaydetme ve doğrudan TTS bölümüne aktarma.

## 5. Ekran Görüntüleri
> Projeyi çalıştırdıktan sonra aldığınız en az 2 ekran görüntüsünü `screenshots/screenshot1.png` ve `screenshots/screenshot2.png` olarak kaydedin.

### Text-to-Speech (Metinden Sese) Kullanımı
![TTS Ekranı](screenshots/screenshot1.png)

### Speech-to-Text (Sesten Metne) ve Zaman Damgalı Geçmiş
![STT Ekranı](screenshots/screenshot2.png)

## 6. Bilinen Sınırlamalar / Geliştirme Notları
- `System.Speech.Recognition` altyapısı Windows'ta yüklü masaüstü SAPI konuşma tanıma dillerini kullanır (çoğu Windows kurulumunda `en-US` varsayılan olarak desteklenir).
- Uygulama, yüklü tanıma motorlarını otomatik algılar; sistemde konuşma motoru bulunmasa bile TTS bölümü sorunsuz çalışmaya devam eder.

## 7. Öğrenci Bilgileri
- **Adı Soyadı:** Shuja Ahmad Tariq 
- **Öğrenci Numarası:** 240541608
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
