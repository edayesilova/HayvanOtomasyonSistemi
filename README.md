# Hayvan Barınağı Otomasyon Sistemi

Bir hayvan barınağının kayıt, sahiplendirme, kayıp ilanı ve bağış işlemlerini yöneten masaüstü uygulaması.

## Teknolojiler
- C# / Windows Forms (.NET Framework 4.7.2)
- Microsoft SQL Server (Express)

## Özellikler
- Kullanıcı kaydı ve girişi
- Türe göre sahiplendirilecek hayvanları listeleme ve hayvan detayları
- Kayıp hayvan ilanı verme ve ilanları listeleme
- Bağış yapma

## Kurulum
1. SQL Server Express ve SQL Server Management Studio'yu (SSMS) kurun.
2. SSMS'te `CREATE DATABASE BarinakZiyaretcileri` komutunu çalıştırın, ardından `Veritabani/BarinakZiyaretcileri.sql` dosyasını açıp çalıştırın.
3. `HayvanOtomasyonSistemi.sln` dosyasını Visual Studio ile açın ve çalıştırın (F5).

Uygulama `localhost\SQLEXPRESS` sunucusuna Windows kimlik doğrulamasıyla bağlanır. Sunucu adınız farklıysa formlardaki bağlantı cümlesini değiştirin.

Deneme girişi: kullanıcı adı `demo`, şifre `1234`.

## Geliştiriciler
- Şevval Eda Yeşilova
- Nisa Nur Asma
- Ceren İssi
