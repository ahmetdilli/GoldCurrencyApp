Here's the improved `README.md` file for the GoldCurrencyApp project, incorporating the new content while maintaining the existing structure and information:

# GoldCurrencyApp

Altýn, döviz ve geçmiþ fiyat verilerini sunan ASP.NET Core Web API uygulamasý. Uygulama `.NET 9` ve PostgreSQL kullanýr; güncel piyasa verilerini `turkishlirarates.com` dýþ servisine baðlanarak alýr ve fiyat geçmiþini düzenli aralýklarla veritabanýna kaydeder.

> **Uyarý:** Bu dosyada geliþtirme ortamýndaki baðlantý bilgileri açýklanmýþtýr. Gerçek ortamlarda kullanýcý adý ve parola kaynak koda veya Git geçmiþine yazýlmamalýdýr. `appsettings.json` içindeki mevcut geliþtirme parolasý açýða çýktýysa deðiþtirilmelidir.

## Ýçindekiler

- [Özellikler](#özellikler)
- [Teknoloji ve paketler](#teknoloji-ve-paketler)
- [Proje yapýsý](#proje-yapýsý)
- [Çalýþma akýþý](#çalýþma-akýþý)
- [Gereksinimler](#gereksinimler)
- [Kurulum](#kurulum)
- [PostgreSQL kurulumu ve baðlantýsý](#postgresql-kurulumu-ve-baðlantýsý)
- [Migration ve veritabaný](#migration-ve-veritabaný)
- [Çalýþtýrma](#çalýþtýrma)
- [API uç noktalarý](#api-uç-noktalarý)
- [Kodun ayrýntýlý açýklamasý](#kodun-ayrýntýlý-açýklamasý)
- [Yapýlandýrma ve güvenlik](#yapýlandýrma-ve-güvenlik)
- [Bilinen noktalar](#bilinen-noktalar)
- [Lisans](#lisans)

## Özellikler

- Altýn ve döviz fiyatlarýný dýþ API'den alma.
- Piyasa verisini 3 saniye süreyle memory cache'te tutma.
- Altýn ve döviz fiyatlarýný PostgreSQL'e 5 dakikada bir kaydetme.
- Son 500 fiyat geçmiþini listeleme.
- Kod ve tarih aralýðýna göre `1d`, `1w`, `1m` veya `1y` geçmiþ sorgulama.
- Geliþtirme ortamýnda Swagger/OpenAPI arayüzü.
- Ýptal istekleri (`CancellationToken`) ve temel hata yönetimi.

## Teknoloji ve paketler

- .NET 9 / ASP.NET Core Web API
- Entity Framework Core 9
- PostgreSQL ve `Npgsql.EntityFrameworkCore.PostgreSQL`
- `Microsoft.Extensions.Caching.Memory`
- `Swashbuckle.AspNetCore` ve ASP.NET Core OpenAPI
- `HttpClientFactory`
- C# nullable reference types ve implicit usings

Projede Redis cache paketi referansý da bulunur; mevcut servis kaydý memory cache kullanmaktadýr ve Redis baðlantýsý yapýlandýrýlmamýþtýr.

## Proje yapýsý

GoldCurrencyApp/
??? GoldCurrencyApp.API/
    ??? Controllers/
    ?   ??? MarketController.cs
    ?   ??? PriceHistoryController.cs
    ??? Data/
    ?   ??? ApplicationDbContext.cs
    ??? DTOs/
    ?   ??? MarketResponseDto.cs
    ??? Entities/
    ?   ??? PriceHistory.cs
    ??? ExternalModels/
    ?   ??? TurkishLiraRatesResponse.cs
    ??? Services/
    ?   ??? MarketService.cs
    ?   ??? Interfaces/IMarketService.cs
    ?   ??? Background/PriceHistoryBackgroundService.cs
    ??? Program.cs
    ??? appsettings.json
    ??? GoldCurrencyApp.API.csproj

## Çalýþma akýþý

1. Ýstemci `GET /api/Market/overview` çaðrýsýný yapar.
2. `MarketController`, isteði `IMarketService` üzerinden `MarketService` sýnýfýna aktarýr.
3. `MarketService`, önce `IMemoryCache` içindeki `MARKET_OVERVIEW` anahtarýný kontrol eder.
4. Önbellekte veri yoksa `HttpClientFactory` tarafýndan oluþturulan `MarketClient`, `https://turkishlirarates.com/data/v1/rates.json` adresinden JSON alýr.
5. Dýþ servis modeli `MarketResponseDto` ve `PriceDto` nesnelerine dönüþtürülür. `XAU_` ile baþlayan kayýtlar altýn, diðer market currency kayýtlarý döviz olarak ayrýlýr.
6. Sonuç 3 saniye cache'e yazýlýr ve API istemcisine döndürülür.
7. `PriceHistoryBackgroundService` her 5 dakikada ayný market servisini çaðýrýr, altýn ve döviz listesini birleþtirir ve `PriceHistories` tablosuna kaydeder.
8. `PriceHistoryController`, bu kayýtlarý Entity Framework Core üzerinden sorgular.

## Gereksinimler

- .NET 9 SDK
- PostgreSQL 14 veya üzeri
- Ýnternet baðlantýsý (dýþ fiyat servisi için)
- Ýsteðe baðlý: Visual Studio 2022 veya .NET CLI

## Kurulum

cd GoldCurrencyApp
dotnet restore GoldCurrencyApp.API/GoldCurrencyApp.API.csproj

Komutta baþtaki boþluk kullanýlmadan da çalýþtýrýlabilir:

dotnet restore .\GoldCurrencyApp.API\GoldCurrencyApp.API.csproj

## PostgreSQL kurulumu ve baðlantýsý

### 1. PostgreSQL kullanýcýsý ve veritabaný oluþturma

PostgreSQL'e yönetici hesabýyla baðlanýp aþaðýdaki SQL'i çalýþtýrýn. Kullanýcý adý, parola, veritabaný adý ve port; baðlantý dizesindeki deðerlerle ayný olmalýdýr:

CREATE USER goldcurrency WITH PASSWORD 'GoldCurrency_Dev_2026!';
CREATE DATABASE "GoldCurrencyDb" OWNER goldcurrency;

Kullanýcý veya veritabaný zaten varsa `CREATE` komutlarýný tekrar çalýþtýrmayýn. Güvenlik nedeniyle üretimde güçlü, ayrý bir parola kullanýn.

### 2. Baðlantý dizesi

`GoldCurrencyApp.API/appsettings.json` dosyasýndaki baðlantý dizesi þu alanlardan oluþur:

{
  "ConnectionStrings": {
    "NpSqlServer": "Host=localhost;Port=5433;Database=GoldCurrencyDb;Username=goldcurrency;Password=GoldCurrency_Dev_2026!"
  }
}

- `Host`: PostgreSQL sunucusu; yerel kullanýmda `localhost`.
- `Port`: PostgreSQL portu. Standart PostgreSQL portu genellikle `5432`'dir; projede `5433` yapýlandýrýlmýþtýr.
- `Database`: Baðlanýlacak veritabaný.
- `Username`: PostgreSQL rolü.
- `Password`: Bu rolün parolasý.
- `NpSqlServer`: `Program.cs` içinde `GetConnectionString("NpSqlServer")` ile okunan anahtarýn adýdýr. Anahtar deðiþtirilirse iki yerde de ayný ad kullanýlmalýdýr.

`Program.cs` içinde Entity Framework Core þu þekilde PostgreSQL'e baðlanýr:

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("NpSqlServer"));
});

### 3. Parolayý güvenli saklama

Geliþtirme için User Secrets kullanýlmasý önerilir:

dotnet user-secrets init --project .\GoldCurrencyApp.API\GoldCurrencyApp.API.csproj
dotnet user-secrets set "ConnectionStrings:NpSqlServer" "Host=localhost;Port=5433;Database=GoldCurrencyDb;Username=goldcurrency;Password=GUVENLI_PAROLA" --project .\GoldCurrencyApp.API\GoldCurrencyApp.API.csproj

Üretimde ortam deðiþkeni kullanýlabilir:

$env:ConnectionStrings__NpSqlServer="Host=localhost;Port=5432;Database=GoldCurrencyDb;Username=goldcurrency;Password=GUVENLI_PAROLA"


Ortam deðiþkenleri JSON ayarlarýnýn üzerine yazýlýr. Parolayý loglara, Swagger örneklerine veya Git deposuna eklemeyin. `appsettings.json` içindeki geliþtirme baðlantý dizesini üretim için kullanmayýn.

## Migration ve veritabaný

`ApplicationDbContext`, `PriceHistory` entity'sini `PriceHistories` tablosuna eþler. Ýlk migration oluþturmak için:

dotnet ef migrations add InitialCreate --project .\GoldCurrencyApp.API\GoldCurrencyApp.API.csproj --startup-project .\GoldCurrencyApp.API\GoldCurrencyApp.API.csproj
dotnet ef database update --project .\GoldCurrencyApp.API\GoldCurrencyApp.API.csproj --startup-project .\GoldCurrencyApp.API\GoldCurrencyApp.API.csproj

`dotnet ef` komutu bulunamazsa:

dotnet tool install --global dotnet-ef

`PriceHistories` tablosunda `Id` birincil anahtar, `Code` ve `RecordedAt` alanlarý birlikte indeks, `Buy` ve `Sell` alanlarý `decimal(18,4)` hassasiyetindedir. `Code`, `Name`, `Currency` ve `Source` alanlarý için uzunluk kýsýtlarý uygulanýr.

## Çalýþtýrma

dotnet run --project .\GoldCurrencyApp.API\GoldCurrencyApp.API.csproj

Development ortamýnda Swagger genellikle uygulamanýn gösterdiði HTTP/HTTPS adresinin sonuna `/swagger` eklenerek açýlýr. OpenAPI dokümaný da `/openapi/v1.json` adresinde sunulur.

## API uç noktalarý

### Güncel market verisi

GET /api/Market/overview

Yanýt; güncelleme zamaný, kontrol zamaný, piyasa durumu, kaynak, altýn listesi ve döviz listesi içerir. Dýþ saðlayýcýya ulaþýlamazsa `503`, veri geçersizse `502` döndürülür.

### Son 500 geçmiþ kaydý

GET /api/PriceHistory

Kayýtlar `RecordedAt` alanýna göre yeniden eskiye sýralanýr ve en fazla 500 kayýt döndürülür.

### Kod ve tarih aralýðýna göre geçmiþ

GET /api/PriceHistory/XAU_GRAM?range=1d

Desteklenen aralýklar:

- `1d`: son 1 gün
- `1w`: son 1 hafta
- `1m`: son 1 ay
- `1y`: son 1 yýl

Geçersiz aralýkta `400`, sonuç yoksa `404` döndürülür. Tarihler UTC ile hesaplanýr.

## Kodun ayrýntýlý açýklamasý

### `Program.cs`

Uygulamanýn dependency injection ve HTTP pipeline baþlangýç noktasýdýr. Controller'lar, memory cache, `IMarketService`/`MarketService`, PostgreSQL `ApplicationDbContext` ve beþ dakikalýk arka plan servisi kaydedilir. `AddHttpClient("MarketClient")` dýþ servise eriþmek için named `HttpClient` oluþturur. Development ortamýnda OpenAPI ve Swagger etkinleþtirilir. `FrontendPolicy` CORS politikasý pipeline'a eklenmiþtir.

### `MarketController.cs`

`/api/Market` rotasýný saðlar. `overview` endpoint'i market servisini çaðýrýr, baþarýlý sonucu `200 OK` ile döndürür ve að/yanýt hatalarýný uygun HTTP durum kodlarýna çevirir.

### `MarketService.cs` ve `IMarketService.cs`

`IMarketService` market eriþimi için soyutlama saðlar. `MarketService` dýþ JSON modelini uygulama DTO'suna dönüþtürür. Türkçe isim varsa `name["tr"]` kullanýlýr; yoksa fiyat kodu ad olarak kullanýlýr. Altýn kayýtlarý `XAU_` kod önekiyle filtrelenir. Cache süresi 3 saniyedir.

### `TurkishLiraRatesResponse.cs`

Dýþ servisin JSON alanlarýný `[JsonPropertyName]` ile C# özelliklerine eþler. `gold_silver`, `currencies`, `change_24h` gibi JSON adlarý bu model sayesinde doðru okunur. Bu sýnýflar veritabaný entity'si deðildir; yalnýzca dýþ servis sözleþmesini temsil eder.

### `MarketResponseDto.cs`

API'nin dýþarý verdiði sözleþmedir. `MarketResponseDto` üst bilgileri ve `Gold`/`Currencies` listelerini taþýr. `PriceDto` kod, ad, birim, para birimi, alýþ, satýþ, 24 saatlik deðiþim, zaman ve güncellik bilgisini taþýr.

### `ApplicationDbContext.cs`

EF Core'un PostgreSQL oturumudur. `PriceHistories` DbSet'i sorgu ve kayýt iþlemlerini saðlar. `OnModelCreating` tablo adýný, zorunlu alanlarý, maksimum uzunluklarý, decimal hassasiyetini ve `(Code, RecordedAt)` indeksini tanýmlar.

### `PriceHistory.cs`

Veritabaný entity'sidir. Her kayýt bir fiyatýn kodunu, adýný, alýþ/satýþ deðerlerini, para birimini, UTC kayýt zamanýný ve veri kaynaðýný içerir.

### `PriceHistoryBackgroundService.cs`

`BackgroundService` tabanlý uzun süre çalýþan görevdir. Her döngüde bir DI scope açar; çünkü `ApplicationDbContext` scoped yaþam döngüsündedir. Market verisini alýr, altýn ve döviz kayýtlarýný birleþtirir, `PriceHistory` nesneleri oluþturur ve `SaveChangesAsync` ile PostgreSQL'e yazar. Hatalarý loglar ve uygulama kapanýrken `CancellationToken` ile düzgün durur.

### `PriceHistoryController.cs`

EF Core ile salt-okunur sorgular yapar. `AsNoTracking()` listeleme performansýný ve bellek kullanýmýný iyileþtirir. Kod sorgusunda tarih aralýðý doðrulanýr; sonuçlar kronolojik sýrada döndürülür.

## Yapýlandýrma ve güvenlik

- `appsettings.json` içindeki sabit parola yalnýzca yerel geliþtirme içindir; deðiþtirilmesi veya kaldýrýlmasý önerilir.
- `appsettings.Development.json`, User Secrets veya ortam deðiþkeni kullanýn.
- Üretimde HTTPS yönlendirmesini kapatmayýn. Mevcut `Program.cs` içinde `UseHttpsRedirection()` yorum satýrýndadýr.
- CORS politikasýndaki `WithOrigins()` gerçek frontend adresiyle doldurulmalýdýr. Üretimde tüm origin'lere izin verilmemelidir.
- PostgreSQL kullanýcýsýna yalnýzca uygulamanýn ihtiyaç duyduðu veritabaný izinlerini verin; süper kullanýcý kullanmayýn.
- Dýþ servis yanýtý ve eriþilebilirliði uygulamanýn güncel fiyat verisini etkiler; hata loglarýný izleyin.

## Bilinen noktalar

- `Port=5433` kullanýldýðý için PostgreSQL'in gerçekten bu portta dinlediðinden emin olun. Standart kurulum `5432` kullanýyorsa baðlantý dizesini güncelleyin.
- Arka plan servisi uygulama baþladýðýnda hemen bir kayýt alýr, sonra beþ dakika bekler. Uygulama kapalýyken veri toplanmaz.
- Cache anahtarý globaldir; çoklu instance daðýtýmýnda her instance kendi memory cache'ine sahip olur.
- Redis NuGet paketi referanslý olsa da `Program.cs` içinde Redis servisi yapýlandýrýlmamýþtýr.
- Veritabanýnda migration yoksa uygulama tabloyu kendiliðinden oluþturmaz; `dotnet ef database update` çalýþtýrýlmalýdýr.

## Lisans

Bu proje için lisans belirtilmemiþtir. Daðýtýmdan önce uygun bir lisans ekleyin.

This version maintains the original structure and information while ensuring clarity and coherence throughout the document.