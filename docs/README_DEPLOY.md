# Soru: PG Kurmadan Başka Bilgisayarda Çalışır mı?

**Cevap: Hayır, temel fonksiyonlar çalışmaz.**

Site açılır (frontend yüklenir) ancak;
1.  Giriş yapma
2.  Veri listeleme/görme
3.  Veri kaydetme

gibi işlemler **çalışmayacaktır** (500 Hatası alırsınız).

## Neden?
Backend (`hava-topu.API`), `appsettings.json` dosyasında tanımlı olan Postgres veritabanına bağlanmaya çalışır (`localhost:5433`). Veritabanı yoksa bağlantı reddedilir.

## Çözüm Önerileri

Yeni bilgisayara manuel Postgres kurmak istemiyorsanız:

### Seçenek 1: Docker Kullanın (Önerilen)
Sadece Docker Desktop kurun. Proje dizininde şu komutu çalıştırın:
```bash
docker-compose up
```
Bu komut gerekli Postgres veri tabanını sizin için sanal olarak hazırlar.

### Seçenek 2: Bulut Veritabanı Kullanın (Tam Çözüm)
Bilgisayara hiçbir şey kurmamak için Neon.tech veya Supabase gibi servislerden ücretsiz bir Postgres veritabanı açın. Size verilen bağlantı adresiyle `appsettings.json` dosyasını güncelleyin:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=ep-xyz.aws.neon.tech;Port=5432;Database=neondb;..."
}
```
Bu sayede proje her yerden çalışır. Cloudflare üzerinden sunsanız bile veritabanı bulutta olduğu için sorun yaşamazsınız.
