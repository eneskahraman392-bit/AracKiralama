# Araç Kiralama Fiyatlandırma ve Filo Takip Sistemi

Bu proje, **BLI 1117 Programlama Temelleri** dersi kapsamında C# konsol uygulaması olarak geliştirilmiştir.

## Proje Özellikleri
- **Araç Kiralama Kaydı Ekleme:** `switch-case` ile araç sınıfı seçimi (Ekonomik, Sedan, SUV), `TryParse` ile gün sayısı kontrolü, isteğe bağlı kasko/sigorta hesabı ve 10 gün üzeri %10 indirim.
- **Listeleme:** Bellekteki dizilerde tutulan tüm kiralama kayıtlarını görüntüleme.
- **Arama:** `string` metotları (`ToLower`, `Contains`) ile plaka veya müşteri adına göre arama.
- **Sıralama:** `Array.Sort` ile sözleşme tutarlarını küçükten büyüğe sıralama.
- **Toplam Filo Geliri:** Özyinelemeli (`recursive`) metot ile toplam gelirin hesaplanması.

## Kullanılan Teknolojiler
- C# (.NET Konsol Uygulaması)
- Git & GitHub (Versiyon Kontrol Sistemi)

## Ekip Üyeleri
- **1. Üye (Depo Sahibi):** Enes Kahriman (`@eneskahraman392-bit`)
- **2. Üye:** Baver Ergin (`@BaverErgnn`)
- **3. Üye :** Yuşa Emirhan Avcı (`@emirrhanavcii`)

## Görev Dağılımı
- **Enes Kahriman:** Proje kurulumu, ana algoritma ve kod geliştirme
- **Baver Ergin:** Dokümantasyon ve özellik planlama
- **Yuşa Emirhan Avcı:** Fork/PR testleri ve kurulum rehberi

## Katkı ve İletişim
Bu proje BLI 1117 Programlama Temelleri dersi kapsamında ekipçe geliştirilmiştir.

## Temel Özellikler 
- Araç listeleme ve durum görüntüleme
- Araç kiralama ve iade işlemleri
- Filo takip yöntemi

## Kurulum ve Çalıştırma
- Depoyu klonlayın: 'git clone https://githup.com/eneskahriman392-bit/AracKiralama.git'
- Proje klasöründe 'dotnet run' komutu ile çalıştırın (veya Visual Studio'da '.sln' dosyasını açıp başlatın).
